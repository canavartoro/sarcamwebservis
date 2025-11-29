using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SarcamWebService.MobileWhouseService;

namespace SarcamWebService.Process.Params
{
    public class SaveItemPickingDetailParam : ServiceParam
    {
        public int MasterId { get; set; }
        public ItemPickingDetail Detail { get; set; }
        public int DepotId { get; set; }
        public int PackageTraMId { get; set; }
        public int PackageMId { get; set; }

        public bool DeleteReadAllRecord { get; set; }

        public static explicit operator ItemPickingSaveContext(SaveItemPickingDetailParam param)
        {
            if (object.ReferenceEquals(param, null)) return null;

            ItemPickingSaveContext context = new ItemPickingSaveContext();
            context.DeleteReadAllRecord = param.DeleteReadAllRecord;
            context.DepotId = param.DepotId;
            context.Detail = param.Detail;
            context.MasterId = param.MasterId;
            context.PackageMId = param.PackageMId;
            context.PackageTraMId = param.PackageTraMId;
            return context;
        }
    }
}