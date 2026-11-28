using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Busines
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Transactions". При необходимости она может быть перемещена или удалена.
            this.transactionsTableAdapter.Fill(this.бДDataSet.Transactions);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.бДDataSet.Users);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Savings_Goals". При необходимости она может быть перемещена или удалена.
            this.savings_GoalsTableAdapter.Fill(this.бДDataSet.Savings_Goals);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.бДDataSet.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Accounts". При необходимости она может быть перемещена или удалена.
            this.accountsTableAdapter.Fill(this.бДDataSet.Accounts);

        }
    }
}
