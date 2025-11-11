using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TerraPayBridgeAPI.Models
{
    public class CreateTransactionAPIResponseModel
    {
        public string status { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }
    public class Data
    {
        public string id { get; set; }
        public string account_number { get; set; }
        public string bank_code { get; set; }
        public string full_name { get; set; }
        public DateTime created_at { get; set; }
        public string currency { get; set; }
        public string debit_currency { get; set; }
        public string amount { get; set; }
        public string fee { get; set; }
        public string status { get; set; }
        public string reference { get; set; }
        public List<ResponseMeta> meta { get; set; }
        public string narration { get; set; }
        public string complete_message { get; set; }
        public int requires_approval { get; set; }
        public int is_approved { get; set; }
        public string bank_name { get; set; }
    }

    public class ResponseMeta
    {
        public string Sender { get; set; }
        public string SenderAddress { get; set; }
        public string SenderCountry { get; set; }
        public string SenderMobileNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string BeneficiaryCountry { get; set; }
        public string Address { get; set; }
        public string MobileNumber { get; set; }
        public string MerchantName { get; set; }
        public string AccountNumber { get; set; }
        public string RoutingNumber { get; set; }
        public bool IsCashPickup { get; set; }
    }

}