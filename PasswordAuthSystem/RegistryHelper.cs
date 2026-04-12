using Microsoft.Win32;
using System;

namespace PasswordAuthSystem
{
    public static class RegistryHelper
    {
        private const string REGISTRY_PATH = @"Software\Okhrimenko";
        private const string SIGNATURE_VALUE = "Signature";
        private const string PUBLIC_KEY_VALUE = "PublicKey";
        private const string PASSWORD_PHRASE_VALUE = "CocaCola";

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

    /// <summary>
/// Зберігає парольну фразу у реєстр (зашифровану)
/// </summary>
public static void SavePasswordPhrase(string passwordPhrase)
        {
            try
            {
                // Шифруємо парольну фразу через DPAPI (Data Protection API)
                byte[] plainBytes = System.Text.Encoding.UTF8.GetBytes(passwordPhrase);
                byte[] encryptedBytes = System.Security.Cryptography.ProtectedData.Protect(
                    plainBytes,
                    null,
                    System.Security.Cryptography.DataProtectionScope.CurrentUser);

                string encryptedBase64 = Convert.ToBase64String(encryptedBytes);

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        key.SetValue(PASSWORD_PHRASE_VALUE, encryptedBase64);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка запису парольної фрази: {ex.Message}");
            }
        }

        /// <summary>
        /// Зчитує парольну фразу з реєстру
        /// </summary>
        public static string LoadPasswordPhrase()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REGISTRY_PATH))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(PASSWORD_PHRASE_VALUE);
                        if (value != null)
                        {
                            string encryptedBase64 = value.ToString();
                            byte[] encryptedBytes = Convert.FromBase64String(encryptedBase64);
                            byte[] plainBytes = System.Security.Cryptography.ProtectedData.Unprotect(
                                encryptedBytes,
                                null,
                                System.Security.Cryptography.DataProtectionScope.CurrentUser);

                            return System.Text.Encoding.UTF8.GetString(plainBytes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка читання парольної фрази: {ex.Message}");
            }

            return string.Empty;
        }
    }
}