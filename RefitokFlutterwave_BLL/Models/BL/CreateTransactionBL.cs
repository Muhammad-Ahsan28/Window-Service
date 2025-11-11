using Newtonsoft.Json;
using RefitokFlutterwave_BLL.DAO;
using RefitokFlutterwave_BLL.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace TerraPayBridgeAPI.Models.BL
{
    public class CreateTransactionBL
    {
        DbObject _DbObject;
        public CreateTransactionBL()
        {
             _DbObject = new DbObject();
        }
        public BankDepositTransactionRequestModel CreateBankDepositTransactionRequest_NG(String SendRef)
        {
            BankDepositTransactionRequestModel model = new BankDepositTransactionRequestModel();
            TransactionDetailModel transactions = GetTransations(SendRef);
           
            model.account_number = transactions.AccountNumber;
            model.account_bank = transactions.bankCode;
            model.narration = "Bank Deposit Transaction";
            model.amount = transactions.receiveAmount;
            model.reference = transactions.reference;
            model.currency = transactions.destinationCurrency;
            model.debit_currency = transactions.sendcurrency;
            model.beneficiary_name = transactions.receiverFullName;

            MetaData trans = new MetaData();
            List<MetaData> transList = new List<MetaData>();
            trans.sender = transactions.senderFullName;
            trans.sender_address = transactions.senderAddress;
            trans.sender_country = transactions.SenderCountry;
            trans.sender_city = transactions.senderCity;
            trans.sender_id_number = transactions.SenderIDNumber;
            trans.sender_id_type = transactions.SenderIDType;
            trans.sender_id_expiry = transactions.SenderIDExpiryDate;
            trans.sender_mobile_number = transactions.senderPhone;
            trans.sender_occupation = transactions.senderOccupation;
            trans.sender_beneficiary_relationship = transactions.receiverRelationship;
            trans.first_name = transactions.receiverFirstName;
            trans.last_name = transactions.receiverMiddleName;
            trans.merchant_name = "Flutterwave";
            trans.mobile_number = transactions.receiverMobile;
            trans.email = transactions.receiverEmail;
            trans.beneficiary_country = transactions.receiveCountryCode;
            trans.transfer_purpose = transactions.transactionPurpose;
            trans.recipient_address = transactions.receiverAddress;
            trans.beneficiary_occupation = transactions.receiverOccupation;
            transList.Add(trans);
            model.meta = transList;

            return model;
        }
        public BankDepositTransactionRequestModelGhana CreateBankDepositTransactionRequest_Ghana(String SendRef)
        {
            BankDepositTransactionRequestModelGhana model = new BankDepositTransactionRequestModelGhana();
            TransactionDetailModel transactions = GetTransations(SendRef);

            model.account_number = transactions.AccountNumber;
            model.account_bank = transactions.bankCode;
            model.narration = "Bank Deposit Transaction";
            model.amount = transactions.receiveAmount;
            model.currency = transactions.destinationCurrency;
            model.destination_branch_code = transactions.BankBranch;
            model.reference = transactions.reference;
            model.debit_currency = transactions.sendcurrency;
            model.beneficiary_name = transactions.receiverFullName;            

            return model;
        }
        public BankDepositTransactionRequestModelSouthAfrica CreateBankDepositTransactionRequest_ZA(String SendRef)
        {
            BankDepositTransactionRequestModelSouthAfrica model = new BankDepositTransactionRequestModelSouthAfrica();
            TransactionDetailModel transactions = GetTransations(SendRef);

            model.account_number = transactions.AccountNumber;
            model.account_bank = transactions.bankCode;
            model.narration = "Bank Deposit Transaction";
            model.amount = transactions.receiveAmount;
            model.currency = transactions.destinationCurrency;
            model.reference = transactions.reference;
            model.debit_currency = transactions.sendcurrency;
            model.beneficiary_name = transactions.receiverFullName;

            MetaSA trans = new MetaSA();            
            trans.first_name = transactions.receiverFirstName;
            trans.last_name = transactions.receiverLastName;
            trans.mobile_number = transactions.receiverMobile;
            trans.email = transactions.receiverEmail;
            trans.recipient_address = transactions.receiverAddress;
            model.meta = trans;

            return model;
        }
        public TransactionDetailModel GetTransations(string sendRef)
        {
            TransactionDetailModel model = new TransactionDetailModel();
            DataTable dt = new DataTable();
            dt = _DbObject.Flutterwave_GetTransactionDetail(sendRef);

            if (dt.Rows.Count > 0)
            {
                model.id = dt.Rows[0]["PKID"].ToString();
                model.bankCode = dt.Rows[0]["account_bank"].ToString();
                model.AccountNumber = dt.Rows[0]["account_number"].ToString();
                model.BankBranch = dt.Rows[0]["BankBranch"].ToString();
                model.sendcurrency = dt.Rows[0]["Sendcurrency"].ToString();
                model.destinationCurrency = dt.Rows[0]["destinationCurrency"].ToString();
                model.reference = dt.Rows[0]["reference"].ToString();
                model.receiveAmount = dt.Rows[0]["receiveAmount"].ToString();
                model.transactionPurpose = dt.Rows[0]["transactionPurpose"].ToString();
                model.deliveryMethodId = dt.Rows[0]["deliveryMethodId"].ToString();
                model.senderFullName = dt.Rows[0]["SenderFullName"].ToString();
                model.senderFirstName = dt.Rows[0]["senderFirstName"].ToString();
                model.senderLastName = dt.Rows[0]["senderLastName"].ToString();
                model.senderMiddleName = dt.Rows[0]["senderMiddleName"].ToString();
                model.senderOccupation = dt.Rows[0]["senderOccupation"].ToString();
                model.senderPhone = dt.Rows[0]["SenderMobileNumber"].ToString();
                model.SenderCountry = dt.Rows[0]["SenderCountry"].ToString();
                model.senderAddress = dt.Rows[0]["senderAddress"].ToString();
                model.senderCity = dt.Rows[0]["senderCity"].ToString();
                model.senderZip = dt.Rows[0]["senderZip"].ToString();
                model.senderState = dt.Rows[0]["senderState"].ToString();
                model.senderEmail = dt.Rows[0]["SenderEmail"].ToString();
                model.SenderDateOfBirth = dt.Rows[0]["SenderDateOfBirth"].ToString();
                model.SenderNationality = dt.Rows[0]["SenderNationality"].ToString();
                model.receiverFullName = dt.Rows[0]["ReceiverFullName"].ToString();
                model.receiverFirstName = dt.Rows[0]["receiverFirstName"].ToString();
                model.receiverLastName = dt.Rows[0]["receiverLastName"].ToString();
                model.receiverMiddleName = dt.Rows[0]["receiverMiddleName"].ToString();
                model.destinationCountry = dt.Rows[0]["destinationCountry"].ToString();
                model.receiveCountryCode = dt.Rows[0]["receiveCountryCode"].ToString();
                model.receiverMobile = dt.Rows[0]["receiverMobile"].ToString();
                model.receiverEmail = dt.Rows[0]["receiverEmail"].ToString();
                model.receiverAddress = dt.Rows[0]["receiverAddress"].ToString();
                model.receiverCity = dt.Rows[0]["receiverCity"].ToString();
                model.receiverOccupation = dt.Rows[0]["receiverOccupation"].ToString();
                model.receiverNationality = dt.Rows[0]["receiverNationality"].ToString();
                model.receiverRelationship = dt.Rows[0]["receiverRelationship"].ToString();
                model.SenderIDNumber = dt.Rows[0]["sender_id_number"].ToString();
                model.SenderIDType = dt.Rows[0]["sender_id_type"].ToString();
                model.SenderIDExpiryDate = dt.Rows[0]["sender_id_expiry"].ToString();
                model.LocationID = dt.Rows[0]["LocationID"].ToString();

            }
            return model;
        }
        public CreateTransactionResponseModel CreateBDTransaction(dynamic model, string SendRef)
        {
            string RequestContent = string.Empty;
            CreateTransactionAPIResponseModel SuccessResultModel = new CreateTransactionAPIResponseModel();
            CreateTransactionResponseModel ResultModel = new CreateTransactionResponseModel();
            try
            {
                HttpClient client = new HttpClient();
                string BaseURL = "";
                string CreateTransactionURL = "";
                string SecretKey = "";
                BaseURL = ConfigurationManager.AppSettings["FlutterwaveBaseUrl"];
                SecretKey = ConfigurationManager.AppSettings["FlutterwaveSecretKey"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
                CreateTransactionURL = Helper.FlutterwaveBaseUrl;
                client.BaseAddress = new Uri(CreateTransactionURL);
                var htpContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                RequestContent = JsonConvert.SerializeObject(client) + "  Request Body : " + JsonConvert.SerializeObject(model) + "  URL : " + CreateTransactionURL;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpResponseMessage response = client.PostAsync(CreateTransactionURL, htpContent).Result;
                //_DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction", RequestContent, JsonConvert.SerializeObject(response));
                if (response.IsSuccessStatusCode)
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    if (httpResponseResult == "")
                    {
                        ResultModel.Desc = "API Return an Error.";
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        return ResultModel;
                    }
                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);

                    if (SuccessResultModel.status == "success")
                    {
                        if (SuccessResultModel.data.status == "NEW" || SuccessResultModel.data.status == "PENDING" || SuccessResultModel.data.status == "SUCCESSFUL")
                        {
                            ResultModel.status = "0";
                            ResultModel.Error = false;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Success", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                        else if (SuccessResultModel.data.status == "FAILED")
                        {
                            ResultModel.status = "1";
                            ResultModel.Error = true;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Failed", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                    }
                    else if (SuccessResultModel.status == "error")
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                    else
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                }
                else
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);
                    ResultModel.Desc = SuccessResultModel.message;
                    ResultModel.status = "1";
                    ResultModel.Error = true;
                    ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                    _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                }
                return ResultModel;
            }
            catch (Exception ex)
            {
                ResultModel.Desc = "API Return an Exception.";
                ResultModel.status = "1";
                ResultModel.Error = true;
                ResultModel.Response = JsonConvert.SerializeObject(ex);
                _DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction-Exception", RequestContent, ex.Message);
                return ResultModel;
            }
        }
        public CashPickupTransactionRequestModel CreateCashPickupTransactionRequest(String SendRef)
        {
            CashPickupTransactionRequestModel model = new CashPickupTransactionRequestModel();
            TransactionDetailModel transactions = GetTransations(SendRef);
            model.account_bank = transactions.LocationID;
            model.narration = "CashPickup Transaction";
            model.amount = transactions.receiveAmount;
            model.reference = transactions.reference;
            model.currency = transactions.destinationCurrency;
            model.debit_currency = transactions.sendcurrency;
            model.beneficiary_name = transactions.receiverFullName;

            CashPickupMeta trans = new CashPickupMeta();
            List<CashPickupMeta> transList = new List<CashPickupMeta>();
            trans.is_cash_pickup = true;
            trans.mobile_number = transactions.receiverMobile;
            trans.email = transactions.receiverEmail;
            trans.beneficiary_country = transactions.receiveCountryCode;
            trans.recipient_address = transactions.receiverAddress;
            trans.sender = transactions.senderFullName;
            trans.sender_address = transactions.senderAddress;
            trans.sender_country = transactions.SenderCountry;
            trans.sender_id_number = transactions.SenderIDNumber;
            trans.sender_id_type = transactions.SenderIDType;
            trans.sender_id_expiry = transactions.SenderIDExpiryDate;
            trans.sender_mobile_number = transactions.senderPhone;
            trans.sender_city = transactions.senderCity;
            trans.sender_beneficiary_relationship = transactions.receiverRelationship;            
            transList.Add(trans);
            model.meta = transList;

            return model;
        }
        public CreateTransactionResponseModel CreateCPTransaction(CashPickupTransactionRequestModel model, string SendRef)
        {
            string RequestContent = string.Empty;
            CreateTransactionAPIResponseModel SuccessResultModel = new CreateTransactionAPIResponseModel();
            CreateTransactionResponseModel ResultModel = new CreateTransactionResponseModel();
            try
            {
                HttpClient client = new HttpClient();
                string BaseURL = "";
                string CreateTransactionURL = "";
                string SecretKey = "";
                BaseURL = ConfigurationManager.AppSettings["FlutterwaveBaseUrl"];
                SecretKey = ConfigurationManager.AppSettings["FlutterwaveSecretKey"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
                CreateTransactionURL = Helper.FlutterwaveBaseUrl;
                client.BaseAddress = new Uri(CreateTransactionURL);
                var htpContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                RequestContent = JsonConvert.SerializeObject(client) + "  Request Body : " + JsonConvert.SerializeObject(model) + "  URL : " + CreateTransactionURL;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpResponseMessage response = client.PostAsync(CreateTransactionURL, htpContent).Result;
              //  _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction", RequestContent, JsonConvert.SerializeObject(response));
                if (response.IsSuccessStatusCode)
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    if (httpResponseResult == "")
                    {
                        ResultModel.Desc = "API Return an Error.";
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        return ResultModel;
                    }

                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);

                    if (SuccessResultModel.status == "success")
                    {
                        if (SuccessResultModel.data.status == "NEW" || SuccessResultModel.data.status == "PENDING" || SuccessResultModel.data.status == "SUCCESSFUL")
                        {
                            ResultModel.status = "0";
                            ResultModel.Error = false;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction-Success", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                        else if (SuccessResultModel.data.status == "FAILED")
                        {
                            ResultModel.status = "1";
                            ResultModel.Error = true;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction-Failed", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                    }
                    else if (SuccessResultModel.status == "error")
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                    else
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                  //  _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                }
                else
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);
                    ResultModel.Desc = SuccessResultModel.message;
                    ResultModel.status = "1";
                    ResultModel.Error = true;
                    ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                    _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransactio-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                }
                return ResultModel;
            }
            catch (Exception ex)
            {
                ResultModel.Desc = "API Return an Exception.";
                ResultModel.status = "1";
                ResultModel.Error = true;
                ResultModel.Response = JsonConvert.SerializeObject(ex);
                _DbObject.Flutterwave_AddAPILog(0, SendRef, "CashpickupSendTransaction-Exception", RequestContent,ex.Message);
                return ResultModel;
            }
        }
        public MobileMoneyTransactionRequestModel CreateMobileMoneyTransactionRequest(String SendRef)
        {
            MobileMoneyTransactionRequestModel model = new MobileMoneyTransactionRequestModel();
            TransactionDetailModel transactions = GetTransations(SendRef);

            model.account_number = transactions.receiverMobile;
            model.account_bank = transactions.LocationID;
            model.amount = transactions.receiveAmount;
            model.currency = transactions.destinationCurrency;
            model.reference = transactions.reference;
            model.debit_currency = transactions.sendcurrency;
            model.beneficiary_name = transactions.receiverFullName;

            MobileMoneyMeta trans = new MobileMoneyMeta();
            List<MobileMoneyMeta> transList = new List<MobileMoneyMeta>();
            trans.sender = transactions.senderFullName;
            trans.sender_country = transactions.SenderCountry;            
            trans.mobile_number = transactions.senderPhone;
            transList.Add(trans);
            model.meta = transList;

            return model;
        }
        public CreateTransactionResponseModel CreateMMTransaction(MobileMoneyTransactionRequestModel model, string SendRef)
        {
            string RequestContent = string.Empty;
            CreateTransactionAPIResponseModel SuccessResultModel = new CreateTransactionAPIResponseModel();
            CreateTransactionResponseModel ResultModel = new CreateTransactionResponseModel();
            try
            {
                HttpClient client = new HttpClient();
                string BaseURL = "";
                string CreateTransactionURL = "";
                string SecretKey = "";
                BaseURL = ConfigurationManager.AppSettings["FlutterwaveBaseUrl"];
                SecretKey = ConfigurationManager.AppSettings["FlutterwaveSecretKey"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
                CreateTransactionURL = Helper.FlutterwaveBaseUrl;
                client.BaseAddress = new Uri(CreateTransactionURL);
                var htpContent = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                RequestContent = JsonConvert.SerializeObject(client) + "  Request Body : " + JsonConvert.SerializeObject(model) + "  URL : " + CreateTransactionURL;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpResponseMessage response = client.PostAsync(CreateTransactionURL, htpContent).Result;
                //_DbObject.Flutterwave_AddAPILog(0, SendRef, "BankDepositSendTransaction", RequestContent, JsonConvert.SerializeObject(response));
                if (response.IsSuccessStatusCode)
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    if (httpResponseResult == "")
                    {
                        ResultModel.Desc = "API Return an Error.";
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        return ResultModel;
                    }
                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);

                    if (SuccessResultModel.status == "success")
                    {
                        if (SuccessResultModel.data.status == "NEW" || SuccessResultModel.data.status == "PENDING" || SuccessResultModel.data.status == "SUCCESSFUL")
                        {
                            ResultModel.status = "0";
                            ResultModel.Error = false;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Success", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                        else if (SuccessResultModel.data.status == "FAILED")
                        {
                            ResultModel.status = "1";
                            ResultModel.Error = true;
                            ResultModel.Desc = SuccessResultModel.data.complete_message;
                            ResultModel.Reference = SuccessResultModel.data.id.ToString();
                            ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                            _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Failed", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                        }
                    }
                    else if (SuccessResultModel.status == "error")
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                    else
                    {
                        ResultModel.status = "1";
                        ResultModel.Error = true;
                        ResultModel.Desc = SuccessResultModel.message;
                        //ResultModel.Reference = SuccessResultModel.data.id.ToString();
                        ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                        _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                    }
                }
                else
                {
                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                    SuccessResultModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);
                    ResultModel.Desc = SuccessResultModel.message;
                    ResultModel.status = "1";
                    ResultModel.Error = true;
                    ResultModel.Response = JsonConvert.DeserializeObject<dynamic>(httpResponseResult);
                    _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Error", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                }
                return ResultModel;
            }
            catch (Exception ex)
            {
                ResultModel.Desc = "API Return an Exception.";
                ResultModel.status = "1";
                ResultModel.Error = true;
                ResultModel.Response = JsonConvert.SerializeObject(ex);
                _DbObject.Flutterwave_AddAPILog(0, SendRef, "MobileMoneySendTransaction-Exception", RequestContent, ex.Message);
                return ResultModel;
            }
        }
    }
}