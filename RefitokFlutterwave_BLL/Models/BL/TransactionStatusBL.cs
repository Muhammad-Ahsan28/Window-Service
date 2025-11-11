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
using System.Text;
using System.Web;

namespace RefitokFlutterwave_BLL.Models.BL
{
    public class TransactionStatusBL
    {
        DbObject _DbObject;
        public TransactionStatusBL()
        {
            _DbObject = new DbObject();
        }
        public TransactionStatusQueryRequestModel TransactionStatusQueryRequest(DataRow dr)
        {
            TransactionStatusQueryRequestModel model = new TransactionStatusQueryRequestModel();

            model.action = "TS";
            model.id = dr["Id"].ToString();
            model.terminalId = Helper.TerminalId;
            model.terminalCard = dr["terminalCard"].ToString();
            model.direction = dr["direction"].ToString();

            TSQTransaction TSQT = new TSQTransaction();
            TSQT.pin = Helper.EncryptedPIN;
            TSQT.reference = dr["Reference"].ToString();
            TSQT.bankCode = dr["bankCode"].ToString();
            TSQT.senderName = dr["senderName"].ToString();
            TSQT.destinationCountry = dr["destinationCountry"].ToString();
            model.transaction = TSQT;

            return model;
        }
    }
}