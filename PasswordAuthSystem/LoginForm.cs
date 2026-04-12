using System;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace PasswordAuthSystem
{
    public partial class LoginForm : Form
    {
        private const string TEMP_DATA_FILE = "users.dat";
        private int loginAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
            InitializeDataFile();
        }

        private void InitializeDataFile()
        {
            if (!File.Exists(TEMP_DATA_FILE))
            {
                List<UserAccount> users = new List<UserAccount>
                {
                    new UserAccount
                    {
                        name = "ADMIN",
                        password = "",
                        blocked = false,
                        restrictionsEnabled = false,
                        minLength = 0
                    }
                };
                SaveUsers(users);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Введіть ім'я користувача!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<UserAccount> users = LoadUsers();
            UserAccount? user = users.Cast<UserAccount?>()
                .FirstOrDefault(u => u.Value.name == username);

            if (user == null)
            {
                MessageBox.Show("Користувача не знайдено!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (MessageBox.Show("Спробувати ще раз?", "Питання",
                    MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    Application.Exit();
                }
                return;
            }

            UserAccount currentUser = user.Value;

            if (currentUser.blocked)
            {
                MessageBox.Show("Обліковий запис заблоковано!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (currentUser.password != password)
            {
                loginAttempts++;
                MessageBox.Show($"Невірний пароль! Спроба {loginAttempts} з 3",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (loginAttempts >= 3)
                {
                    MessageBox.Show("Вичерпано кількість спроб входу!",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                return;
            }

            loginAttempts = 0;

            if (username == "ADMIN")
            {
                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.ShowDialog();
                this.Show();
                txtPassword.Clear();
            }
            else
            {
                UserForm userForm = new UserForm(username);
                this.Hide();
                userForm.ShowDialog();
                this.Show();
                txtPassword.Clear();
            }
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

    private bool VerifySystemProtection()
        {
            try
            {
                // Перевірка наявності підпису
                if (!RegistryHelper.SignatureExists())
                {
                    MessageBox.Show(
                        "Програма не встановлена коректно!\n" +
                        "Запустіть програму-інсталятор.",
                        "Помилка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                // Збір інформації про поточну систему
                string systemInfo = SystemInfoCollector.CollectSystemInfo(); // <<<--- ЗМІНЕНО
                byte[] hash = SystemInfoCollector.ComputeHash(systemInfo);   // <<<--- ЗМІНЕНО

                // Зчитування підпису та публічного ключа з реєстру
                string signatureBase64 = RegistryHelper.LoadSignature();
                string publicKey = RegistryHelper.LoadPublicKey();

                if (string.IsNullOrEmpty(signatureBase64) || string.IsNullOrEmpty(publicKey))
                {
                    return false;
                }

                byte[] signature = CryptoHelper.FromBase64(signatureBase64);

                // Перевірка підпису
                bool isValid = CryptoHelper.VerifySignature(hash, signature, publicKey);

                return isValid;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка перевірки захисту: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
    }
}