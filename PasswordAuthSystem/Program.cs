using System;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace PasswordAuthSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ===== КРОК 1: ПЕРЕВІРКА ЗАХИСТУ =====
            if (!IsLicenseValid())
            {
                Application.Exit();
                return;
            }

            // ===== КРОК 2: ЗАПУСК ПРОГРАМИ =====
            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критична помилка: {ex.Message}");
            }
        }

        private static bool IsLicenseValid()
        {
            try
            {
                // 1. Збираємо поточну інформацію про залізо
                string currentSystemInfo = SystemInfoCollector.CollectSystemInfo();
                byte[] currentDataBytes = Encoding.UTF8.GetBytes(currentSystemInfo);

                // 2. Зчитуємо підпис та публічний ключ з реєстру
                string storedSignatureBase64 = RegistryHelper.LoadSignature();
                string publicKeyXml = RegistryHelper.LoadPublicKey();

                // 3. Перевіряємо, чи взагалі є дані в реєстрі
                if (string.IsNullOrEmpty(storedSignatureBase64) || string.IsNullOrEmpty(publicKeyXml))
                {
                    MessageBox.Show("Помилка ліцензії: Програма не встановлена належним чином!",
                        "Захист", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // 4. Конвертуємо підпис назад у байти
                byte[] signatureBytes = CryptoHelper.FromBase64(storedSignatureBase64);

                // 5. ВЛАСНЕ ПЕРЕВІРКА
                bool isValid = CryptoHelper.VerifySignature(currentDataBytes, signatureBytes, publicKeyXml);

                if (!isValid)
                {
                    MessageBox.Show("Критична помилка захисту!\n\n" +
                        "Підпис не відповідає цьому комп'ютеру. Можливо, програму було скопійовано " +
                        "або конфігурацію було змінено.",
                        "Відмовлено в доступі", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка під час перевірки захисту: {ex.Message}");
                return false;
            }
        }
    }
}