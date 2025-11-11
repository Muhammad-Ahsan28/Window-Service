using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RefitokFlutterwave_BLL.DAO
{
    public interface INotificationReqestOrderStatusDAO
    {
        IList<NotificationOrderStatus> GetNotificationOrderStatuses();
        void UpdateSuccessNotification(string NotId, int resultCode, string resultDesc);
    }
}
