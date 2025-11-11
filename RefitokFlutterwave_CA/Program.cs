using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefitokFlutterwave_CA
{
    class Program
    {
        static void Main(string[] args)
        {
            RefitokFlutterwave_BLL.FlutterwaveMain obj = new RefitokFlutterwave_BLL.FlutterwaveMain();
            obj.UseConsole = true;
            obj.OnStart();
            Console.ReadLine();

            obj.OnStop();
        }
    }
}
