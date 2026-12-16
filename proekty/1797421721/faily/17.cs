using System;
using System.Windows.Forms;

namespace Zayavki.MyClass
{
    internal class Zayavka
    {
        // Получение списка заявок
        static public void PoluchitSpisokZayavok()
        {
            try
            {
                MyConnection.MyCommand.CommandText = @"SELECT zayavka.id_zayavka, klient.FIO_klient,
                                                        klient.phone_klient, status.nazvanie_statusa, status.id_status,
                                                        zayavka.data_start, rabota_zayavki.opisanie,
                                                        sotrudnik.FIO_sotrudnik, sotrudnik.id_sotrudnik, rabota_zayavki.id_rabota
                                                        FROM zayavka, klient, status, rabota_zayavki, sotrudnik
                                                        WHERE zayavka.id_klient = klient.id_klient
                                                        AND zayavka.id_status = status.id_status
                                                        AND rabota_zayavki.id_zayavka = zayavka.id_zayavka
                                                        AND rabota_zayavki.id_sotrudnik = sotrudnik.id_sotrudnik
                                                        ORDER BY zayavka.id_zayavka ASC";

                MyConnection.dtZayavka.Clear();
                MyConnection.dataAdapter.Fill(MyConnection.dtZayavka);
            }
            catch
            {
                MessageBox.Show("Ошибка при выводе данных!", "Ошибка");
            }
        }

        // Добавление заявки
        static public bool DobavitZayavku(string fio, string telefon, string data, string opisanie, string fioSotrudnika)
        {
            try
            {
                // Проверяем дубликат заявки
                MyConnection.MyCommand.CommandText = $@"SELECT COUNT(*) FROM zayavka, klient, rabota_zayavki
                                                        WHERE zayavka.id_klient = klient.id_klient
                                                        AND rabota_zayavki.id_zayavka = zayavka.id_zayavka
                                                        AND klient.phone_klient = '{telefon}'
                                                        AND zayavka.data_start = '{data}'
                                                        AND rabota_zayavki.opisanie = '{opisanie}'";

                int count = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());
                if (count > 0)
                {
                    MessageBox.Show("У этого клиента уже есть заявка с такой датой и описанием!", "Ошибка");
                    return false;
                }

                // Получаем ID клиента
                int idKlient = Klient.PoluchitIdKlienta(fio, telefon);
                if (idKlient == 0)
                {
                    return false;
                }

                // Получаем ID сотрудника
                MyConnection.MyCommand.CommandText = $@"SELECT id_sotrudnik FROM sotrudnik WHERE FIO_sotrudnik = '{fioSotrudnika}'";
                int idSotrudnik = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());

                if (idSotrudnik == 0)
                {
                    MessageBox.Show("Такого сотрудника нет в справочнике!", "Ошибка");
                    return false;
                }

                // Получаем ID статуса
                MyConnection.MyCommand.CommandText = @"SELECT id_status FROM status WHERE nazvanie_statusa = 'Новая'";
                int idStatus = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());

                if (idStatus == 0)
                {
                    MessageBox.Show("Статус не найден!", "Ошибка");
                    return false;
                }

                // Добавляем заявку
                MyConnection.MyCommand.CommandText = $@"INSERT INTO zayavka(id_klient, id_status, data_start) VALUES({idKlient}, {idStatus}, '{data}')";

                if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
                {
                    long idZayavki = MyConnection.MyCommand.LastInsertedId;

                    // Добавляем работу по заявке
                    MyConnection.MyCommand.CommandText = $@"INSERT INTO rabota_zayavki(id_zayavka, id_sotrudnik, data_start_raboty, opisanie) VALUES({idZayavki}, {idSotrudnik}, '{data}', '{opisanie}');";

                    if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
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

        // Редактирование заявки
        static public bool IzmenitZayavku(string idZayavki, string idRaboty, string fio, string telefon, string data, string nazvanieStatusa, string opisanie, string fioSotrudnika)
        {
            try
            {
                // Проверяем дубликат заявки, исключая текущую
                MyConnection.MyCommand.CommandText = $@"SELECT COUNT(*) FROM zayavka, klient, rabota_zayavki
                                                        WHERE zayavka.id_klient = klient.id_klient
                                                        AND rabota_zayavki.id_zayavka = zayavka.id_zayavka
                                                        AND klient.phone_klient = '{telefon}'
                                                        AND zayavka.data_start = '{data}'
                                                        AND rabota_zayavki.opisanie = '{opisanie}'
                                                        AND zayavka.id_zayavka != {idZayavki}";

                int count = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("У этого клиента уже есть заявка с такой датой и описанием!", "Ошибка");
                    return false;
                }

                // Получаем ID клиента
                int idKlient = Klient.PoluchitIdKlienta(fio, telefon);

                if (idKlient == 0)
                {
                    return false;
                }

                // Изменяем ФИО клиента
                MyConnection.MyCommand.CommandText = $@"UPDATE klient SET FIO_klient = '{fio}' WHERE id_klient = {idKlient}";
                MyConnection.MyCommand.ExecuteNonQuery();

                // Получаем ID сотрудника
                MyConnection.MyCommand.CommandText = $@"SELECT id_sotrudnik FROM sotrudnik WHERE FIO_sotrudnik = '{fioSotrudnika}'";
                int idSotrudnik = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());

                if (idSotrudnik == 0)
                {
                    MessageBox.Show("Такого сотрудника нет в справочнике!", "Ошибка");
                    return false;
                }

                // Получаем ID статуса
                MyConnection.MyCommand.CommandText = $@"SELECT id_status FROM status WHERE nazvanie_statusa = '{nazvanieStatusa}'";
                int idStatus = Convert.ToInt32(MyConnection.MyCommand.ExecuteScalar());

                if (idStatus == 0)
                {
                    MessageBox.Show("Статус не найден!", "Ошибка");
                    return false;
                }

                // Изменяем заявку
                MyConnection.MyCommand.CommandText = $@"UPDATE zayavka SET id_klient = {idKlient}, id_status = {idStatus}, data_start = '{data}' WHERE id_zayavka = {idZayavki}";

                if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
                {
                    // Изменяем работу по заявке
                    MyConnection.MyCommand.CommandText = $@"UPDATE rabota_zayavki SET opisanie = '{opisanie}', id_sotrudnik = {idSotrudnik}, data_start_raboty = '{data}' WHERE id_rabota = {idRaboty}";

                    if (MyConnection.MyCommand.ExecuteNonQuery() > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при изменении информации!", "Ошибка");
                return false;
            }
        }
    }
}