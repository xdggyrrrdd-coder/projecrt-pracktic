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
using System.IO;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Динамически определяем полный путь к файлу БД
            string dbFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database1.mdf");

            // Формируем строку подключения
            string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={dbFullPath};Integrated Security=True;Connect Timeout=30";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
               
                conn.Open();
                SqlCommand command = new SqlCommand("INSERT INTO Reviews (ID,Category,Grade,Review) values (@ID,@Category,@Grade,@Review)");
                command.Connection = conn;
                command.Parameters.AddWithValue("ID", textBoxUseName.Text);
                command.Parameters.AddWithValue("Grade", comboBoxGrade.Text);
                command.Parameters.AddWithValue("Category", comboBoxCategory.Text);
                command.Parameters.AddWithValue("Review", textBoxReview.Text);
                command.ExecuteNonQuery();
            }


            MessageBox.Show("Отзыв Сохранён");

            Application.OpenForms["Form1"].Show();
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxUseName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
