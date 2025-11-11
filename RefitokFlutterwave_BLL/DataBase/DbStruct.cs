using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using RefitokFlutterwave_BLL.DAO;
namespace RefitokFlutterwave_BLL.DataBase
{
   
        public class DbStruct : IDisposable
        {

            private SqlConnection _connection;
            public DbStruct()
            {
                this._connection = new SqlConnection(Helper.SqlConnStr);
            }
            public DataSet GetAllRecords(string Sp_Name)
            {
                return SqlHelper.ExecuteDataset(this._connection, Sp_Name);
            }
            
            public int AddUpdateDeleteRecord(string Sp_Name, object[] param)
            {
                return SqlHelper.ExecuteNonQuery(this._connection, Sp_Name, param);
            }

            public void Dispose() { }

        }
    }

