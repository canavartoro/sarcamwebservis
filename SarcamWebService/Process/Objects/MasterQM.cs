using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Objects
{
    public class MasterQM
    {
        public int id { get; set; }
        public string lqc_no { get; set; }
        public string doc_no { get; set; }
        public int package_id { get; set; }
        public string package_no { get; set; }
        public string lqc_date { get; set; }
        public string description4 { get; set; }
        public int item_id { get; set; }
        public string item_code { get; set; }
        public string item_name { get; set; }
        public int unit_id { get; set; }
        public string unit_code { get; set; }
        public decimal control_qty { get; set; }
        public int control_user_id { get; set; }
        public string us_name { get; set; }
        public string us_surname { get; set; }
        public string us_username { get; set; }
        public int bom_m_id { get; set; }
        public bool use_man2 { get; set; }
        public bool measurement_Ok { get; set; }
        public int worder_m_id { get; set; }

	}

    public class MasterQD
    {

        public int id { get; set; }
        public int lqc_master_id { get; set; }
        public int lqc_d_id { get; set; }
        public int doc_id { get; set; }
        public int point_detail_id { get; set; }
        public int point_detail_id2 { get; set; }
        public string doc_rev_no { get; set; }
        public int control_group_id { get; set; }
        public int control_point_id { get; set; }
        public string control_point_code { get; set; }
        public string control_point_desc { get; set; }
        public int point_type { get; set; }
        public string point_type_desc { get; set; }
        public int unit_id { get; set; }
        public string unit_code { get; set; }
        public decimal utolerance_qty { get; set; }
        public decimal dtolerance_qty { get; set; }
        public decimal nominal_point_qty { get; set; }
        public decimal max_point_qty { get; set; }
        public decimal max_point_tqty { get; set; }
        public decimal point_qty { get; set; }
        public decimal min_point_qty { get; set; }
        public decimal min_point_tqty { get; set; }
        public int point_result { get; set; }
        public string sample { get; set; }
        public int sample_no { get; set; }
        public int equipment_id { get; set; }
        public int line_no { get; set; }
        public string[] nitel_deger { get; set; }



    }
}