using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class BankDepositTransactionRequestModelSouthAfrica
    {
        public string account_bank { get; set; }
        public string account_number { get; set; }
        public string amount { get; set; }
        public string narration { get; set; }
        public string currency { get; set; }
        public string reference { get; set; }
        public string debit_currency { get; set; }
        public string beneficiary_name { get; set; }
        public MetaSA meta { get; set; }
    }
    public class MetaSA
    {
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string mobile_number { get; set; }
        public string recipient_address { get; set; }
    }
}