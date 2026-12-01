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
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet11.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.бДDataSet11.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.бДDataSet1.Users);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.Transactions". При необходимости она может быть перемещена или удалена.
            this.transactionsTableAdapter.Fill(this.бДDataSet1.Transactions);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.Categories". При необходимости она может быть перемещена или удалена.
            this.categoriesTableAdapter.Fill(this.бДDataSet1.Categories);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.Accounts". При необходимости она может быть перемещена или удалена.
            this.accountsTableAdapter.Fill(this.бДDataSet1.Accounts);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "бДDataSet1.SavingsGoals". При необходимости она может быть перемещена или удалена.
            this.savingsGoalsTableAdapter.Fill(this.бДDataSet1.SavingsGoals);
    

            // 2. Проверяем роль вошедшего пользователя
            if (CurrentUser.Role == "User")
            {
                // Удаляем запрещенные вкладки из TabControl, чтобы обычный юзер их даже не видел
                // Замени "tabPage5" и "tabPage2" на реальные (Name) твоих вкладок "Users" и "Categories"
                tabControl1.TabPages.Remove(tabPage5); // Прячем ТОЛЬКО вкладку пользователей (Users)

                // tabControl1.TabPages.Remove(tabPageCategories); <--- Эту строку удали, чтобы категории были видны!

                // Фильтры для личных таблиц оставляем как есть
                accountsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
                savingsGoalsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
                transactionsBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
                categoriesBindingSource.Filter = $"Id_user = {CurrentUser.Id}";
            }
            else if (CurrentUser.Role == "Admin")
            {
                // Если вошел Админ — сбрасываем любые фильтры, он видит абсолютно всё
                accountsBindingSource.Filter = null;
                savingsGoalsBindingSource.Filter = null;
                transactionsBindingSource.Filter = null;
                categoriesBindingSource.Filter = null;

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
            comboTableType addForm = new comboTableType();
            addForm.ShowDialog(); // Просто ждем, пока окно добавления закроется

            // Сразу после закрытия безусловно перезагружаем все таблицы из базы
            this.accountsTableAdapter.Fill(this.бДDataSet1.Accounts);
            this.savingsGoalsTableAdapter.Fill(this.бДDataSet1.SavingsGoals);
            this.categoriesTableAdapter.Fill(this.бДDataSet1.Categories);
            this.transactionsTableAdapter.Fill(this.бДDataSet1.Transactions);

            // Жестко перерисовываем все сетки на экране
            accountsBindingSource.ResetBindings(false);
            savingsGoalsBindingSource.ResetBindings(false);
            categoriesBindingSource.ResetBindings(false);
            transactionsBindingSource.ResetBindings(false);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormSearch searchForm = new FormSearch();

            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                string searchText = searchForm.SearchText.ToLower();

                // Автоматически находим DataGridView на текущей открытой вкладке
                DataGridView activeGrid = tabControl1.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();

                if (activeGrid == null) return;

                // Сначала снимаем старое синее выделение со всех строк
                activeGrid.ClearSelection();

                // Если ввели пустой текст — просто оставляем выделение снятым
                if (string.IsNullOrEmpty(searchText)) return;

                bool found = false;

                // Проходим по всем строкам текущей таблицы
                foreach (DataGridViewRow row in activeGrid.Rows)
                {
                    if (row.IsNewRow) continue; // Пропускаем пустую нижнюю строку добавления

                    // Проверяем каждую ячейку в строке
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchText))
                        {
                            row.Selected = true; // Подсвечиваем всю найденную строку синим цветом!

                            // Прокручиваем таблицу к первой найденной строке
                            if (!found)
                            {
                                activeGrid.FirstDisplayedScrollingRowIndex = row.Index;
                            }
                            found = true;
                            break; // Переходим к следующей строке, так как эта уже выделена
                        }
                    }
                }

                if (!found)
                {
                    MessageBox.Show("Ничего не найдено по запросу: " + searchForm.SearchText, "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Находим таблицу на текущей открытой вкладке
            DataGridView activeGrid = tabControl1.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();

            if (activeGrid == null || activeGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выделите строку (кликните по серому квадратику слева от строки)!", "Внимание");
                return;
            }

            // Берём выделенную строку и её ID (он всегда в самой первой колонке — индекс 0)
            DataGridViewRow selectedRow = activeGrid.SelectedRows[0];
            if (selectedRow.IsNewRow || selectedRow.Cells[0].Value == null) return;

            int recordId = Convert.ToInt32(selectedRow.Cells[0].Value);
            string currentTab = tabControl1.SelectedTab.Text;

            // Определяем имя таблицы и имя её колонки с ID в базе Access
            string tableName = "";
            string idColumn = "";

            switch (currentTab)
            {
                case "Accounts":
                    tableName = "Accounts";
                    idColumn = "Id_account";
                    break;
                case "Categories":
                    tableName = "Categories";
                    idColumn = "Id_category";
                    break;
                case "Save_goals":
                    tableName = "Savings_Goals";
                    idColumn = "id_goal";
                    break;
                case "Transactions":
                    tableName = "Transactions";
                    idColumn = "Id_transaction";
                    break;
                case "Users":
                    tableName = "Users";
                    idColumn = "Id_user";
                    break;
            }

            try
            {
                // Берём строку подключения прямо из существующего адаптера и выполняем прямой SQL-запрос
                using (var conn = new System.Data.OleDb.OleDbConnection(this.accountsTableAdapter.Connection.ConnectionString))
                {
                    conn.Open();
                    string sql = $"DELETE FROM [{tableName}] WHERE [{idColumn}] = {recordId}";
                    using (var cmd = new System.Data.OleDb.OleDbCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Сразу убираем строку с экрана, чтобы не ждать перезахода
                activeGrid.Rows.Remove(selectedRow);
                MessageBox.Show("Запись навсегда удалена из базы данных!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении из БД: " + ex.Message, "Ошибка");
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Считаем общий баланс по всем счетам текущего пользователя
                double totalBalance = 0;
                foreach (var row in this.бДDataSet1.Accounts)
                {
                    if (CurrentUser.Role == "Admin" || (!row.IsNull("Id_user") && row.Id_user == CurrentUser.Id))
                    {
                        if (!row.IsNull("balance") && double.TryParse(row.balance.ToString(), out double bal))
                        {
                            totalBalance += bal;
                        }
                    }
                }

                // 2. Считаем общую сумму всех транзакций (расходов) пользователя
                double totalSpent = 0;
                int transactionCount = 0;
                foreach (var row in this.бДDataSet1.Transactions)
                {
                    if (CurrentUser.Role == "Admin" || (!row.IsNull("Id_user") && row.Id_user == CurrentUser.Id))
                    {
                        if (!row.IsNull("amount") && double.TryParse(row.amount.ToString(), out double amt))
                        {
                            totalSpent += amt;
                            transactionCount++;
                        }
                    }
                }

                // 3. Достаем ежемесячный лимит пользователя из таблицы Users
                double monthlyLimit = 0;
                var userRow = this.бДDataSet1.Users.FirstOrDefault(u => u.Id_user == CurrentUser.Id);
                if (userRow != null && !userRow.IsNull("monthly_limit"))
                {
                    double.TryParse(userRow.monthly_limit.ToString(), out monthlyLimit);
                }

                // 4. Вычисляем остаток от лимита и средний чек транзакции
                double remainingLimit = monthlyLimit - totalSpent;
                double avgTransaction = (transactionCount > 0) ? (totalSpent / transactionCount) : 0;

                string status = (remainingLimit >= 0)
                    ? $"Остаток лимита: {remainingLimit:F2} руб. (В пределах нормы)"
                    : $"ПЕРЕРАСХОД ЛИМИТА на {Math.Abs(remainingLimit):F2} руб.!";

                // 5. Выводим результаты вычислительного эксперимента на форму и в окно
                string report = $"Общий баланс на счетах: {totalBalance:F2} руб.\n" +
                                $"Всего потрачено ({transactionCount} опер.): {totalSpent:F2} руб.\n" +
                                $"Средний чек операции: {avgTransaction:F2} руб.\n" +
                                $"Месячный лимит: {monthlyLimit:F2} руб.\n" +
                                $"{status}";

             
                MessageBox.Show(report, "Результаты вычислительного эксперимента", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при расчете: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
