using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class TransactionStatusQueryResponseModel
    {
        public string date { get; set; }
        public double amount { get; set; }
        public string direction { get; set; }
        public object companyId { get; set; }
        public string reference { get; set; }
        public string otherReference { get; set; }
        public string error { get; set; }
        public int totalFailed { get; set; }
        public int totalSuccess { get; set; }
        public string message { get; set; }
        public object bulkItems { get; set; }
        public string action { get; set; }
        public string bankCode { get; set; }
        public object records { get; set; }
        public object currency { get; set; }
        public double openingBalance { get; set; }
        public double closingBalance { get; set; }
    }
}