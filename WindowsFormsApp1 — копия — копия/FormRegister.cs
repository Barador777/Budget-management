using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, что все поля заполнены
            if (string.IsNullOrWhiteSpace(txtNewUsername.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text) ||
                string.IsNullOrWhiteSpace(txtMonthlyLimit.Text))
            {
                MessageBox.Show("Заполните все поля!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверяем, корректно ли введено число лимита
            if (!int.TryParse(txtMonthlyLimit.Text, out int monthlyLimit))
            {
                MessageBox.Show("Лимит должен быть целым числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 3. Создаем адаптер для работы с таблицей пользователей
                var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.UsersTableAdapter();
                var userTable = adapter.GetData();

       
                // 4. Проверяем, нет ли уже пользователя с таким логином (защита от пустых значений в БД)
                bool isExist = userTable.AsEnumerable().Any(u =>
                    !u.IsNull("username") &&
                    u.Field<string>("username").Equals(txtNewUsername.Text.Trim(), StringComparison.OrdinalIgnoreCase));


                // 5. Добавляем новую строку в базу данных Access
                // Метод Insert принимает параметры в порядке колонок в базе: username, monthly_limit, password, Role
                adapter.Insert(txtNewUsername.Text.Trim(), txtMonthlyLimit.Text.Trim(), txtNewPassword.Text, "User");


                MessageBox.Show("Регистрация успешно завершена! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Закрываем форму регистрации и возвращаемся на форму входа
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}