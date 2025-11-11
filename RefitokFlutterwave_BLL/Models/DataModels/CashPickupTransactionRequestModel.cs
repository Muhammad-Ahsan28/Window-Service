using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class MobileMoneyTransactionRequestModel
    {
        public string account_bank { get; set; }
        public string account_number { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string beneficiary_name { get; set; }
        public string reference { get; set; }
        public string debit_currency { get; set; }
        public List<MobileMoneyMeta> meta { get; set; }

    }
    public class MobileMoneyMeta
    {
        public string sender { get; set; }
        public string sender_country { get; set; }
        public string mobile_number { get; set; }
    }
}