using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormSearch : Form
    {
        // Сюда сохранится введенный текст, чтобы главная форма могла его забрать
        public string SearchText { get; private set; }

        public FormSearch()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            SearchText = txtSearchQuery.Text.Trim();
            this.DialogResult = DialogResult.OK; // Сигнал главной форме, что пора искать
            this.Close();
        }
    }
}
