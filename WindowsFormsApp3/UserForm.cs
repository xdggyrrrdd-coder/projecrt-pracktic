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

namespace WindowsFormsApp3
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(textBoxUseName.Text) ||
                string.IsNullOrWhiteSpace(comboBoxGrade.Text) ||
                string.IsNullOrWhiteSpace(comboBoxCategory.Text) ||
                string.IsNullOrWhiteSpace(textBoxReview.Text))
            {
                MessageBox.Show("Впишите данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Динамически определяем полный путь к файлу БД
            string dbFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DatabaseShop.mdf");

            // Формируем строку подключения
            string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={dbFullPath};Integrated Security=True;Connect Timeout=30";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand command = new SqlCommand("INSERT INTO Reviews (Buyer,Category,Grade,Review) values (@Buyer,@Category,@Grade,@Review)");
                command.Connection = conn;
                command.Parameters.AddWithValue("Buyer", textBoxUseName.Text);
                command.Parameters.AddWithValue("Grade", comboBoxGrade.Text);
                command.Parameters.AddWithValue("Category", comboBoxCategory.Text);
                command.Parameters.AddWithValue("Review", textBoxReview.Text);
                command.ExecuteNonQuery();
            }


            MessageBox.Show("Отзыв Сохранён");

            Application.OpenForms["Form3"].Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form33 form = new Form33();
            form.Show();
        }
    }
}
