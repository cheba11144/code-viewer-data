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
    public partial class UpdateKlienta : Form
    {
        public string id_user;
        public string FIO_klient;
        public string Phone_Klient;
        public string password;
        public string Login;
        public UpdateKlienta()
        {
            InitializeComponent();
        }

        private void UpdateKlienta_Load(object sender, EventArgs e)
        {
            textBoxFIO_klient.Text = FIO_klient;
            textBoxLogin.Text = Login;
            textBoxPhone_Klient.Text = Phone_Klient;
            textBoxPassword.Text = password;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if(textBoxFIO_klient.Text == "" || textBoxLogin.Text == "" || textBoxPassword.Text == "" || textBoxPhone_Klient.Text == "" || textBoxPassword.Text == "")
            {
                MessageBox.Show("Ошибка заполните все поля!");
                return;
            }

            bool result = MyClass.Klient.EditKlient(id_user, textBoxFIO_klient.Text, textBoxLogin.Text, textBoxPhone_Klient.Text, textBoxPassword.Text);
            if (result)
            {
                MessageBox.Show("Данные обновлены", "Успешно");
                this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
