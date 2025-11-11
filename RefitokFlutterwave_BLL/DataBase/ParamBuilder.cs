using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace RefitokFlutterwave_BLL.DataBase
{
   public class ParamBuilder
    {
        public static SqlParameter Param(string pname, object pval)
        {
            return new SqlParameter(pname, pval);
        }

        public static SqlParameter ParamTinyInt(string pname, string pval)
        {
            SqlParameter p = new SqlParameter(pname, SqlDbType.TinyInt);
            p.Value = pval;
            return p;
        }

        public static SqlParameter ParamInt(string pname, string pval)
        {
            SqlParameter p = new SqlParameter(pname, SqlDbType.Int);
            p.Value = pval;
            return p;
        }

        public static SqlParameter ParamBigInt(string pname, string pval)
        {
            SqlParameter p = new SqlParameter(pname, SqlDbType.BigInt);
            p.Value = pval;
            return p;
        }

        public static SqlParameter ParamVarChar(string pname, string pval, int size)
        {
            SqlParameter p = new SqlParameter(pname, SqlDbType.VarChar, size);
            p.Value = pval;
            return p;
        }

        public static SqlParameter Param(string pname, object pval, ParameterDirection direction, SqlDbType dbType)
        {
            return new SqlParameter(pname, pval) { Direction = direction, SqlDbType = dbType };
        }

        public static SqlParameter Param(string pname, object pval, ParameterDirection direction, SqlDbType dbType,int size)
        {
            return new SqlParameter(pname, pval) { Direction = direction, SqlDbType = dbType, Size=size };
        }
    }
}
