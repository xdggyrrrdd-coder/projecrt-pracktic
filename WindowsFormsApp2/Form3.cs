using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
       

        private void Form3_Load_1(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "database1DataSet1.Reviews". При необходимости она может быть перемещена или удалена.
            this.reviewsTableAdapter1.Fill(this.database1DataSet1.Reviews);

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Application.OpenForms["Form1"].Show();
            this.Close();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form main = new Form3();
            main.Show();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Form4 form = new Form4();
            form.Show();
        }
    }
}
