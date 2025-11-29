using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Objects
{
    public class TerminalParameter
    {
        public TerminalParameter() { }

        public const string SELECT_SQL = @"SELECT
	terminal_parameters_id, 
	count_open_close, 
	barcode_qty, 
	ar_reason_id, 
	procedure_name, 
	report_code, 
	co_id, 
	branch_id, 
	ar_reason_id1, 
	ar_reason_id2, 
	procedure_name1, 
	procedure_name2, 
	report_code1, 
	report_code2,
    image_qlt_rate
FROM
	zzzt_terminal_parameters ORDER BY terminal_parameters_id DESC LIMIT 1";

        public int terminal_parameters_id { get; set; }
        public bool count_open_close { get; set; }
        public int barcode_qty { get; set; }
        public int ar_reason_id { get; set; }
        public string procedure_name { get; set; }
        public decimal report_code { get; set; }
        public int co_id { get; set; }
        public int branch_id { get; set; }
        public int ar_reason_id1 { get; set; }
        public int ar_reason_id2 { get; set; }
        public string procedure_name1 { get; set; }
        public string procedure_name2 { get; set; }
        public decimal report_code1 { get; set; }
        public decimal report_code2 { get; set; }
        public int image_qlt_rate { get; set; }
    }
}