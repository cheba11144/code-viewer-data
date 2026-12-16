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
    public partial class AddKlienta : Form
    {
        public AddKlienta()
        {
            InitializeComponent();
        }

        private void AddKlienta_Load(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxFIO_klient.Text == "" || textBoxLogin.Text == "" || textBoxPassword.Text == "" || textBoxPhone_Klient.Text == "")
            {
                MessageBox.Show("Заполните поля!", "Ошибка добаления");
                return;
            }

            bool Add = MyClass.Klient.AddKlient(textBoxFIO_klient.Text, textBoxPhone_Klient.Text, textBoxPassword.Text, textBoxLogin.Text);

            if (Add)
            {
                MessageBox.Show("Успешно добавлен", "Успешно");
                this.Close();
                MyClass.Klient.GetKlientList();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
