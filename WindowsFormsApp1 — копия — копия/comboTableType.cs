using System;
using System.Data;
using System.Windows.Forms;
using static WindowsFormsApp1.Program;

namespace WindowsFormsApp1
{
    public partial class comboTableType : Form
    {
        public comboTableType()
        {
            InitializeComponent();

            // Заполняем выпадающий список значениями, если он пуст в дизайнере
            if (this.comboBox1.Items.Count == 0)
            {
                this.comboBox1.Items.AddRange(new string[] { "Счет", "Цель", "Категория", "Транзакция" });
            }
            this.comboBox1.SelectedIndex = 0;
            UpdateFormFields();
        }

        // Событие изменения выбора в выпадающем списке
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFormFields();
        }

        // Управление отображением текстовых полей под выбранную таблицу
        private void UpdateFormFields()
        {
            // Очищаем и скрываем поля по умолчанию
            txtField1.Text = txtField2.Text = txtField3.Text = txtField4.Text = "";
            txtField1.Visible = txtField2.Visible = txtField3.Visible = txtField4.Visible = false;
            lbl1.Visible = lbl2.Visible = lbl3.Visible = lbl4.Visible = false;

            if (this.comboBox1.SelectedItem == null) return;
            string selected = this.comboBox1.SelectedItem.ToString();

            switch (selected)
            {
                case "Счет":
                    lbl1.Text = "Название счета:"; lbl1.Visible = txtField1.Visible = true;
                    lbl2.Text = "Начальный баланс:"; lbl2.Visible = txtField2.Visible = true;
                    break;

                case "Цель":
                    lbl1.Text = "Название цели:"; lbl1.Visible = txtField1.Visible = true;
                    lbl2.Text = "Целевая сумма:"; lbl2.Visible = txtField2.Visible = true;
                    lbl3.Text = "Дата дедлайна (дд.мм.гггг):"; lbl3.Visible = txtField3.Visible = true;
                    break;

                case "Категория":
                    lbl1.Text = "Название категории:"; lbl1.Visible = txtField1.Visible = true;
                    lbl4.Text = "Тип операции (Доход/Расход):"; lbl4.Visible = txtField4.Visible = true;
                    break;

                case "Транзакция":
                    lbl1.Text = "Описание транзакции:"; lbl1.Visible = txtField1.Visible = true;
                    lbl2.Text = "Сумма операции:"; lbl2.Visible = txtField2.Visible = true;
                    lbl3.Text = "Дата операции:"; lbl3.Visible = txtField3.Visible = true;
                    lbl4.Text = "ID категории (число):"; lbl4.Visible = txtField4.Visible = true;
                    break;
            }
        }

        // Код кнопки добавления данных в базу
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (this.comboBox1.SelectedItem == null) return;
            string selectedTable = this.comboBox1.SelectedItem.ToString();

            try
            {
                if (selectedTable == "Счет")
                {
                    var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.AccountsTableAdapter();
                    // Баланс передаем как текст, так как поле в БД текстовое
                    adapter.Insert(CurrentUser.Id, txtField1.Text.Trim(), txtField2.Text.Trim());
                }
                else if (selectedTable == "Цель")
                {
                    // Имя адаптера исправлено под твой проект (с нижним подчеркиванием)
                    var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.SavingsGoalsTableAdapter();

                    // Конвертируем введенный текст дедлайна в реальный тип даты перед отправкой в Access
                    DateTime deadlineDate = Convert.ToDateTime(txtField3.Text.Trim());

                    // Суммы передаем строками, а дату передаем как объект DateTime
                    adapter.Insert(CurrentUser.Id, txtField1.Text.Trim(), txtField2.Text.Trim(), "0", deadlineDate);
                }
                else if (selectedTable == "Категория")
                {
                    var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.CategoriesTableAdapter();
                    adapter.Insert(txtField1.Text.Trim(), txtField4.Text.Trim());
                }
                else if (selectedTable == "Транзакция")
                {
                    var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.TransactionsTableAdapter();
                    // Конвертируем введенный текст в реальный тип даты перед отправкой в Access
                    DateTime operationDate = Convert.ToDateTime(txtField3.Text.Trim());
                    adapter.Insert(CurrentUser.Id, Convert.ToInt32(txtField4.Text), txtField1.Text.Trim(), txtField2.Text.Trim(), operationDate);
                }

                MessageBox.Show("Данные успешно внесены в таблицу " + selectedTable + "!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка формата ввода данных! Проверьте правильность заполнения полей.\n\nТехническая информация: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
