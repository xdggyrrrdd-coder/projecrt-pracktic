using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Alfari = textBox1.Text;
            string Chaos = "Альфарий";
            string Imperium = "Малкодор";
            
            if (Alfari == Chaos)
            {
                string Horus = textBox2.Text;
                string Magnus = "гость"; // можно будет запрос к базе

                if (Horus == Magnus)
                {
                    MessageBox.Show("Доступ разрешён!");
                    Form2 form = new Form2();
                    form.Show();
                    this.Hide();
                }
                if(Horus != Magnus)
                {
                    MessageBox.Show("Неверный пароль или логин");
                }
            }
            if (Alfari == Imperium)
            {
                string Malkodor = textBox2.Text;
                string Kustodes = "admin"; // можно будет запрос к базе

                if (Malkodor == Kustodes)
                {
                    MessageBox.Show("Доступ разрешён!");
                    Form3 form = new Form3();
                    form.Show();
                    this.Hide();
                }
                if (Malkodor != Kustodes)
                {
                    MessageBox.Show("Неверный пароль или логин");
                }
            }
            if (Alfari != Chaos && Alfari != Imperium)
            {
                MessageBox.Show("Неверный пароль или логин");
            }
            
        }
    }
}
