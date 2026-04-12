using System;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace PasswordAuthSystem
{
    static class Program
    {
        private const string DATA_FILE = "users.dat";
        private const string TEMP_DATA_FILE = "users_temp.dat";
        private static string passwordPhrase = "";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. ПЕРЕВІРКА ЛІЦЕНЗІЇ (Hardware ID)
            if (!IsLicenseValid())
            {
                Application.Exit();
                return;
            }

            // 2. РОЗШИФРУВАННЯ
            if (!DecryptDataFile())
            {
                // Повідомлення вже виводиться всередині методу
                Application.Exit();
                return;
            }

            try
            {
                // 3. ЗАПУСК ГОЛОВНОЇ ФОРМИ
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критична помилка виконання: {ex.Message}", "Помилка");
            }
            finally
            {
                // 4. ШИФРУВАННЯ ТА ОЧИЩЕННЯ ПЕРЕД ВИХОДОМ
                EncryptDataFile();
            }
        }

        private static bool DecryptDataFile()
        {
            try
            {
                passwordPhrase = RegistryHelper.LoadPasswordPhrase();

                if (string.IsNullOrEmpty(passwordPhrase))
                {
                    MessageBox.Show("Парольну фразу не знайдено в реєстрі! Запустіть інсталятор.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Перевіряємо, чи існує файл і чи він містить хоча б заголовок (Salt + IV = 48 байт)
                if (File.Exists(DATA_FILE) && new FileInfo(DATA_FILE).Length >= 48)
                {
                    FileEncryption.DecryptFile(DATA_FILE, TEMP_DATA_FILE, passwordPhrase);
                }
                else
                {
                    // Якщо файлу немає або він новий (порожній), просто створюємо пустий тимчасовий файл
                    File.WriteAllText(TEMP_DATA_FILE, string.Empty);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка доступу до даних:\n{ex.Message}", "Помилка розшифрування", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void EncryptDataFile()
        {
            try
            {
                if (!File.Exists(TEMP_DATA_FILE)) return;

                // Якщо пароль є, шифруємо тимчасовий файл у основний
                if (!string.IsNullOrEmpty(passwordPhrase))
                {
                    // Використовуємо метод шифрування (старий DATA_FILE буде перезаписаний автоматично FileMode.Create)
                    FileEncryption.EncryptFile(TEMP_DATA_FILE, DATA_FILE, passwordPhrase);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося зашифрувати дані перед виходом: {ex.Message}", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                // КРИТИЧНО: Завжди видаляємо тимчасовий розшифрований файл
                if (File.Exists(TEMP_DATA_FILE))
                {
                    try { File.Delete(TEMP_DATA_FILE); } catch { /* Ігноруємо помилки видалення */ }
                }
            }
        }

        private static bool IsLicenseValid()
        {
            try
            {
                string currentSystemInfo = SystemInfoCollector.CollectSystemInfo();
                byte[] currentDataBytes = Encoding.UTF8.GetBytes(currentSystemInfo);

                string storedSignatureBase64 = RegistryHelper.LoadSignature();
                string publicKeyXml = RegistryHelper.LoadPublicKey();

                if (string.IsNullOrEmpty(storedSignatureBase64) || string.IsNullOrEmpty(publicKeyXml))
                {
                    MessageBox.Show("Ліцензія не знайдена!", "Захист", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                byte[] signatureBytes = CryptoHelper.FromBase64(storedSignatureBase64);
                return CryptoHelper.VerifySignature(currentDataBytes, signatureBytes, publicKeyXml);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка перевірки ліцензії: {ex.Message}", "Захист");
                return false;
            }
        }
    }
}