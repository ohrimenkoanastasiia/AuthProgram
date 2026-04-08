using System;
using System.Windows.Forms;

namespace PasswordAuthSystem
{
    public partial class UserForm : Form
    {
        private string username;

        public UserForm(string user)
        {
            InitializeComponent();
            username = user;
            this.Text = $"Користувач - {username}";
            lblWelcome.Text = $"Вітаємо, {username}!";
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changeForm = new ChangePasswordForm(username);
            changeForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Програма розмежування повноважень користувачів\n\n" +
                "ФБ-33 Охріменко Анастасія Варіант 9: Наявність рядкових і прописних букв, а також розділових знаків\n\n" +
                "Лабораторна робота №1",
                "Про програму",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}