using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PasswordAuthSystem
{
    public partial class ChangePasswordForm : Form
    {
        private const string TEMP_DATA_FILE = "users.dat";
        private string username;

        public ChangePasswordForm(string user)
        {
            InitializeComponent();
            username = user;
            this.Text = $"Зміна пароля - {username}";
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            List<UserAccount> users = LoadUsers();
            int index = users.FindIndex(u => u.name == username);

            if (index < 0)
            {
                MessageBox.Show("Користувача не знайдено!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserAccount user = users[index];

            if (user.password != oldPassword)
            {
                MessageBox.Show("Невірний старий пароль!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Паролі не співпадають!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Варіант 9: Перевірка
            if (user.restrictionsEnabled && !string.IsNullOrEmpty(newPassword))
            {
                if (!ValidatePassword(newPassword))
                {
                    MessageBox.Show(
                        "Пароль не відповідає вимогам!\n\n" +
                        "Пароль повинен містити:\n" +
                        "✓ Рядкові букви (a-z, а-я)\n" +
                        "✓ Прописні букви (A-Z, А-Я)\n" +
                        "✓ Розділові знаки (.,;:!?-)\n\n" +
                        "Приклад: Hello, World!",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            user.password = newPassword;
            users[index] = user;

            SaveUsers(users);

            MessageBox.Show("Пароль успішно змінено!", "Успіх",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Варіант 9: Валідація пароля
        private bool ValidatePassword(string password)
        {
            bool hasLowerCase = false;
            bool hasUpperCase = false;
            bool hasPunctuation = false;

            char[] punctuationMarks = { '.', ',', ';', ':', '!', '?', '-',
                '(', ')', '[', ']', '{', '}', '"', '\'', '/', '\\', '—', '–' };

            foreach (char c in password)
            {
                if (char.IsLower(c))
                    hasLowerCase = true;

                if (char.IsUpper(c))
                    hasUpperCase = true;

                if (punctuationMarks.Contains(c) || char.IsPunctuation(c))
                    hasPunctuation = true;
            }

            return hasLowerCase && hasUpperCase && hasPunctuation;
        }

        private List<UserAccount> LoadUsers()
        {
            List<UserAccount> users = new List<UserAccount>();

            if (!File.Exists(TEMP_DATA_FILE))
                return users;

            using (StreamReader sr = new StreamReader(TEMP_DATA_FILE))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        users.Add(new UserAccount
                        {
                            name = parts[0],
                            password = parts[1],
                            blocked = bool.Parse(parts[2]),
                            restrictionsEnabled = bool.Parse(parts[3]),
                            minLength = int.Parse(parts[4])
                        });
                    }
                }
            }

            return users;
        }

        private void SaveUsers(List<UserAccount> users)
        {
            using (StreamWriter sw = new StreamWriter(TEMP_DATA_FILE, false))
            {
                foreach (var user in users)
                {
                    sw.WriteLine($"{user.name}|{user.password}|{user.blocked}|" +
                        $"{user.restrictionsEnabled}|{user.minLength}");
                }
            }
        }
    }
}