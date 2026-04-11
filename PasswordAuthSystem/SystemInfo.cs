using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordAuthSystem
{
    public static class SystemInfoCollector
    {
        // Імпорт WinAPI функцій
        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        private const int SM_CMOUSEBUTTONS = 43; // Кількість кнопок миші
        private const int SM_CYSCREEN = 1;       // Висота екрану

        /// <summary>
        /// Збирає інформацію про систему
        /// </summary>
        public static string CollectSystemInfo()
        {
            StringBuilder info = new StringBuilder();

            try
            {
                // 1. Ім'я користувача
                info.AppendLine($"UserName:{Environment.UserName}");

                // 2. Ім'я комп'ютера
                info.AppendLine($"ComputerName:{Environment.MachineName}");

                // 3. Шлях до Windows
                string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                info.AppendLine($"WindowsDir:{windowsDir}");

                // 4. Шлях до System32
                string systemDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
                info.AppendLine($"SystemDir:{systemDir}");

                // 5. Кількість кнопок миші
                int mouseButtons = GetSystemMetrics(SM_CMOUSEBUTTONS);
                info.AppendLine($"MouseButtons:{mouseButtons}");

                // 6. Висота екрану
                int screenHeight = GetSystemMetrics(SM_CYSCREEN);
                info.AppendLine($"ScreenHeight:{screenHeight}");

                // 7. Мітка тома (диск C:)
                try
                {
                    DriveInfo driveInfo = new DriveInfo("C");
                    if (driveInfo.IsReady)
                    {
                        string volumeLabel = driveInfo.VolumeLabel;
                        if (string.IsNullOrEmpty(volumeLabel))
                            volumeLabel = "NO_LABEL";
                        info.AppendLine($"VolumeLabel:{volumeLabel}");
                    }
                    else
                    {
                        info.AppendLine("VolumeLabel:NOT_READY");
                    }
                }
                catch
                {
                    info.AppendLine("VolumeLabel:ERROR");
                }
            }
            catch (Exception ex)
            {
                info.AppendLine($"ERROR:{ex.Message}");
            }

            return info.ToString();
        }

        /// <summary>
        /// Обчислює SHA256 хеш рядка
        /// </summary>
        public static byte[] ComputeHash(string data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                return sha256.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Конвертує байти в hex рядок
        /// </summary>
        public static string BytesToHex(byte[] bytes)
        {
            StringBuilder hex = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                hex.AppendFormat("{0:x2}", b);
            }
            return hex.ToString();
        }
    }
}