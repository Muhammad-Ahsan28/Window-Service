using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TerraPayBridgeAPI.Models
{    
    public class CreateTransactionResponseModel
    {
        public string status { get; set; }
        public string Desc { get; set; }
        public bool Error { get; set; }
        public string Reference { get; set; }
        public dynamic Response { get; set; }
    }
}