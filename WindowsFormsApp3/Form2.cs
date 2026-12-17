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
            comboBoxGrade.SelectedIndex = 0;
        }
        
        private void UpdateStatistics()
        {
            DataTable reviews = this.databaseShopDataSet.Reviews;

            // Если данных нет
            if (reviews == null || reviews.Rows.Count == 0)
            {
                labelAvgGrade.Text = " нет данных";
                labelAvgCategory.Text = " нет данных";
                return;
            }

            // ---------- 1. Средняя оценка ----------
            double sum = 0;
            int count = 0;

            foreach (DataRow row in reviews.Rows)
            {
                if (row["Grade"] != DBNull.Value)
                {
                    sum += Convert.ToDouble(row["Grade"]);
                    count++;
                }
            }

            if (count > 0)
            {
                double avg = sum / count;
                labelAvgGrade.Text = $" {avg:F2}";
            }
            else
            {
                labelAvgGrade.Text = " нет данных";
            }

            // ---------- 2. Самая популярная оценка (цифра 1–5) ----------
            int[] freq = new int[6]; // freq[1] ... freq[5]

            foreach (DataRow row in reviews.Rows)
            {
                if (row["Grade"] != DBNull.Value)
                {
                    int g = Convert.ToInt32(row["Grade"]);
                    if (g >= 1 && g <= 5)
                        freq[g]++;
                }
            }

            int maxFreq = 0;
            int popular = 0;

            for (int i = 1; i <= 5; i++)
            {
                if (freq[i] > maxFreq)
                {
                    maxFreq = freq[i];
                    popular = i;
                }
            }

            if (popular > 0)
            {
                labelAvgCategory.Text =
                    $": {popular} (встречается {maxFreq} раз)";
            }
            else
            {
                labelAvgCategory.Text = " нет данных";
            }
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
                this.reviewsTableAdapter.Fill(this.databaseShopDataSet.Reviews);
                UpdateStatistics(); // <-- добавить
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось обновить данные:\n" + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            this.textBox2.TextChanged -= this.textBox2_TextChanged;
            this.textBox2.TextChanged += this.textBox2_TextChanged;

            this.reviewsTableAdapter.Fill(this.databaseShopDataSet.Reviews);

            UpdateStatistics(); // <-- добавить
        }
        

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void reviewsDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ;
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }
    }
}
