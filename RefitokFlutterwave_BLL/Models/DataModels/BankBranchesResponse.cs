using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class BankBranchesResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public List<BranchesData> data { get; set; }
    }
    public class BranchesData
    {
        public int id { get; set; }
        public string branch_code { get; set; }
        public string branch_name { get; set; }
        public string swift_code { get; set; }
        public string bic { get; set; }
        public int bank_id { get; set; }
    }
}