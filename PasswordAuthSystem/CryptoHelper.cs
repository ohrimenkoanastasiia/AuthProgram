using System;
using System.Security.Cryptography;

namespace PasswordAuthSystem
{
    public static class CryptoHelper
    {
        private const int KEY_SIZE = 2048;

        /// <summary>
        /// Генерує пару ключів RSA
        /// </summary>
        public static (string publicKey, string privateKey) GenerateKeyPair()
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(KEY_SIZE))
            {
                try
                {
                    string publicKey = rsa.ToXmlString(false);  // Тільки публічний
                    string privateKey = rsa.ToXmlString(true);   // Публічний + приватний
                    return (publicKey, privateKey);
                }
                finally
                {
                    rsa.PersistKeyInCsp = false;
                }
            }
        }

        /// <summary>
        /// Підписує дані приватним ключем
        /// </summary>
        public static byte[] SignData(byte[] data, string privateKey)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(KEY_SIZE))
            {
                try
                {
                    rsa.FromXmlString(privateKey);
                    return rsa.SignData(data, CryptoConfig.MapNameToOID("SHA256"));
                }
                finally
                {
                    rsa.PersistKeyInCsp = false;
                }
            }
        }

        /// <summary>
        /// Перевіряє підпис за допомогою публічного ключа
        /// </summary>
        public static bool VerifySignature(byte[] data, byte[] signature, string publicKey)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(KEY_SIZE))
                {
                    try
                    {
                        rsa.FromXmlString(publicKey);
                        return rsa.VerifyData(data, CryptoConfig.MapNameToOID("SHA256"), signature);
                    }
                    finally
                    {
                        rsa.PersistKeyInCsp = false;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Конвертує byte[] в Base64 рядок
        /// </summary>
        public static string ToBase64(byte[] data)
        {
            return Convert.ToBase64String(data);
        }

        /// <summary>
        /// Конвертує Base64 рядок в byte[]
        /// </summary>
        public static byte[] FromBase64(string base64)
        {
            return Convert.FromBase64String(base64);
        }
    }
}