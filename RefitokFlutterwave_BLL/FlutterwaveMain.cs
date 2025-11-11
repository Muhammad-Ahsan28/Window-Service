using Newtonsoft.Json;
using RefitokFlutterwave_BLL.DAO;
using RefitokFlutterwave_BLL.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using TerraPayBridgeAPI.Models;
using TerraPayBridgeAPI.Models.BL;

namespace RefitokFlutterwave_BLL
{
    // Author: Muhammad Ahsan
    public class FlutterwaveMain
    {
        public bool UseConsole { get; set; }
        private string EventLogName { get; set; }
        private EventLog MyLog { get; set; }
        private bool ServiceStarted { get; set; }
        private int SleepTime { get; set; }
        private Thread WorkThread { get; set; }
        private NotificationReqestOrderStatusDAO NotificationDAO { get; set; }
        DbObject dbo = new DbObject();       
        public void MakeLogEntry(string message)
        {
            if (Helper.UseConsole == true)
            {
                Console.WriteLine(message);
            }
            else
            {
                if (!EventLog.SourceExists(Helper.EventLogName))
                {
                    //'These are static methods thats why not accessible with instance variable
                    EventLog.CreateEventSource(Helper.EventLogName, Helper.EventLogName);//' Create Log  'These are static methods thats why not accessible with instance variable
                    MyLog.WriteEntry(message);   //'These are non static methods thats why only accessible with instance variable.
                }
                else
                {
                    MyLog.WriteEntry(message);   //'These are non static methods thats why only accessible with instance variable.
                }
            }
        }
        public bool HandleCertificationCheck(object sender, X509Certificate certificate, X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            //default
            return true;
        }
        private void FlutterwaveWindowService_Process()
        {
            ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(HandleCertificationCheck);
            while (ServiceStarted)
            {

                MakeLogEntry("-- Process Transaction Flutterwave function begin: " + DateTime.Now);
                try
                {
                    ProcessTransactions();
                }
                catch (Exception ex)
                {
                    MakeLogEntry("Error Process Transaction Flutterwave: " + ex.Message);
                }
                MakeLogEntry("-- Process Transaction Flutterwave function end: " + DateTime.Now);

                MakeLogEntry("-- Get Transaction Flutterwave Status function begin: " + DateTime.Now);
                try
                {
                    GetTransactionStatus();
                }
                catch (Exception ex)
                {
                    MakeLogEntry("Error Get Transaction Flutterwave status function : " + ex.Message);
                }
                MakeLogEntry("-- Get Transaction Flutterwave status function end: " + DateTime.Now);

                if (ServiceStarted)
                {
                    //  TimeSpan timeSpan = new TimeSpan(0, 0, Helper.SleepTime);
                    TimeSpan timeSpan = new TimeSpan(0, Helper.SleepTime, 0);

                    MakeLogEntry("Sleeping for " + SleepTime.ToString() + ". Date:" + DateTime.Now.ToString());
                    Thread.Sleep(timeSpan);
                    MakeLogEntry("Flutterwave API has awakened. Date:" + DateTime.Now.ToString());

                    timeSpan = new TimeSpan(0, 0, 0);
                }
            }
            Thread.CurrentThread.Abort();
        }
        public void OnStart()
        {
            EventLogName = Helper.EventLogName;
            SleepTime = Helper.SleepTime; 
            MyLog = new EventLog();
            MyLog.Source = EventLogName;
            ThreadStart startThread;
            try
            {
                startThread = new ThreadStart(FlutterwaveWindowService_Process);
                WorkThread = new Thread(startThread);
                ServiceStarted = true;
                MakeLogEntry("Flutterwave SERVICE SUCCESFULLY STARTED. Date:" + DateTime.Now.ToString());
                WorkThread.Start();
            }
            catch (Exception ex)
            {
                MakeLogEntry("Flutterwave SERVICE FAILED TO START. Date:" + DateTime.Now.ToString());
            }
        }
        public void OnStop()
        {
            try
            {
                ServiceStarted = false;
                if (WorkThread != null && WorkThread.IsAlive)
                {
                    WorkThread.Abort();
                    TimeSpan timeSpan = new TimeSpan(0, 1, 0);
                    WorkThread.Join(timeSpan);
                    MakeLogEntry("Flutterwave SERVICE SUCCESFULLY STOPPED. Date:" + DateTime.Now.ToString());
                }
            }
            catch (Exception ex)
            {
                MakeLogEntry("Flutterwave SERVICE TO END. Date:" + DateTime.Now.ToString() + ". Exception: " + ex.Message.ToString());

            }
        }
        #region "Parallel Processing"
        private void GetBankBranches()
        {
            DataTable dt = new DataTable();
            DbObject dbo = new DbObject();
            int BankID = 0;
            string payref = "", BankCode = "";
            string msg = "";
            try
            {
                MakeLogEntry("Get Bank Branches Started...");
                dt = dbo.GetAllBanks();
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        MakeLogEntry("Total Number Of Banks " + dt.Rows.Count);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            BankID = Convert.ToInt32(row["BankId"]);
                            BankCode = Convert.ToString(row["Bankcode"]);
                            try
                            {
                                BankBranchesResponse TSQResponse = new BankBranchesResponse();
                                string RequestContent = string.Empty;
                                HttpClient client = new HttpClient();
                                string BaseURL = "";
                                string TransactionStatusURL = "";
                                string SecretKey = "";
                                SecretKey = ConfigurationManager.AppSettings["FlutterwaveLiveSecretKey"];
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
                                BaseURL = ConfigurationManager.AppSettings["FlutterwaveBanksBaseUrl"];
                                TransactionStatusURL = BaseURL + BankID + "/branches";
                                client.BaseAddress = new Uri(TransactionStatusURL);
                                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                HttpResponseMessage response = client.GetAsync(TransactionStatusURL).Result;

                                if (response.IsSuccessStatusCode)
                                {
                                    var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                                    TSQResponse = JsonConvert.DeserializeObject<BankBranchesResponse>(httpResponseResult);

                                    if (TSQResponse.status == "success")
                                    {
                                        for (int d = 0; d < TSQResponse.data.Count; d++)
                                        {
                                            dbo.Flutterwave_SaveBranches(TSQResponse.data[d].id, TSQResponse.data[d].branch_code, TSQResponse.data[d].branch_name, TSQResponse.data[d].swift_code, TSQResponse.data[d].bic, TSQResponse.data[d].bank_id, BankCode);
                                        }
                                    }
                                    dbo.Flutterwave_AddAPILog(0, Convert.ToString(BankID), "TransactionStatus", RequestContent, JsonConvert.SerializeObject(httpResponseResult));
                                }
                            }
                            catch (Exception ex)
                            {
                                msg = "Error Getting Banks to Flutterwave.  BankId: " + BankID + " :" + ex.Message.ToString();
                                MakeLogEntry(msg.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "Error Posting Transaction To Flutterwave.  TransactionId: " + BankID + ". Exception:" + ex.Message.ToString();
                MakeLogEntry(msg.ToString());
            }
        }
        private void ProcessTransactions() 
        {
            DataTable dt = new DataTable();
            DbObject dbo = new DbObject();
            int QueueID = 0;
            string payref = "", TransactionId = "";
            string msg = "";
            try
            {
                MakeLogEntry("Process Transaction Started...");
                dt = dbo.GetAllTransactions();
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        MakeLogEntry("Total Number Of Transactions " + dt.Rows.Count);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            DataRow row = dt.Rows[i];
                            QueueID = Convert.ToInt32(row["QueueID"]);
                            TransactionId = row["SendRef"].ToString();
                            try
                            {
                                SendTransaction(TransactionId, QueueID);
                            }
                            catch (Exception ex)
                            {
                                msg = "Error posting transaction to Flutterwave.  TransactionId: " + TransactionId + " :" + ex.Message.ToString();
                                MakeLogEntry(msg.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "Error Posting Transaction To Flutterwave.  TransactionId: " + TransactionId + ". Exception:" + ex.Message.ToString();
                MakeLogEntry(msg.ToString());
            }
        }
        private void SendTransaction(string TransactionId, int QueueId)
        {
            try
            {
                CreateTransactionBL _BLCT = new CreateTransactionBL();
                string deliveryMethodId = "" , receiveCountryCode = "";
                string type = "";
                CreateTransactionAPIResponseModel ResponseModel = new CreateTransactionAPIResponseModel();
                CreateTransactionResponseModel ResultModel = new CreateTransactionResponseModel();
                DataTable dt = new DataTable();
                dt = dbo.Flutterwave_GetTransactionDetail(TransactionId);
                if (dt.Rows.Count > 0)
                {
                    deliveryMethodId = dt.Rows[0]["deliveryMethodId"].ToString();
                    receiveCountryCode = dt.Rows[0]["receiveCountryCode"].ToString();
                }

                if (deliveryMethodId == Helper.BankDeposit) // Bank Deposit
                {
                    if (receiveCountryCode == "NG") // Country : Nigeria
                    {
                        BankDepositTransactionRequestModel BDModelNG = new BankDepositTransactionRequestModel();
                        BDModelNG = _BLCT.CreateBankDepositTransactionRequest_NG(TransactionId);
                        ResultModel = _BLCT.CreateBDTransaction(BDModelNG, TransactionId);
                        type = "-- BankDeposit-Nigeria";
                    }
                    else if (receiveCountryCode == "GH") // Country : Ghana
                    {
                        BankDepositTransactionRequestModelGhana BDModelGH = new BankDepositTransactionRequestModelGhana();
                        BDModelGH = _BLCT.CreateBankDepositTransactionRequest_Ghana(TransactionId);
                        ResultModel = _BLCT.CreateBDTransaction(BDModelGH, TransactionId);
                        type = "-- BankDeposit-Ghana";
                    }
                    else if (receiveCountryCode == "ZA") // Country : South Africa
                    {
                        BankDepositTransactionRequestModelSouthAfrica BDModelZA = new BankDepositTransactionRequestModelSouthAfrica();
                        BDModelZA = _BLCT.CreateBankDepositTransactionRequest_ZA(TransactionId);
                        ResultModel = _BLCT.CreateBDTransaction(BDModelZA, TransactionId);
                        type = "-- BankDeposit-SouthAfrica";
                    }
                }
                else if (deliveryMethodId == Helper.CashPickup) // Cash Pickup
                {
                    CashPickupTransactionRequestModel CPModel = new CashPickupTransactionRequestModel();
                    CPModel = _BLCT.CreateCashPickupTransactionRequest(TransactionId);
                    ResultModel = _BLCT.CreateCPTransaction(CPModel, TransactionId);
                    type = "-- CashPickup";
                }
                else if (deliveryMethodId == Helper.MobileWallet) // Mobile Money
                {
                    MobileMoneyTransactionRequestModel MMModel = new MobileMoneyTransactionRequestModel();
                    MMModel = _BLCT.CreateMobileMoneyTransactionRequest(TransactionId);
                    ResultModel = _BLCT.CreateMMTransaction(MMModel, TransactionId);
                    type = "-- MobileMoney";
                }
                string msg = "";
                if (ResultModel.status == "0")
                {
                    MakeLogEntry(type + "SendTransaction success: " + DateTime.Now);
                    ResponseModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(JsonConvert.SerializeObject(ResultModel.Response));
                    msg = "SendRef: " + TransactionId + "<br/> Flutterwave Transaction Reference No. : " + ResponseModel.data.id + " Flutterwave Response. : " + ResponseModel.data.complete_message;
                    dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(QueueId), TransactionId, msg, ResultModel.status, ResponseModel.data.id);
                    dbo.Flutterwave_DeleteQueue(Convert.ToInt32(QueueId));
                    dbo.Flutterwave_UpdateNotes(TransactionId, msg, "");
                    dbo.Flutterwave_UpdatePartnerRefNo(TransactionId, ResponseModel.data.id);
                    MakeLogEntry(msg);
                }
                else if (ResultModel.status == "1")
                {
                    MakeLogEntry(type + "SendTransaction Failed: " + DateTime.Now);
                    ResponseModel = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(JsonConvert.SerializeObject(ResultModel.Response));
                    string completeMsg = ResponseModel.data == null ? "" : ResponseModel.data.complete_message;
                    msg = "SendRef: " + TransactionId + "<br/> Flutterwave Response. : " + ResponseModel.message + ": "  + completeMsg;
                    dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(QueueId), TransactionId, msg, ResultModel.status, ResponseModel.data == null ? "" : ResponseModel.data.id);
                    dbo.Flutterwave_UpdateNotes(TransactionId, msg, "");
                    MakeLogEntry(msg);
                }
                else
                {
                    MakeLogEntry(type + "SendTransaction. Error: " + ResultModel.Desc + " Date:" + DateTime.Now.ToString());
                }
            }
            catch (Exception ex)
            {
                string msgLog = "";
                msgLog = "Error Sending Transaction TO Payer Flutterwave. SendRef is " + TransactionId + ". EXCEPTION: " + ex.Message.ToString();
                MakeLogEntry(msgLog.ToString());
            }
        }
        #endregion
        #region "Transaction Status Query"
        public void GetTransactionStatus()
        {
            MakeLogEntry("-- FlutterwaveCheckStatus Entered: " + DateTime.Now);
            DataSet dsTransStatus = new DataSet();
            string PartnerTransactionNumber = "";
            string TransactionType = "";
            string SendRef = "";
            string Id = "";
            string Reference = "";
            MakeLogEntry("-- Flutterwave: Transactions pending status: " + DateTime.Now);
            dsTransStatus = dbo.GetAllTransactionsForStatus();
            try
            {
                if (dsTransStatus != null && dsTransStatus.Tables.Count > 0 && dsTransStatus.Tables[0].Rows.Count != 0)
                {
                    MakeLogEntry("-- Flutterwave: Getting pending Transactions found records: " + DateTime.Now);
                    for (int i = 0; i < dsTransStatus.Tables[0].Rows.Count; i++)
                    {
                        SendRef = dsTransStatus.Tables[0].Rows[i]["Transactionid"].ToString();
                        Id = dsTransStatus.Tables[0].Rows[i]["Id"].ToString();
                        Reference = dsTransStatus.Tables[0].Rows[i]["Reference"].ToString();
                        CreateTransactionAPIResponseModel TSQResponse = new CreateTransactionAPIResponseModel();
                        MakeLogEntry("Flutterwave: loop count " + i + ". Date:" + DateTime.Now.ToString());

                        string RequestContent = string.Empty;
                        string msg = "";
                        HttpClient client = new HttpClient();
                        string BaseURL = "";
                        string TransactionStatusURL = "";
                        string SecretKey = "";
                        SecretKey = ConfigurationManager.AppSettings["FlutterwaveSecretKey"];
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
                        BaseURL = Helper.FlutterwaveBaseUrl;
                        TransactionStatusURL = BaseURL + Reference + "";
                        client.BaseAddress = new Uri(TransactionStatusURL);
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        HttpResponseMessage response = client.GetAsync(TransactionStatusURL).Result;                       

                        if (response.IsSuccessStatusCode)
                        {
                            var httpResponseResult = response.Content.ReadAsStringAsync().Result;
                            TSQResponse = JsonConvert.DeserializeObject<CreateTransactionAPIResponseModel>(httpResponseResult);

                            if (TSQResponse.status == "success")
                            {
                                if (TSQResponse.data.status == "SUCCESSFUL")
                                {
                                    MakeLogEntry("-- Flutterwave Transaction Successful: " + DateTime.Now);
                                    msg = "Transaction Paid Successfully :  Flutterwave Transaction Reference No. : " + TSQResponse.data.id + " Flutterwave Response. : " + TSQResponse.data.complete_message;
                                    dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(Id), SendRef, msg, "P", TSQResponse.data.id);
                                    dbo.Flutterwave_DeleteToken(Convert.ToInt32(Id));
                                    dbo.Flutterwave_UpdateStatusToPaid(SendRef, "", "", msg);
                                    dbo.Flutterwave_UpdateNotes(SendRef, msg, "");
                                }
                                else if(TSQResponse.data.status == "FAILED")
                                {
                                    MakeLogEntry("-- Flutterwave Transaction Failed: " + DateTime.Now);
                                    msg = "Transaction Failed :  Flutterwave Transaction Reference No. : " + TSQResponse.data.id + " Flutterwave Response. : " + TSQResponse.data.complete_message;
                                    dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(Id), SendRef, msg, "P", TSQResponse.data.id);
                                    dbo.Flutterwave_DeleteToken(Convert.ToInt32(Id));
                                  //  dbo.Flutterwave_CancellTransaction(SendRef, "", "", msg);
                                    dbo.Flutterwave_UpdateNotes(SendRef, msg, "");
                                }
                            }
                            else if (TSQResponse.status == "error")
                            {
                                MakeLogEntry("-- Flutterwave Transaction Failed: " + DateTime.Now);
                                string completeMsg = TSQResponse.data == null ? "" : TSQResponse.data.complete_message;
                                msg = "Transaction Failed : Flutterwave Transaction Reference No. : " + TSQResponse.data.id + " Flutterwave Response. : " + completeMsg;
                                dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(Id), SendRef, msg, "P", TSQResponse.data.id);
                                dbo.Flutterwave_DeleteToken(Convert.ToInt32(Id));
                                //  dbo.Flutterwave_CancellTransaction(SendRef, "", "", msg);
                                dbo.Flutterwave_UpdateNotes(SendRef, msg, "");
                            }
                            else
                            {
                                dbo.Flutterwave_InsertQueueHistory(Convert.ToInt32(Id), SendRef, msg, "P", TSQResponse.data.id);
                            }                         
                            dbo.Flutterwave_AddAPILog(0, SendRef, "TransactionStatus", TransactionStatusURL, JsonConvert.SerializeObject(httpResponseResult));
                        }
                    }
                }
                else
                {
                    MakeLogEntry("-- Flutterwave: No record found in pending status: " + DateTime.Now);
                }
            }
            catch (Exception ex)
            {
                MakeLogEntry("--Flutterwave Exception: " + ex.Message + " Date:" + DateTime.Now.ToString());
                Console.WriteLine(ex.Message);
            }
        }
        #endregion Transaction Status"
    }
}