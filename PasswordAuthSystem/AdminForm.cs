using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PasswordAuthSystem
{
    public partial class AdminForm : Form
    {
        private const string TEMP_DATA_FILE = "users.dat";
        private List<UserAccount> users = new List<UserAccount>();

        public AdminForm()
        {
            InitializeComponent();
            LoadUsersList();
        }

        private void LoadUsersList()
        {
            users = LoadUsers();
            listBoxUsers.Items.Clear();

            foreach (var user in users)
            {
                string status = user.blocked ? "[ЗАБЛОКОВАНО]" : "";
                string restrictions = user.restrictionsEnabled ? "[ОБМЕЖЕННЯ]" : "";
                listBoxUsers.Items.Add($"{user.name} {status} {restrictions}");
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string username = Microsoft.VisualBasic.Interaction.InputBox(
                "Введіть ім'я нового користувача:", "Додати користувача", "");

            if (string.IsNullOrEmpty(username))
                return;

            if (users.Any(u => u.name == username))
            {
                MessageBox.Show("Користувач з таким іменем вже існує!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            users.Add(new UserAccount
            {
                name = username,
                password = "",
                blocked = false,
                restrictionsEnabled = false,
                minLength = 0
            });

            SaveUsers(users);
            LoadUsersList();
            MessageBox.Show("Користувача додано!", "Успіх",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBlockUser_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedIndex < 0)
            {
                MessageBox.Show("Виберіть користувача!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listBoxUsers.SelectedIndex;
            UserAccount user = users[index];

            if (user.name == "ADMIN")
            {
                MessageBox.Show("Неможливо заблокувати адміністратора!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            user.blocked = !user.blocked;
            users[index] = user;

            SaveUsers(users);
            LoadUsersList();

            MessageBox.Show(user.blocked ? "Користувача заблоковано!" :
                "Користувача розблоковано!", "Успіх",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnToggleRestrictions_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedIndex < 0)
            {
                MessageBox.Show("Виберіть користувача!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = listBoxUsers.SelectedIndex;
            UserAccount user = users[index];

            user.restrictionsEnabled = !user.restrictionsEnabled;
            users[index] = user;

            SaveUsers(users);
            LoadUsersList();

            MessageBox.Show(user.restrictionsEnabled ?
                "Обмеження увімкнено!" : "Обмеження вимкнено!",
                "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changeForm = new ChangePasswordForm("ADMIN");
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

        private List<UserAccount> LoadUsers()
        {
            List<UserAccount> usersList = new List<UserAccount>();

            if (!File.Exists(TEMP_DATA_FILE))
                return usersList;

            using (StreamReader sr = new StreamReader(TEMP_DATA_FILE))
            {
                while (!sr.EndOfStream)
                {
                    string? line = sr.ReadLine();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        usersList.Add(new UserAccount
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

            return usersList;
        }

        private void SaveUsers(List<UserAccount> usersList)
        {
            using (StreamWriter sw = new StreamWriter(TEMP_DATA_FILE, false))
            {
                foreach (var user in usersList)
                {
                    sw.WriteLine($"{user.name}|{user.password}|{user.blocked}|" +
                        $"{user.restrictionsEnabled}|{user.minLength}");
                }
            }
        }
    }
}