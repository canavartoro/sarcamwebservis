using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace SarcamWebService.Helpers
{
    public class XmlHelper
    {
        public static string ToXml(object serilizeObject)
        {
            if (object.ReferenceEquals(serilizeObject, null)) return string.Empty;
            var xmlstring = "";

            try
            {
                //XmlSerializer serializer = new XmlSerializer(serilizeObject.GetType());
                //MemoryStream memoryStream = new MemoryStream();
                //StreamWriter streamWriter = new StreamWriter(memoryStream, System.Text.Encoding.UTF8);
                //serializer.Serialize(streamWriter, serilizeObject);
                //memoryStream.Seek(0, SeekOrigin.Begin);
                //StreamReader streamReader = new StreamReader(memoryStream, System.Text.Encoding.UTF8);
                //xmlstring = streamReader.ReadToEnd();


                StringWriter sw = new StringWriter();
                XmlTextWriter tw = new XmlTextWriter(sw);
                //tw.Formatting = Formatting.Indented;
                //tw.Settings.Indent = true;
                //tw.Settings.Encoding = Encoding.GetEncoding("tr-TR");
                //tw.Indentation = 4;
                XmlSerializer ser = new XmlSerializer(serilizeObject.GetType());
                ser.Serialize(tw, serilizeObject);

                tw.Close();
                sw.Close();

                return sw.ToString();

                //XmlSerializer xmlSerializer = new XmlSerializer(serilizeObject.GetType());
                //using (var sww = new StringWriter())
                //{
                //    using (XmlWriter writer = XmlWriter.Create(sww))
                //    {
                //        xmlSerializer.Serialize(writer, serilizeObject);
                //        xmlstring = sww.ToString();
                //    }
                //}
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("XML Serilize error:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
            }

            return xmlstring;
        }

        public static object FromXml(string xmlstr, Type type)
        {
            if (string.IsNullOrEmpty(xmlstr)) return null;

            try
            {
                XmlSerializer deserializer = new XmlSerializer(type);
                StringReader streamreader = new StringReader(xmlstr);
                XmlReader xmlreader = new XmlTextReader(streamreader);
                if (deserializer.CanDeserialize(xmlreader))
                {
                    return deserializer.Deserialize(xmlreader);
                }
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("XML Pars error:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
            }

            return null;
        }
    }
}