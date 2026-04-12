using System;
using System.IO;
using System.Windows.Forms;
using PasswordAuthSystem;
using IWshRuntimeLibrary;

using File = System.IO.File;

namespace InstallerApp
{
    public partial class InstallerForm : Form
    {
        private TextBox txtInstallPath;
        private Button btnBrowse;
        private Button btnInstall;
        private Label lblStatus;
        private RichTextBox txtLog;

        public InstallerForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Інсталятор - Система автентифікації";
            this.Size = new System.Drawing.Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            Label lblTitle = new Label
            {
                Text = "ІНСТАЛЯЦІЯ ПРОГРАМИ",
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(200, 20),
                AutoSize = true
            };

            // Мітка шляху
            Label lblPath = new Label
            {
                Text = "Папка встановлення:",
                Location = new System.Drawing.Point(30, 80),
                AutoSize = true
            };

            // Поле шляху
            txtInstallPath = new TextBox
            {
                Location = new System.Drawing.Point(30, 105),
                Size = new System.Drawing.Size(530, 25),
                Text = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "PasswordAuthSystem")
            };

            // Кнопка вибору папки
            btnBrowse = new Button
            {
                Text = "Огляд...",
                Location = new System.Drawing.Point(570, 103),
                Size = new System.Drawing.Size(90, 27)
            };
            btnBrowse.Click += BtnBrowse_Click;

