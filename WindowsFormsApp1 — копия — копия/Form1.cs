using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.Program;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.SavingsGoals". При необходимости она может быть перемещена или удалена.
            this.savingsGoalsTableAdapter.Fill(this.бДDataSet1.SavingsGoals);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.бДDataSet.Users);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Accounts". При необходимости она может быть перемещена или удалена.
            this.accountsTableAdapter.Fill(this.бДDataSet.Accounts);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.бДDataSet.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet.Transactions". При необходимости она может быть перемещена или удалена.
            this.transactionsTableAdapter.Fill(this.бДDataSet.Transactions);

            // 2. Проверяем роль вошедшего пользователя
            if (CurrentUser.Role == "User")
            {
                // Удаляем запрещенные вкладки из TabControl, чтобы обычный юзер их даже не видел
                // Замени "tabPage5" и "tabPage2" на реальные (Name) твоих вкладок "Users" и "Categories"
                tabControl1.TabPages.Remove(tabPage5); // Прячем вкладку пользователей
                tabControl1.TabPages.Remove(tabPage2); // Прячем вкладку категорий

                // Накладываем фильтры на BindingSource, чтобы юзер видел ТОЛЬКО СВОИ записи
                // (Имена bindingSource возьми из нижней панели дизайнера Form1, обычно они такие)
                accountsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
                savingsGoalsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
                transactionsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
            }
            else if (CurrentUser.Role == "Admin")
            {
                // Если вошел Админ — сбрасываем любые фильтры, он видит абсолютно всё
                accountsBindingSource.Filter = null;
                savingsGoalsBindingSource.Filter = null;
                transactionsBindingSource.Filter = null;

                // Вкладки для админа остаются на месте автоматически
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Прячем текущее окно регистрации

            FormLogin loginForm = new FormLogin();
            loginForm.ShowDialog(); // Открываем форму входа заново

            this.Close(); // Полностью закрываем регистрацию после выхода из входа
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Вызываем форму по её новому имени класса
            comboTableType addForm = new comboTableType();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // Обновляем все таблицы на экране после успешного добавления
                this.accountsTableAdapter.Fill(this.бДDataSet.Accounts);
                this.savingsGoalsTableAdapter.Fill(this.бДDataSet1.SavingsGoals);
                this.categoriesTableAdapter.Fill(this.бДDataSet.Categories);
                this.transactionsTableAdapter.Fill(this.бДDataSet.Transactions);
            }
        }
    }
}
