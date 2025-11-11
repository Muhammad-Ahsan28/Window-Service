using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using RefitokFlutterwave_BLL.DataBase;
using RefitokFlutterwave_BLL.ReaderExtention;

namespace RefitokFlutterwave_BLL.DAO
{
    public class NotificationReqestOrderStatusDAO : INotificationReqestOrderStatusDAO
    {
        public IList<NotificationOrderStatus> GetNotificationOrderStatuses()
        {
            return Db.ExecuteList<NotificationOrderStatus>("DTC_GetNewTransCallBackNotification", NotificationMapper);
        }

        public void UpdateSuccessNotification(string NotId, int resultCode, string resultDesc)
        {
            Db.ExecuteNonQuery("DTC_UpdateSuccessNotification",
                ParamBuilder.Param("@NotId", NotId), ParamBuilder.Param("@resultCode", resultCode), ParamBuilder.Param("@resultDesc", resultDesc)
                );
        }


        private Func<SqlDataReader, NotificationOrderStatus> NotificationMapper = dr =>
            new NotificationOrderStatus
            {
                NotId = dr.GetString("NotId"),
                RequestId = dr.GetString("RequestId"),
                CurrentOrderStatus = dr.GetString("CurrentOrderStatus"),
                LastOrderStatus = dr.GetString("LastOrderStatus"),
                StatusDateTime = dr.GetString("StatusDateTime")
            };  
    }
}
