using System;
using System.Collections.Concurrent;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using SarcamWebService.Data;

namespace SarcamWebService.Helpers
{
    /// <summary>
    /// ERP'nin kullanıcı adı/şifre ile başarılı cevap verdiği kullanıcıları kısa bir süre hatırlar.
    /// Böylece ambalaj okutma gibi sık çağrılan okuma işlemlerinde her seferinde ERP login'i
    /// yapılmadan doğrudan veritabanından okunabilir. Şifrenin kendisi saklanmaz, SHA-256 özeti tutulur.
    /// Süre mutlak (sliding değil): ERP'de şifre değişirse eski şifre en geç bu süre sonunda geçersizleşir.
    /// </summary>
    public static class TrustedTokenCache
    {
        private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);
        private static readonly ConcurrentDictionary<string, DateTime> entries = new ConcurrentDictionary<string, DateTime>();

        public static bool IsTrusted(string userName, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password)) return false;

            string key = BuildKey(userName, password);
            DateTime expiresAt;
            if (entries.TryGetValue(key, out expiresAt))
            {
                if (expiresAt > DateTime.UtcNow) return true;
                entries.TryRemove(key, out expiresAt);
            }

            // Önbellekte yok (uygulama yeniden başladı / süre doldu): ERP login'i yerine
            // Login ile aynı kuralla USERS tablosundan doğrula (kullanıcı aktif, şifre özeti aynı).
            if (VerifyAgainstUsers(userName, password))
            {
                MarkTrusted(userName, password);
                return true;
            }
            return false;
        }

        private static bool VerifyAgainstUsers(string userName, string password)
        {
            try
            {
                using (var db = new DataClient())
                {
                    if (!db.Connect()) return false;
                    DataTable t = db.FillTable(
                        "SELECT t.us_password, t.us_enabled FROM users t WHERE t.us_username = @username",
                        new[] { db.CreateDbParameter("username", userName) });
                    if (t == null || t.Rows.Count == 0) return false;

                    // LoginHelper.Login ile aynı kontroller. USERS'ta SHA1 özeti tutulur; uygulama ise girişten sonra
                    // token'da düz şifre gönderir (MainActivity). Login'deki gibi SHA1 alıp karşılaştır;
                    // token'da zaten özet gelirse onu da kabul et.
                    bool enabled = Convert.ToInt32(t.Rows[0]["us_enabled"]) == 1;
                    if (!enabled) return false;
                    string usPassword = Convert.ToString(t.Rows[0]["us_password"]);
#pragma warning disable 618
                    string hashed = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(password, "sha1");
#pragma warning restore 618
                    return string.Equals(usPassword, hashed, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(usPassword, password, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteFileLog("TrustedTokenCache dogrulama hatasi:" + ex.Message);
                return false;
            }
        }

        public static void MarkTrusted(string userName, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password)) return;

            entries[BuildKey(userName, password)] = DateTime.UtcNow.Add(Lifetime);

            // Sözlük büyümesin diye ara sıra süresi dolanları temizle.
            if (entries.Count > 500)
            {
                DateTime now = DateTime.UtcNow, removed;
                foreach (var item in entries)
                {
                    if (item.Value <= now) entries.TryRemove(item.Key, out removed);
                }
            }
        }

        private static string BuildKey(string userName, string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(userName + "\n" + password));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
