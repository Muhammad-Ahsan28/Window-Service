using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class CashPickupTransactionRequestModel
    {
        public string account_bank { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string debit_currency { get; set; }
        public string narration { get; set; }
        public string reference { get; set; }
        public string beneficiary_name { get; set; }
        public List<CashPickupMeta> meta { get; set; }
    }
    public class CashPickupMeta
    {
        public bool is_cash_pickup { get; set; }
        public string mobile_number { get; set; }
        public string email { get; set; }
        public string beneficiary_country { get; set; }
        public string recipient_address { get; set; }
        public string sender { get; set; }
        public string sender_country { get; set; }
        public string sender_id_number { get; set; }
        public string sender_id_type { get; set; }
        public string sender_id_expiry { get; set; }
        public string sender_mobile_number { get; set; }
        public string sender_address { get; set; }
        public string sender_city { get; set; }
        public string sender_beneficiary_relationship { get; set; }
    }
}