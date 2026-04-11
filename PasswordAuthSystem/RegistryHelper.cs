using Microsoft.Win32;
using System;

namespace PasswordAuthSystem
{
    public static class RegistryHelper
    {
        private const string REGISTRY_PATH = @"Software\Okhrimenko"; 
        private const string SIGNATURE_VALUE = "Signature";
        private const string PUBLIC_KEY_VALUE = "PublicKey";

        /// Зберігає підпис у реєстр

        public static void SaveSignature(string signature)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        key.SetValue(SIGNATURE_VALUE, signature);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка запису в реєстр: {ex.Message}");
            }
        }

        /// Зчитує підпис з реєстру
        public static string LoadSignature()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(SIGNATURE_VALUE);
                        return value?.ToString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка читання з реєстру: {ex.Message}");
            }

            return string.Empty;
        }

        /// Зберігає публічний ключ у реєстр
        public static void SavePublicKey(string publicKey)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        key.SetValue(PUBLIC_KEY_VALUE, publicKey);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка запису ключа в реєстр: {ex.Message}");
            }
        }

        /// Зчитує публічний ключ з реєстру

        public static string LoadPublicKey()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(PUBLIC_KEY_VALUE);
                        return value?.ToString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка читання ключа з реєстру: {ex.Message}");
            }

            return string.Empty;
        }

        /// Перевіряє, чи існує підпис у реєстрі
        public static bool SignatureExists()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        return key.GetValue(SIGNATURE_VALUE) != null;
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
    }
}