using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kr1.MyClass
{
    internal class Avto
    {
        static public void GetAvtoAll()
        {
            try
            {
                MyConnection.MyCommand.CommandText = @"select id_avto, gos_nom, s_marka.Marka_avto, price_km from s_marka, avto_chebikin
                                                       where s_marka.Kod_marka = avto_chebikin.Kod_marka order by Marka_avto ASC;";
                MyConnection.dtAvtoAll.Clear();
                MyConnection.dataAdapter.Fill(MyConnection.dtAvtoAll);
            }
            catch
            {
                MessageBox.Show("Ошибка вывода информации!");
            }
        }

        static public void GetAvtoKlienta(string login)
        {
            try
            {
                MyConnection.MyCommand.CommandText = $@"select id_avto, gos_nom, s_marka.Marka_avto, price_km from s_marka, avto_chebikin, klient_chebikin
                                                        where 
                                                        klient_chebikin.login = '{login}'
                                                        and avto_chebikin.id_user = klient_chebikin.id_user
                                                        and s_marka.Kod_marka = avto_chebikin.Kod_marka
                                                        order by Marka_avto ASC;";
                MyConnection.dtAvtoKlient.Clear();
                MyConnection.dataAdapter.Fill(MyConnection.dtAvtoKlient);
            }
            catch
            {
                MessageBox.Show("Ошибка вывода информации!");
            }
        }

        static public void GetMarkaFilter(string Marka, string login)
        {
            try
            {
                MyConnection.MyCommand.CommandText = $@"select id_avto, gos_nom, s_marka.Marka_avto, price_km from s_marka, avto_chebikin, klient_chebikin
                                                        where 
                                                        klient_chebikin.login = '{login}'
                                                        and avto_chebikin.id_user = klient_chebikin.id_user
                                                        and s_marka.Kod_marka = avto_chebikin.Kod_marka
                                                        and s_marka.Marka_avto = '{Marka}'
                                                        order by Marka_avto ASC;";
                MyClass.MyConnection.dtAvtoFilter.Clear();
                MyClass.MyConnection.dataAdapter.Fill(MyConnection.dtAvtoFilter);
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("Ошибка фильтра!");
            }
        }
    }
}
