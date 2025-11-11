using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace RefitokFlutterwave_Service
{
    public partial class Flutterwave_Service : ServiceBase
    {        
        private RefitokFlutterwave_BLL.FlutterwaveMain Service1 { get; set; }
        public Flutterwave_Service()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            Service1 = new RefitokFlutterwave_BLL.FlutterwaveMain();
            Service1.UseConsole = false;
            Service1.OnStart();
        }

        protected override void OnStop()
        {
            Service1.OnStop();
        }
    }
}
