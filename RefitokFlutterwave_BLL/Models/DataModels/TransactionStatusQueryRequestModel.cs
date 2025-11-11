using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class TransactionStatusQueryRequestModel
    {
        public string action { get; set; }
        public string terminalId { get; set; }
        public string id { get; set; }
        public string terminalCard { get; set; }
        public TSQTransaction transaction { get; set; }
        public string direction { get; set; }
    }
    public class TSQTransaction
    {
        public string reference { get; set; }
        public string destinationCountry { get; set; }
        public string bankCode { get; set; }
        public string senderName { get; set; }
        public string pin { get; set; }
    }
}