using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace RefitokFlutterwave_BLL.ReaderExtention
{
    public static class SqlReaderExt
    {
        public static string GetString(this SqlDataReader dataReader, string columnName)
        {
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return null;

            return dataReader.GetString(index);
        }

        public static short GetInt16(this SqlDataReader dataReader, string columnName)
        {           
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return short.MinValue;

            return dataReader.GetInt16(index);
        }

        public static int GetInt32(this SqlDataReader dataReader, string columnName)
        {
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return int.MinValue;
           
            return dataReader.GetInt32(index);
        }

        public static long GetInt64(this SqlDataReader dataReader, string columnName)
        {
          
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return int.MinValue;

            return dataReader.GetInt64(index);
        }

        public static bool GetBoolean(this SqlDataReader dataReader, string columnName)
        {
           
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return false;

            return dataReader.GetBoolean(index);
        }

        public static DateTime GetDateTime(this SqlDataReader dataReader, string columnName)
        {
           
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return DateTime.MinValue;

            return dataReader.GetDateTime(index);
        }

        public static decimal GetDecimal(this SqlDataReader dataReader, string columnName)
        {
          
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return decimal.MinValue;

            return dataReader.GetDecimal(index);
        }

        public static double GetDouble(this SqlDataReader dataReader, string columnName)
        {
           
            int index = dataReader.GetOrdinal(columnName);

            if (dataReader.IsDBNull(index))
                return double.MinValue;

            return dataReader.GetDouble(index);
        }
    }
}
