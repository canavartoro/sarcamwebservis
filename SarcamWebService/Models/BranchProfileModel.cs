using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class BranchProfileModel
    {
        public const string SQL_SELECT = "SELECT p.profile_id,p.profile_code,bp.worder_ac_op3_printer FROM gnld_profile p INNER JOIN gnlp_branch_profile bp ON p.profile_id = bp.profile_id AND bp.branch_id = {0} WHERE p.profile_code = '{1}'";
        public BranchProfileModel() { }

        public int profile_id { get; set; }
        public string profile_code { get; set; }
        public string worder_ac_op3_printer { get; set; }


    }
}