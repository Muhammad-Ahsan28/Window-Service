using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Threading.Tasks;
using RefitokFlutterwave_BLL.DataBase;
using RefitokFlutterwave_BLL.Models;
using System.Data.SqlClient;

namespace RefitokFlutterwave_BLL.DAO
{
    public class DbObject
    {                                                                     
        private string sqlconn = ConfigurationManager.ConnectionStrings["connectionstringname"].ConnectionString;
        public DataTable GetAllTransactions()
        {
            DataSet DS = null;
            DataTable dt = null;
            try
            {
                using (DbStruct Dbstr = new DbStruct())
                {
                    DS = Dbstr.GetAllRecords("Flutterwave_QueueGetTransactions");
                    if (DS != null)
                    {
                        dt = DS.Tables[0];
                    }
                }
            }
            catch(Exception ex)
            {
            }
            return dt;
        }
        public DataTable GetAllBanks()
        {
            DataSet DS = null;
            DataTable dt = null;
            try
            {
                using (DbStruct Dbstr = new DbStruct())
                {
                    DS = Dbstr.GetAllRecords("Flutterwave_GetAllBanksforBranches");
                    if (DS != null)
                    {
                        dt = DS.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return dt;
        }
        public DataTable Flutterwave_GetTransactionDetail(string SendRef)
        {
            DataSet ds = new DataSet();
            DataTable dt = null;
            ds = SqlHelper.ExecuteDataset(sqlconn, "Flutterwave_GetTransactionDetail", SendRef);
            if (ds != null)
            {
                dt = ds.Tables[0];
            }
            return dt;
        }
        public int Flutterwave_AddAPILog(int ID, string Sendref, string EndPoint, string Request, string Response)
        {

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "Flutterwave_AddAPILog", ID, Sendref, EndPoint, Request, Response);
            return 1;

        }
        public int Flutterwave_InsertQueueHistory(int ID, string TransactionRefNo, string Message, string Status, string TokenNo)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "InsertFlutterwaveQueueHistory", ID, Message, Status, TokenNo, TransactionRefNo);
            return 1;

        }
        public int Flutterwave_SaveBranches(int BranchID, string BranchCode, string BranchName, string SwiftCode, string bic, int BankId, string BankCode)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "Flutterwave_SaveBranches", BranchID, BranchCode, BranchName, SwiftCode, bic, BankId, BankCode);
            return 1;

        }
        public int Flutterwave_DeleteQueue(int ID)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "DeleteFlutterwaveQueue", ID);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);

        }
        public int Flutterwave_UpdateNotes(string sendref, string recnotes, string personalnotes)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "UpdatePersonalNotes", sendref, recnotes, personalnotes);
            return 1;

        }
        public int Flutterwave_DeleteToken(int Id)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "DeleteFlutterwaveToken", Id);
            return 1;

        }
        public int Flutterwave_UpdateStatusToPaid(string sendref, string RecID, string RecDate, string Notes)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "FlutterwaveUpdateStatusToPaid", sendref, RecID, RecDate, Notes);
            return 1;

        }
        public int Flutterwave_CancellTransaction(string sendref, string RecID, string RecDate, string Notes)
        {
            int EmpAgencyNum = 0;
            int EmpNum = 0;

            string EmpAgencyCode = null;
            bool isAgentCancel = false;
            EmpAgencyNum = 1;
            EmpNum = 282;

            int RefundByAgent = 0;
            bool RefundWithFee = false;
            int IDDocumentation1 = 0;
            int IDDocumentation2 = 0;
            EmpAgencyCode = "Flutterwave";

            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "Flutterwave_CancelTransactionByPartner", sendref, Notes, EmpAgencyNum, EmpNum, EmpAgencyCode, isAgentCancel, RefundByAgent, RefundWithFee, IDDocumentation1, IDDocumentation2);
            return 1;

        }
        public int Flutterwave_UpdatePartnerRefNo(string sendref, string PartnerRefNo)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "FlutterwaveUpdatePartnerRefNo", PartnerRefNo, sendref);
            return 1;

        }
        //public DataSet Get_GlobalPayPendingStatus(string SendRef)
        //{
        //    DataSet dt = new DataSet();
        //    try
        //    {
        //        dt = SqlHelper.ExecuteDataset(sqlconn, "GlobalPay_GetTransactionDetail", SendRef);
        //        return dt;
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return dt;
        //}
        public DataTable GetClientInformation()
        {
            DataSet DS = null;
            DataTable dt = null;
            try
            {
                using (DbStruct Dbstr = new DbStruct())
                {
                    DS = Dbstr.GetAllRecords("Omnex_GetClientInformation");
                    if (DS != null)
                    {
                        dt = DS.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return dt;
        }
        //public DataTable Omnex_GetTransactionDetail(string ID)
        //{
        //    DataSet DS = null;
        //    DataTable dt = null;
        //    try
        //    {
        //        using (DbStruct Dbstr = new DbStruct())
        //        {
        //            DS = Dbstr.GetAllRecords("Omnex_Outbound_GetTransactionDetail");
        //            if (DS != null)
        //            {
        //                dt = DS.Tables[0];
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //    return dt;
        //}
        public void InsertInHistoryNewTrans(int ID, string Message)
        {
            Db.ExecuteNonQuery("CallBackInsertQueueHistory",
                ParamBuilder.Param("@QueueID", ID), 
                ParamBuilder.Param("@Message", Message)
                );
        }
        public DataSet OmnexGetTransactions(string payeref)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "InterfacesGetTransactions", payeref);
            //ds = Db.ExecuteNonQuery("GetPersonalNotes", ParamBuilder.Param("@sendref", sendRef));
            return ds;
        }
        public DataTable LogMobileWalletAPIRequestResponse(int ID, string EndPoint, string Request, string Response)
        {
            //DataSet ds = new DataSet();
            DataSet ds = null;
            DataTable dt = null;
            ds = SqlHelper.ExecuteDataset(sqlconn, "Omnex_AddAPILog", ID, EndPoint, Request, Response);
            if (ds != null)
            {
                dt = ds.Tables[0];                
            }
            return dt;
            //Db.ExecuteNonQuery("Omnex_AddAPILog",
            //    ParamBuilder.Param("@ID", ID),                 
            //    ParamBuilder.Param("@EndPoint", EndPoint),
            //    ParamBuilder.Param("@Request", Request),
            //    ParamBuilder.Param("@Response", Response)
            //    );
        }
        public DataTable GetCancelTransactions()
        {
            DataSet DS = null;
            DataTable dt = null;
            try
            {
                using (DbStruct Dbstr = new DbStruct())
                {
                    DS = Dbstr.GetAllRecords("OmnexInterfacesCancelTransactions");
                    if (DS != null)
                    {
                        dt = DS.Tables[0];
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return dt;
        }
        public int UpdateClientId(int ClientID,string ClientPhoneID,string OmnexBankID, string AcctNum, string BankAccountID)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "Omnex_UpdateClientId", ClientID, ClientPhoneID, OmnexBankID, AcctNum, BankAccountID);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
        }
        public int UpdateMTN(string TransactionID, string MTN)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "Omnex_UpdateMTN", TransactionID, MTN);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
        }
        public void UpdateStatusToPaid(string SendRef, string RecID, string RecDate, string strNotes)
        {
            //SqlHelper.ExecuteNonQuery(sqlconnstr, "UpdateStatusToPaid", SendRef, RecID, RecDate, strNotes); 
            try
            {
                Db.ExecuteNonQuery("Omnex_UpdateStatusToPaid",
                   ParamBuilder.Param("@sendref", SendRef),
                   ParamBuilder.Param("@RecID", RecID),
                   ParamBuilder.Param("@RecDate", RecDate),
                   ParamBuilder.Param("@Notes", strNotes)
                   );

            }
            catch (Exception ex)
            {

            }
           
        }
        public void UpdateStatusToCancel(string SendRef, string strNotes)
        {
            int EmpAgencyNum = 0;
            int EmpNum = 0;

            string EmpAgencyCode = null;
            bool isAgentCancel = false;
            EmpAgencyNum = 1;
            EmpNum = 282;

            int RefundByAgent = 0;
            bool RefundWithFee = false;
            int IDDocumentation1 = 0;
            int IDDocumentation2 = 0;


            //wwc employee'
            EmpAgencyCode = "Omnex";
            //SqlHelper.ExecuteNonQuery(sqlconnstr, "UpdateStatusToPaid", SendRef, RecID, RecDate, strNotes); 
            try
            {
                Db.ExecuteNonQuery("Omnex_rec_CancelTransaction_latest",
                 ParamBuilder.Param("@SendRef", SendRef),
                 ParamBuilder.Param("@Notes", strNotes),
                 ParamBuilder.Param("@EmpAgencyNum", EmpAgencyNum),
                 ParamBuilder.Param("@EmpNum", EmpNum),
                 ParamBuilder.Param("@EmpAgencyCode", EmpAgencyCode),
                 ParamBuilder.Param("@isAgentCancel", isAgentCancel),
                 ParamBuilder.Param("@RefundByAgent", RefundByAgent),
                 ParamBuilder.Param("@RefundWithFee", RefundWithFee),
                 ParamBuilder.Param("@IDDocumentation1", IDDocumentation1),
                 ParamBuilder.Param("@IDDocumentation2", IDDocumentation2)
                 );
            }
            catch (Exception)
            {

            }
            
        }
        public int Omnex_DeleteQueue(int ID)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "OmnexInterfacesDeleteQueue", ID);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            //Db.ExecuteNonQuery("OmnexInterfacesDeleteQueue",
            //    ParamBuilder.Param("@QueueID", ID)
            //    );
        }
        public void OMNEX_PutTransactionOnOpsHold(string ID)
        {
            Db.ExecuteNonQuery("OMNEX_PutTransactionOnOpsHold",
                ParamBuilder.Param("@SendRef", ID)
                );
        }
        public DataSet GetPersonalNotes(string sendRef)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "GetPersonalNotes", sendRef);
            //ds = Db.ExecuteNonQuery("GetPersonalNotes", ParamBuilder.Param("@sendref", sendRef));
            return ds;
        }
        public DataSet GetAllTransactionsForStatus()
        {
            DataSet dt = new DataSet();
            try
            {
                dt = SqlHelper.ExecuteDataset(sqlconn, "FlutterwaveGetStatusTransactions");
                return dt;
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable Omnex_GetSentTransactions()
        {
            DataSet ds = new DataSet();
            DataTable dt = null;
            ds = SqlHelper.ExecuteDataset(sqlconn, "Omnex_GetSentTransactions");
            if (ds != null)
            {
                dt = ds.Tables[0];
            }
            return dt;
        }
        public void UpdatePersonalNotes(string sendRef, string notes, string errorMSG)
        {
            Db.ExecuteNonQuery("UpdatePersonalNotes",
                ParamBuilder.Param("@sendref", sendRef),
                ParamBuilder.Param("@recnotes", notes),
                ParamBuilder.Param("@personalnotes", errorMSG));
        }
        public int Omnex_InsertQueueHistory(int ID, string transactionid, string Message, string Status)
        {
            DataSet ds = new DataSet();
            ds = SqlHelper.ExecuteDataset(sqlconn, "OmnexInterfacesInsertQueueHistory", ID,transactionid, Message, Status);
            return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            //Db.ExecuteNonQuery("OmnexInterfacesInsertQueueHistory",
            //    ParamBuilder.Param("@QueueID", ID),
            //    ParamBuilder.Param("@Message", Message),
            //    ParamBuilder.Param("@StatusNew", Status));
        }
        public void UpdateInQueueNewTrans(int ID, string Message)
        {
            Db.ExecuteNonQuery("CallBackUpdateQueue",
                ParamBuilder.Param("@QueueID", ID),
                ParamBuilder.Param("@Message", Message)
                );
        }
        public void Omnex_UpdateQueue(int QueueID, string Status, string Message)
        {
            Db.ExecuteNonQuery("Omnex_UpdateQueue",
                ParamBuilder.Param("@QueueID", QueueID),
                ParamBuilder.Param("@Status", Status),
                ParamBuilder.Param("@Message", Message)
                );
        }
        public void DeleteInQueueNewTrans(int ID)
        {
            Db.ExecuteNonQuery("CallBackDeleteQueue",
                ParamBuilder.Param("@QueueID", ID)
                );
        }
    }
}
