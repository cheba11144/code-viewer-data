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
    public partial class KlientMenu : Form
    {
        string login2;
        public KlientMenu(string login)
        {
            InitializeComponent();
            login2 = login;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSbros_Click(object sender, EventArgs e)
        {
            MyClass.Avto.GetAvtoKlienta(login2);
            dataGridView1.DataSource = MyClass.MyConnection.dtAvtoKlient;

        }

        private void KlientMenu_Load(object sender, EventArgs e)
        {
            MyClass.Avto.GetAvtoKlienta(login2);
            dataGridView1.DataSource = MyClass.MyConnection.dtAvtoKlient;

            MyClass.Marka.GetAllMarka();
            comboBoxFilter.DataSource = MyClass.MyConnection.dtMarka;
            comboBoxFilter.DisplayMember = "Marka_avto";
            comboBoxFilter.ValueMember = "Kod_marka";
        }

        private void comboBoxFilter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            MyClass.Avto.GetMarkaFilter(comboBoxFilter.Text, login2);
            dataGridView1.DataSource = MyClass.MyConnection.dtAvtoFilter;
        }
    }
}
