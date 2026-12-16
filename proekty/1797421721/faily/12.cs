using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kr1.MyForms
{
    public partial class MenedjerMenu : Form
    {
        public MenedjerMenu()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddKlienta addKlienta = new AddKlienta();
            addKlienta.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите менеджера!", "Ошибка");
                return;
            }

            UpdateKlienta updateKlienta = new UpdateKlienta();
            updateKlienta.id_user = dataGridView1.CurrentRow.Cells["id_user"].Value.ToString();
            updateKlienta.FIO_klient = dataGridView1.CurrentRow.Cells["FIO_klient"].Value.ToString();
            updateKlienta.Login = dataGridView1.CurrentRow.Cells["Login"].Value.ToString();
            updateKlienta.password = dataGridView1.CurrentRow.Cells["password"].Value.ToString();
            updateKlienta.Phone_Klient = dataGridView1.CurrentRow.Cells["Phone_Klient"].Value.ToString();

            updateKlienta.ShowDialog();
            MyClass.Klient.GetKlientList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите!", "Ошибка");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Удалить данную запись!","Удаление",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                string id_user = dataGridView1.CurrentRow.Cells["id_user"].Value.ToString();
                if(MyClass.Klient.DeleteKlient(id_user))
                {
                    MessageBox.Show("Запись удалена", "Успешно");
                    MyClass.Klient.GetKlientList();
                }
            }
        }

        private void MenedjerMenu_Load(object sender, EventArgs e)
        {
            MyClass.Klient.GetKlientList();
            dataGridView1.DataSource = MyClass.MyConnection.dtKlient;
        }
    }
}
