using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace RefitokFlutterwave_BLL.DAO
{
    public static class Helper
    {
        public static string DecodeStringFromBase64(string stringToDecode)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(stringToDecode));
        }
        public static string EncodeStringToBase64(string stringToEncode)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(stringToEncode));
        }

        public static string SqlConnStr
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["connectionstringname"].ConnectionString.ToString();
            }
        }
        // config variables
     
        public static string WsURL
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("OmnexAPI");
            }
        }
        public static string WsURLAgents
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("WsURLAgents");
            }
        }
        public static string EventLogName
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("FlutterwaveEventLogName");
            }
        }
        public static int SleepTime
        {
            get
            {
                return Convert.ToInt32(ConfigurationManager.AppSettings.Get("FlutterwaveSleepTime"));
            }
        }
        public static string TerminalId
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("TerminalId");

            }
        }
        public static string EncryptedPIN
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("EncryptedPIN");

            }
        }
        public static string FlutterwaveBaseUrl
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("FlutterwaveBaseUrl");

            }
        }
        public static string FlutterwaveDescription
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("FlutterwaveDescription");

            }
        }
        public static string BankDeposit
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("BankDeposit");

            }
        }
        public static string CashPickup
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("CashPickup");

            }
        }
        public static string MobileWallet
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("MobileWallet");

            }
        }
        public static bool UseConsole { get { return ConfigurationManager.AppSettings.Get("UseConsole") == "true" ? true : false; } }
        public static int isLogReqRespone
        {
            get
            {
                return int.Parse(ConfigurationManager.AppSettings.Get("isLogReqRespone"));
            }
        }
       
    }
}