            // Кнопка встановлення
            btnInstall = new Button
            {
                Text = "ВСТАНОВИТИ",
                Location = new System.Drawing.Point(250, 150),
                Size = new System.Drawing.Size(180, 40),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold)
            };
            btnInstall.Click += BtnInstall_Click;

            // Статус
            lblStatus = new Label
            {
                Text = "Готово до встановлення",
                Location = new System.Drawing.Point(30, 210),
                Size = new System.Drawing.Size(630, 30),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.Blue
            };

            // Лог
            Label lblLog = new Label
            {
                Text = "Лог встановлення:",
                Location = new System.Drawing.Point(30, 250),
                AutoSize = true
            };

            txtLog = new RichTextBox
            {
                Location = new System.Drawing.Point(30, 275),
                Size = new System.Drawing.Size(630, 220),
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9)
            };

            // Додавання на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblPath);
            this.Controls.Add(txtInstallPath);
            this.Controls.Add(btnBrowse);
            this.Controls.Add(btnInstall);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblLog);
            this.Controls.Add(txtLog);
        }

        private void AddLog(string message, bool isError = false)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            txtLog.AppendText($"[{timestamp}] {message}\n");
            if (isError)
            {
                txtLog.SelectionStart = txtLog.Text.Length - message.Length - 13;
                txtLog.SelectionLength = message.Length;
                txtLog.SelectionColor = System.Drawing.Color.Red;
            }
            txtLog.ScrollToCaret();
            Application.DoEvents();
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Виберіть папку для встановлення";
                dialog.SelectedPath = txtInstallPath.Text;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtInstallPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnInstall_Click(object sender, EventArgs e)
        {
            try
            {
                btnInstall.Enabled = false;
                btnBrowse.Enabled = false;
                txtLog.Clear();

                string installPath = txtInstallPath.Text;

                if (string.IsNullOrEmpty(installPath))
                {
                    MessageBox.Show("Виберіть папку встановлення!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnInstall.Enabled = true;
                    btnBrowse.Enabled = true;
                    return;
                }

                // ===== КРОК 1: Визначення папки з файлами =====
                lblStatus.Text = "Пошук файлів програми...";
                AddLog("Початок встановлення");

                // Шукаємо папку з PasswordAuthSystem.exe
                string currentDir = AppDomain.CurrentDomain.BaseDirectory;
                AddLog($"Поточна папка: {currentDir}");

                string sourceExe = Path.Combine(currentDir, "PasswordAuthSystem.exe");

                if (!File.Exists(sourceExe))
                {
                    AddLog("PasswordAuthSystem.exe не знайдено в поточній папці!", true);
                    AddLog("Шукаємо в інших місцях...");

                    // Пробуємо папку вище
                    string parentDir = Directory.GetParent(currentDir).FullName;
                    sourceExe = Path.Combine(parentDir, "PasswordAuthSystem.exe");

                    if (!File.Exists(sourceExe))
                    {
                        MessageBox.Show(
                            "Не знайдено файл PasswordAuthSystem.exe!\n\n" +
                            $"Перевірте що файл знаходиться в папці:\n{currentDir}\n\n" +
                            "Скопіюйте всі файли з bin\\Debug або bin\\Release\\Publish " +
                            "в папку з інсталятором!",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        btnInstall.Enabled = true;
                        btnBrowse.Enabled = true;
                        return;
                    }

                    currentDir = parentDir;
                    AddLog($"Знайдено в: {currentDir}");
                }
                else
                {
                    AddLog("✓ PasswordAuthSystem.exe знайдено");
                }

                // ===== КРОК 2: Створення папки =====
                lblStatus.Text = "Створення папки встановлення...";
                AddLog($"Створення папки: {installPath}");

                if (!Directory.Exists(installPath))
                {
                    Directory.CreateDirectory(installPath);
                    AddLog("✓ Папку створено");
                }
                else
                {
                    AddLog("✓ Папка вже існує");
                }

                // ===== КРОК 3: Копіювання файлів =====
                lblStatus.Text = "Копіювання файлів...";
                AddLog("Копіювання файлів:");

                string[] allFiles = Directory.GetFiles(currentDir);
                int copiedCount = 0;

                foreach (string sourceFile in allFiles)
                {
                    string fileName = Path.GetFileName(sourceFile);

                    // Пропускаємо файли інсталятора
                    if (fileName.Contains("InstallerApp"))
                    {
                        AddLog($"  - Пропущено: {fileName}");
                        continue;
                    }

                    string destFile = Path.Combine(installPath, fileName);

                    try
                    {
                        File.Copy(sourceFile, destFile, true);
                        AddLog($"  ✓ {fileName}");
                        copiedCount++;
                    }
                    catch (Exception ex)
                    {
                        AddLog($"  ✗ Помилка копіювання {fileName}: {ex.Message}", true);
                    }
                }

                AddLog($"Всього скопійовано файлів: {copiedCount}");

                if (copiedCount == 0)
                {
                    throw new Exception("Не вдалось скопіювати жодного файлу!");
                }

                // ===== КРОК 4: Збір інформації про систему =====
                lblStatus.Text = "Збір інформації про систему...";
                AddLog("\nЗбір системної інформації:");

                string systemInfo = SystemInfoCollector.CollectSystemInfo();
                AddLog(systemInfo);

                // ===== КРОК 5: ПІДГОТОВКА ДАНИХ (БЕЗ ручного хешування) =====
                byte[] dataToSign = System.Text.Encoding.UTF8.GetBytes(systemInfo);

                // ===== КРОК 6: Генерація ключів =====
                lblStatus.Text = "Генерація криптографічних ключів...";
                AddLog("\nГенерація RSA ключів (2048 біт)...");

                var (publicKey, privateKey) = CryptoHelper.GenerateKeyPair();
                AddLog("✓ Ключі згенеровано");

                // ===== КРОК 7: Підписування =====
                lblStatus.Text = "Підписування даних...";
                AddLog("Створення цифрового підпису...");

                // ПЕРЕДАЄМО dataToSign ЗАМІСТЬ hash
                byte[] signature = CryptoHelper.SignData(dataToSign, privateKey);
                string signatureBase64 = CryptoHelper.ToBase64(signature);
                AddLog($"✓ Підпис створено");

                // ===== КРОК 8: Запис у реєстр =====
                lblStatus.Text = "Запис у реєстр Windows...";
                AddLog("\nЗапис у реєстр:");

                RegistryHelper.SaveSignature(signatureBase64);
                AddLog("✓ Підпис збережено");

                RegistryHelper.SavePublicKey(publicKey);
                AddLog("✓ Публічний ключ збережено");

                // ===== КРОК 9: Парольна фраза для шифрування =====
                lblStatus.Text = "Налаштування парольної фрази...";
                AddLog("\nНалаштування шифрування файлу облікових записів:");

                string passwordPhrase = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введіть парольну фразу для шифрування файлу облікових записів.\n\n" +
                    "Ця фраза буде використовуватись для захисту даних користувачів.\n" +
                    "Запам'ятайте її - без неї неможливо буде відновити дані!",
                    "Парольна фраза",
                    "MySecurePassword123");

                if (string.IsNullOrEmpty(passwordPhrase))
                {
                    AddLog("✗ Парольну фразу не введено! Використано значення за замовчуванням.", true);
                    passwordPhrase = "DefaultPassword" + DateTime.Now.Ticks;
                }

                AddLog($"Парольна фраза встановлена (довжина: {passwordPhrase.Length} символів)");

                // Зберігаємо парольну фразу в реєстр
                RegistryHelper.SavePasswordPhrase(passwordPhrase);
                AddLog("✓ Парольну фразу збережено в реєстр");

                // Шифруємо файл users.dat якщо він існує
                string usersDataPath = Path.Combine(installPath, "users.dat");
                if (File.Exists(usersDataPath))
                {
                    try
                    {
                        AddLog("Шифрування файлу users.dat...");
                        string encryptedPath = usersDataPath + ".enc";

                        FileEncryption.EncryptFile(usersDataPath, encryptedPath, passwordPhrase);

                        // Видаляємо оригінал
                        File.Delete(usersDataPath);

                        // Перейменовуємо зашифрований файл
                        File.Move(encryptedPath, usersDataPath);

                        AddLog("✓ Файл users.dat зашифровано");
                    }
                    catch (Exception ex)
                    {
                        AddLog($"✗ Помилка шифрування: {ex.Message}", true);
                    }
                }

                // ===== КРОК 10: Створення ярлика =====
                lblStatus.Text = "Створення ярлика...";
                string finalExePath = Path.Combine(installPath, "PasswordAuthSystem.exe");
                CreateDesktopShortcut(finalExePath);

                // ===== ЗАВЕРШЕННЯ =====
                lblStatus.Text = "✓ Встановлення завершено успішно!";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                
                MessageBox.Show("Програму успішно встановлено та прив'язано до цього ПК!", 
                    "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Пропонуємо запустити
                if (MessageBox.Show(
                    "Запустити програму зараз?",
                    "Запуск",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        string exePath = Path.Combine(installPath, "PasswordAuthSystem.exe");
                        System.Diagnostics.Process.Start(exePath);
                        AddLog($"Запущено: {exePath}");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        AddLog($"Помилка запуску: {ex.Message}", true);
                        MessageBox.Show(
                            $"Не вдалось запустити програму:\n{ex.Message}",
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Помилка встановлення!";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                AddLog($"\nКРИТИЧНА ПОМИЛКА: {ex.Message}", true);
                AddLog(ex.StackTrace, true);

                MessageBox.Show(
                    $"Помилка встановлення:\n\n{ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnInstall.Enabled = true;
                btnBrowse.Enabled = true;
            }
        }

        private void CreateDesktopShortcut(string targetExePath)
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string shortcutLocation = Path.Combine(desktopPath, "PasswordAuthSystem.lnk");

                WshShell shell = new WshShell();
                IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutLocation);

                shortcut.Description = "Система автентифікації";
                shortcut.TargetPath = targetExePath; 
                shortcut.WorkingDirectory = Path.GetDirectoryName(targetExePath);
                shortcut.Save();

                AddLog("✓ Ярлик на робочому столі створено");
            }
            catch (Exception ex)
            {
                AddLog($"✗ Не вдалося створити ярлик: {ex.Message}", true);
            }
        }
    }
}