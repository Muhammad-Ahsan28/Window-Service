using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class BankDepositTransactionRequestModelGhana
    {
        public string account_bank { get; set; }
        public string account_number { get; set; }
        public string amount { get; set; }
        public string narration { get; set; }
        public string currency { get; set; }
        public string destination_branch_code { get; set; }
        public string reference { get; set; }
        public string debit_currency { get; set; }
        public string beneficiary_name { get; set; }
    }

}