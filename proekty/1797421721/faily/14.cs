using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace kr1.MyClass
{
    internal class Marka
    {
        static public void GetAllMarka()
        {
            try
            {
                MyConnection.MyCommand.CommandText = @"select * from s_marka order by Marka_avto ASC;";
                MyConnection.dtMarka.Clear();
                MyConnection.dataAdapter.Fill(MyConnection.dtMarka);
            }
            catch
            {
                MessageBox.Show("Ошибка вывода информации!");
            }
        }
    }
}
