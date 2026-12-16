using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace kr1.MyClass
{
    internal class MyConnection
    {
        static string connectionString = @"Database = avia;
                                           DataSource = localhost;
                                           user = root;
                                           charset = utf8mb4;
                                           password = qwerty;";

        static MySqlConnection myConnect;
        static public MySqlCommand MyCommand;
        static public MySqlDataAdapter dataAdapter;

        static public DataTable dtMarka = new DataTable();
        static public DataTable dtAvtoAll = new DataTable();
        static public DataTable dtAvtoFilter = new DataTable();
        static public DataTable dtAvtoKlient = new DataTable();
        static public DataTable dtKlient = new DataTable();

        

        static public bool ConnectBD()
        {
            try
            {
                myConnect = new MySqlConnection(connectionString);
                myConnect.Open();
                MyCommand = new MySqlCommand();
                MyCommand.Connection = myConnect;
                dataAdapter = new MySqlDataAdapter(MyCommand);
                return true;
            }
            catch
            {
                return false;
            }
        }

        static public bool CloseBD()
        {
            try
            {
                myConnect.Close();
                return true;
            }
            catch
            { 
                return false;
            }
        }

        public static string Autorization(string Login, string password)
        {
            try
            {
                MyConnection.MyCommand.CommandText = $"select role from klient_chebikin where login = '{Login}' and password = '{password}'";
                var result = MyConnection.MyCommand.ExecuteScalar();
                if (result != null)
                {
                    return result.ToString();
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

    }
}
