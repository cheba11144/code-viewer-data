using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kr1.MyClass
{
    internal class Klient
    {
        static public void GetKlientList()
        {
            try
            {
                MyClass.MyConnection.MyCommand.CommandText = @"SELECT * FROM klient_chebikin where Role != 'Менеджер' order by FIO_klient ASC";
                MyClass.MyConnection.dtKlient.Clear();
                MyClass.MyConnection.dataAdapter.Fill(MyConnection.dtKlient);
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("Ошибка при выводе данных!", "Ошибка");
            }
        }

        static public bool AddKlient(string fio, string phone, string password, string Login)
        {
            try
            {
                MyConnection.MyCommand.CommandText = $"select count(*) from klient_chebikin where Login = '{Login}'";
                int count = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());
                if (count > 0)
                {
                    MessageBox.Show("Ошибка клиент уже есть!");
                    return false;
                }

                MyConnection.MyCommand.CommandText = $"insert into klient_chebikin(FIO_klient, Phone_Klient, Role, password, Login) values('{fio}', '{phone}', 'Клиент', '{password}', '{Login}')";
                if(MyConnection.MyCommand.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении записи!", "Ошибка");
                return false;
            }
        }

        static public bool EditKlient(string id_user, string FIO_klient, string Login, string telephone, string password)
        {
            try
            {
                MyConnection.MyCommand.CommandText = $"select count(*) from klient_chebikin where Login = '{Login}' and id_user != '{id_user}'";
                int count = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());
                if (count > 0)
                {
                    MessageBox.Show("Логин уже занят!");
                    return false;
                }

                MyConnection.MyCommand.CommandText = $"update klient_chebikin set FIO_klient = '{FIO_klient}', Login = '{Login}', Phone_Klient = '{telephone}', password = '{password}' WHERE id_user = '{id_user}'";
                if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        static public bool DeleteKlient(string id_user)
        {
            MyConnection.MyCommand.CommandText = $"select count(*) from avto_chebikin where id_user = '{id_user}'";
            int count = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());
            if (count > 0)
            {
                MessageBox.Show("Уже используется нельзя!");
                return false;
            }

            MyConnection.MyCommand.CommandText = $"delete from klient_chebikin where id_user = '{id_user}'";
            if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Ошибка удаления!", "Ошибка");
                return false;
            }
        }
    }
}
