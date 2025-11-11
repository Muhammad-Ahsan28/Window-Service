using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RefitokFlutterwave_BLL.DAO
{
    public class NotificationOrderStatus
    {

        public string NotId { get; set; }
        public string RequestId { get; set; }
        public string LastOrderStatus { get; set; }
        public string CurrentOrderStatus { get; set; }
        public string StatusDateTime { get; set; }
    }
}
