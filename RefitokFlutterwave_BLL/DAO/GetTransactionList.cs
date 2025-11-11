using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RefitokFlutterwave_BLL.DAO
{

    
    public class RetunResponses
    {
        public string APIHealthResponse;
        public string DeliveryTypeResponse;
        public string PayoutResponse;
        public string StateIdMethodResponse;
        public string SenderClientResponse;
        public string ReceiverClientResponse;
        public string CalculateResponse;
        public string TransactionPostResponse;
        public string TransactionGetResponse;
    }
    public class ResponseOBject
    {
        public int statusCode { get; set; }
        public err[] err { get; set; }
        public result result { get; set; }
    }
    public class SenderClient
    {
        public long clientId { get; set; }
        public string dateOfBirth { get; set; }
        public List<SenderPhone> phones { get; set; }
        public List<SenderBank> banks { get; set; }
        public List<Senderids> ids { get; set; }
        public string countryIso3 { get; set; }
        public string birthCountryIso3 { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string firstLastName { get; set; }
        public string secondLastName { get; set; }
        public string address1 { get; set; }
        public int stateId { get; set; }
        public string city { get; set; }
        public string zip { get; set; }
        public int clientTypeId { get; set; }
        public string email { get; set; }
        public string employer { get; set; }
        public string employerAddress { get; set; }
        public string employerPhone { get; set; }
        public SenderOccupation occupation { get; set; }
    }
    public class SenderOccupation
    {
        public int titleId { get; set; }
        public int industryId { get; set; }
        public int occupationId { get; set; }
    }
    public class Senderids
    {
        public string number { get; set; }
        public int id { get; set; }
        public int typeId { get; set; }
        public string issuedBy { get; set; }
        public string expirationDate { get; set; }
        public string image { get; set; }
        public string imageFormat { get; set; }
    }
    public class SenderPhone
    {
        public long id { get; set; }
        public int statusId { get; set; }
        public string phone { get; set; }
        public int phoneTypeId { get; set; }
    }
    public class BankGet
    {
        public int id { get; set; }
        public string name { get; set; }
        public int accountTypeRequired { get; set; }
        public int branchCodeRequired { get; set; }
        public List<int> repIds { get; set; }
    }
    public class ReceiverOccupation
    {
        public int titleId { get; set; }
        public int industryId { get; set; }
        public int occupationId { get; set; }
    }
    public class Receiverids
    {
        public string number { get; set; }
        public int id { get; set; }
        public int typeId { get; set; }
        public string issuedBy { get; set; }
        public string expirationDate { get; set; }
        public string image { get; set; }
        public string imageFormat { get; set; }
    }
    public class ReceiverPhone
    {
        public long id { get; set; }
        public int statusId { get; set; }
        public string phone { get; set; }
        public int phoneTypeId { get; set; }
    }
    public class SenderBank
    {
        public int countryBankId { get; set; }
        public int id { get; set; }
        public string branch { get; set; }
        public string accountNumber { get; set; }
        public int typeId { get; set; }
    }
    public class ReceiverBank
    {
        public int countryBankId { get; set; }
        public long id { get; set; }
        public string branch { get; set; }
        public string accountNumber { get; set; }
        public string typeId { get; set; }
    }
    public class Calculate
    {
        public string payoutRepId { get; set; }
        public string payoutLocationId { get; set; }
        public int productId { get; set; }
        public string payoutCountryIso3 { get; set; }
        public string payoutCurrencyIso3 { get; set; }
        public string sendingCurrencyIso3 { get; set; }
        public int payoutBankId { get; set; }
        public int payoutClientId { get; set; }
        public int sendingClientId { get; set; }
        public double amount { get; set; }
        public int scenarioId { get; set; }
        public int deliveryMethodId { get; set; }
    }
    public class calculateResponse
    {
        public double sendingPrincipal { get; set; }
        public double payoutPrincipal { get; set; }
        public double displayRate { get; set; }
        public double totalFeeAmount { get; set; }
        public double totalSale { get; set; }
        public double salesTax { get; set; }
        public List<string> warnings { get; set; }
    }
    public class TransactionsPost
    {
        public string payoutRepId { get; set; }
        public string payoutLocationId { get; set; }
        public int productId { get; set; }
        public string payoutCountryIso3 { get; set; }
        public string payoutCurrencyIso3 { get; set; }
        public string sendingCurrencyIso3 { get; set; }
        public int payoutBankId { get; set; }
        public int payoutClientId { get; set; }
        public int sendingClientId { get; set; }
        public double amount { get; set; }
        public int scenarioId { get; set; }
        public int deliveryMethodId { get; set; }
        public calculateResponse calculateResult { get; set; }
        public int purposeId { get; set; }
        public string source { get; set; }
        public int relationshipId { get; set; }
        public string relationship { get; set; }
        public int payoutPhoneId { get; set; }
        public string folio { get; set; }
        public bool senderPepStatus { get; set; }
        public bool ignoreNonBlockingIssues { get; set; }
        public bool ignoreDuplicates { get; set; }
    }
    public class TransactionPostResponse
    {
        public long mtn { get; set; }
        public string folio { get; set; }
        public string status { get; set; }
        public int statusId { get; set; }
        public string onHoldStatus { get; set; }
        public FinancialData financialData { get; set; }
        public List<ComplienceIssues> complianceIssues { get; set; }
        public List<string> complianceWarnings { get; set; }
        public List<long> potentialDuplicates { get; set; }
        public List<string> errors { get; set; }
    }
    public class ComplienceIssues
    {
        public string message { get; set; }
        public bool isBlocking { get; set; }
        public int clientId { get; set; }
    }
    public class FinancialData
    {
        public double sendingPrincipal { get; set; }
        public double payoutPrincipal { get; set; }
        public double displayRate { get; set; }
        public double totalFeeAmount { get; set; }
        public double totalSale { get; set; }
        public double salesTax { get; set; }
        public List<object> warnings { get; set; }
    }
    public class PayoutOptions
    {
        public int payerId { get; set; }
        public string countryIso3 { get; set; }
        public string currencyIso3 { get; set; }
        public int serviceId { get; set; }
        public bool locationRequired { get; set; }
    }
    public class Purposes
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class Services
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class ClientRelationship
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class idTypes
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class ReceiverClient
    {
        public long clientId { get; set; }
        public string dateOfBirth { get; set; }
        public List<ReceiverPhone> phones { get; set; }
        public List<ReceiverBank> banks { get; set; }
        public List<Receiverids> ids { get; set; }
        public string countryIso3 { get; set; }
        public string birthCountryIso3 { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string firstLastName { get; set; }
        public string secondLastName { get; set; }
        public string address1 { get; set; }
        public int stateId { get; set; }
        public string city { get; set; }
        public string zip { get; set; }
        public int clientTypeId { get; set; }
        public string email { get; set; }
        public string employer { get; set; }
        public string employerAddress { get; set; }
        public string employerPhone { get; set; }
        public ReceiverOccupation occupation { get; set; }
    }
    public class GetTransactionDbData
    {
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string sender_phone { get; set; }
        public string receiver_phone { get; set; }
        public string countryiso3 { get; set; }
        public string firstName { get; set; }
        public string firstLastName { get; set; }
        public string secondLastName { get; set; }
        public string address1 { get; set; }
        public string stateId { get; set; }
        public string city { get; set; }
        public string zip { get; set; }
        public string clientTypeId { get; set; }        
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
        public string Messages { get; set; }
        public string StatusCode { get; set; }
        public string Notes { get; set; }
    }
    public class TransactionGetStatus
    {
        public long mtn { get; set; }
        public string folio { get; set; }
        public string status { get; set; }
        public int statusId { get; set; }
        public string onHoldStatus { get; set; }
        public string progressStatus { get; set; }
        public int progressStatusId { get; set; }
        public string payoutNotes { get; set; }
        public string payoutDate { get; set; }
        public string closeDate { get; set; }
        public FinancialData financialData { get; set; }
    }
    public class err
    {
        public string code { get; set; }
        public string title { get; set; }
        public string message { get; set; }
        public string additionalInfo { get; set; }
        public string error { get; set; }
    }
    class States
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    public class result
    {
        public string message { get; set; }
    }
    public class OmnexErrorResponse
    {
        public string error { get; set; }
        public int errorCode { get; set; }
        public string message { get; set; }
    }
    //public class ResponseOBject
    //{
    //    public string ErrorCode { get; set; }
    //    public string ErrorMessage { get; set; }
    //    public string Success { get; set; }
    //}

}
