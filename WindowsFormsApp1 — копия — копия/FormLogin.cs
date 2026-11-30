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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Создаем адаптер пользователей прямо в коде, чтобы не зависеть от дизайнера формы
            var adapter = new WindowsFormsApp1.БДDataSetTableAdapters.UsersTableAdapter();

            // Вытаскиваем таблицу пользователей
            var userTable = adapter.GetData();

            // Ищем совпадение по логину и паролю
            var user = userTable.AsEnumerable().FirstOrDefault(u =>
                u.Field<string>("username") == txtUsername.Text &&
                u.Field<string>("password") == txtPassword.Text);

            if (user != null)
            {
                CurrentUser.Id = user.Field<int>("Id_user");
                CurrentUser.Role = user.Field<string>("Role");

                this.Hide();
                Form1 mainForm = new Form1();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormRegister regForm = new FormRegister();
            regForm.ShowDialog(); // Открываем регистрацию модальным ок
        }
    }
}
