using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace RefitokFlutterwave_BLL.DataBase
{
    public class Db
    {
        private static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["connectionstringname"].ConnectionString.ToString();
            }
        }

        internal static List<T> ExecuteList<T>(string SpName, Func<SqlDataReader, T> mapper) where T : class , new()
        {
            return ExecuteList<T>(SpName, mapper, null);
        }

        internal static List<T> ExecuteList<T>(string SpName, Func<SqlDataReader, T> mapper, params SqlParameter[] prms) where T : class , new()
        {
            List<T> objList = new List<T>();

            try
            {

                using (SqlConnection connection = new SqlConnection())
                {
                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();


                        using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            if (reader.HasRows)
                            {

                                while (reader.Read())
                                {
                                    objList.Add(mapper(reader));
                                }
                            }

                            reader.Close();

                        }
                    }
                }
            }

            finally
            {
                
            }

            return objList;
        }

        internal static List<T> ExecuteList<T>(string SpName, Func<SqlDataReader, T> mapper, Func<SqlParameter[], T> OutPrmsMapper, bool OutPutParam = true, params SqlParameter[] prms) where T : class , new()
        {
            List<T> objList = new List<T>();

            try
            {

                using (SqlConnection connection = new SqlConnection())
                {
                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();


                        using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    objList.Add(mapper(reader));
                                }
                            }
                            else
                            {
                                connection.Close();

                                if (bool.Parse(prms.Where(pname => pname.ParameterName == "@ErrorCode").Select(pval => pval.Value).FirstOrDefault().ToString()))
                                {
                                    objList.Add(OutPrmsMapper(prms));
                                }
                            }

                            reader.Close();

                        }
                    }
                }
            }

            finally
            {

            }

            return objList;
        }

        internal static T ExecuteObject<T>(string SpName, Func<SqlDataReader, T> mapper, params SqlParameter[] prms) where T : class , new()
        {
            T obj=new T();

            try
            {

                using (SqlConnection connection = new SqlConnection())
                {
                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();


                        using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                   obj=  mapper(reader);
                                }
                            }

                            reader.Close();

                        }
                    }
                }
            }

            finally
            {
               
            }

            return obj;
        }

        internal static T ExecuteObject<T>(string SpName, Func<SqlDataReader, T> mapper,Func<SqlParameter[], T> OutPrmsMapper, bool OutPutParam=true, params SqlParameter[] prms) where T : class , new()
        {
            T obj = new T();

            try
            {

                using (SqlConnection connection = new SqlConnection())
                {
                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();


                        using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection))
                        {

                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    obj = mapper(reader);
                                }
                            }
                            else
                            {
                                connection.Close();

                                if (bool.Parse(prms.Where(pname => pname.ParameterName == "@ErrorCode").Select(pval => pval.Value).FirstOrDefault().ToString()))
                                {
                                    obj = OutPrmsMapper(prms);
                                }
                            }

                            reader.Close();

                        }
                    }
                }
            }

            finally
            {

            }

            return obj;
        }

        internal static int ExecuteNonQuery(string SpName, params SqlParameter[] prms)
        {
            int effRows = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection())
                {

                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();

                        effRows = command.ExecuteNonQuery();

                        connection.Close();
                    }
                }
            }

            finally
            {

            }

            return effRows;
        }

        internal static SqlParameter[] ExecuteNonQuery(string SpName, bool OutPutParam=true, params SqlParameter[] prms)
        {
            int effRows = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection())
                {

                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();

                        effRows = command.ExecuteNonQuery();

                        connection.Close();
                    }
                }
            }

            finally
            {

            }

            return prms;
        }

        internal static object ExecuteScalar(string SpName, params SqlParameter[] prms)
        {
            object obj = new object();

            try
            {

                using (SqlConnection connection = new SqlConnection())
                {

                    connection.ConnectionString = ConnectionString;

                    using (SqlCommand command = new SqlCommand())
                    {

                        command.Connection = connection;

                        command.CommandType = CommandType.StoredProcedure;

                        command.CommandText = SpName;

                        if (prms != null)
                        {
                            command.Parameters.AddRange(prms);
                        }

                        connection.Open();

                        obj = command.ExecuteScalar();

                        connection.Close();

                    }
                }
            }
            finally
            {

            }

            return obj;
        }

    }
}
