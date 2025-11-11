using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RefitokFlutterwave_BLL.Models
{
    public class TransactionDetailModel
    {
        public string id { get; set; }       
        public string bankCode { get; set; }
        public string sendcurrency { get; set; }
        public string destinationCurrency { get; set; }
        public string amount { get; set; }
        public string description { get; set; }
        public string AccountNumber { get; set; }
        public string BankBranch { get; set; }
        public string reference { get; set; }
        public string SenderCountry { get; set; }
        public string destinationCountry { get; set; }
        public string transactionDate { get; set; }
        public string receiveAmount { get; set; }
        public string exchangeRate { get; set; }
        public string transactionPurpose { get; set; }
        public string senderFullName { get; set; }
        public string senderFirstName { get; set; }
        public string senderMiddleName { get; set; }
        public string senderLastName { get; set; }
        public string senderAddress { get; set; }
        public string senderCity { get; set; }
        public string senderZip { get; set; }
        public string senderState { get; set; }
        public string senderPhone { get; set; }
        public string senderOccupation { get; set; }
        public string senderEmail { get; set; }
        public string SenderDateOfBirth { get; set; }
        public string SenderNationality { get; set; }
        public string receiverFullName { get; set; }
        public string receiverFirstName { get; set; }
        public string receiverMiddleName { get; set; }
        public string receiverLastName { get; set; }
        public string receiverRelationship { get; set; }
        public string receiverMobile { get; set; }
        public string receiverEmail { get; set; }
        public string receiveCountryCode { get; set; }
        public string receiverCity { get; set; }
        public string receiverAddress { get; set; }
        public string receiverOccupation { get; set; }
        public string receiverNationality { get; set; }
        public string SenderIDNumber { get; set; }
        public string SenderIDType { get; set; }
        public string SenderIDExpiryDate { get; set; }
        public string deliveryMethodId { get; set; }
        public string LocationID { get; set; }
    }
}