using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Alfari = textBox1.Text;
            string Imperium = "Малкодор";

            
            if (Alfari == Imperium)
            {
                string Malkodor = textBox2.Text;
                string Kustodes = "admin"; 

                if (Malkodor == Kustodes)
                {
                    MessageBox.Show("Доступ разрешён!");
                    Form2 form = new Form2();
                    form.Show();
                    this.Hide();
                }
                if (Malkodor != Kustodes)
                {
                    MessageBox.Show("Неверный пароль");
                }
            }
            if ( Alfari != Imperium)
            {
                MessageBox.Show("Неверный пароль или логин");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Form3"].Show();
            this.Close();
        }
    }
}
