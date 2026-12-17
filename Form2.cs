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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string text = textBox2.Text
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            reviewsBindingSource.Filter = string.IsNullOrEmpty(text)
                ? string.Empty
                : "[Buyer] LIKE '%" + text + "%'";
        }


        private void button5_Click_1(object sender, EventArgs e)
        {
            button5.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                // ЗАМЕНИТЬ: reviewsTableAdapter — на имя ВАШЕГО адаптера
                // (то, что стоит перед .Fill в Form1_Load)
                this.reviewsTableAdapter.Fill(this.databaseShopDataSet.Reviews);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить данные:\n" + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button5.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Application.OpenForms["Form1"].Show();
            this.Close();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Form33 form = new Form33();
            form.Show();
        }

        private void comboBoxGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxGrade.SelectedIndex)
            {
                case 1:
                    reviewsBindingSource.Sort = "Grade ASC";
                    break;
                case 2:
                    reviewsBindingSource.Sort = "Grade DESC";
                    break;
                default:
                    reviewsBindingSource.RemoveSort();
                    break;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // ДОБАВЛЕНО: гарантируем, что обработчик TextChanged привязан к textBox2.
            // Если в дизайнере связь потеряна — фильтрация раньше не работала.
            // Отписка перед подпиской исключает двойной вызов, если связь уже есть.
            this.textBox2.TextChanged -= this.textBox2_TextChanged;
            this.textBox2.TextChanged += this.textBox2_TextChanged;

            // TODO: данная строка кода позволяет загрузить данные в таблицу "database1DataSet1.Reviews". При необходимости она может быть перемещена или удалена.
            this.reviewsTableAdapter.Fill(this.databaseShopDataSet.Reviews);
        }
        

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void reviewsDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ;
        }
    }
}
