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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void categoriesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.categoriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "database1DataSet.Grades". При необходимости она может быть перемещена или удалена.
            this.gradesTableAdapter.Fill(this.database1DataSet.Grades);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "database1DataSet.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.database1DataSet.Categories);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Form3"].Show();
            this.Close();
        }
    }
}
