using kr1.MyForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kr1
{
    public partial class Authorization : Form
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonVhod_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            string role = MyClass.MyConnection.Autorization(login, password);
            if (role == null)
            {
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }
            if(role == "Менеджер")
            {
                MenedjerMenu menedjerMenu = new MenedjerMenu();
                menedjerMenu.Show();
                this.Hide();
            }
            else
            {
                KlientMenu klientMenu = new KlientMenu(login);
                klientMenu.Show();
                this.Hide();
            }
        }

        private void Authorization_Load(object sender, EventArgs e)
        {
            if(MyClass.MyConnection.ConnectBD() == false)
            {
                MessageBox.Show("Ошибка подключения к БД");
                return;
            }
        }

        private void Authorization_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MyClass.MyConnection.CloseBD() == false)
            {
                MessageBox.Show("Ошибка отключения от БД");
                return;
            }
        }
    }
}
