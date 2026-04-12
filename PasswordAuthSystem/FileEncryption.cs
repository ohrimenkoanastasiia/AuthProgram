using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace PasswordAuthSystem
{
    public static class FileEncryption
    {
        private const int KEY_SIZE = 256;
        private const int SALT_SIZE = 32;
        private const int IV_SIZE = 16;
        private const string REGISTRY_PATH = @"HKEY_CURRENT_USER\Software\PasswordAuthSystem";
        private const string REGISTRY_KEY_NAME = "AdminPassphrase";

        // --- РОБОТА З РЕЄСТРОМ ---

        public static void SavePassphraseToRegistry(string passphrase)
        {
            Registry.SetValue(REGISTRY_PATH, REGISTRY_KEY_NAME, passphrase);
        }

        public static string GetPassphraseFromRegistry()
        {
            return (string)Registry.GetValue(REGISTRY_PATH, REGISTRY_KEY_NAME, null);
        }

        // --- ОСНОВНІ МЕТОДИ ---

        public static void EncryptFile(string inputFile, string outputFile, string password)
        {
            byte[] salt = GenerateRandomBytes(SALT_SIZE);
            byte[] key = DeriveKey(password, salt);
            byte[] iv = GenerateRandomBytes(IV_SIZE);

            byte[] plainData = File.ReadAllBytes(inputFile);

            using (Aes aes = Aes.Create())
            {
                aes.KeySize = KEY_SIZE;
                aes.Mode = CipherMode.CBC; // Режим зчеплення блоків
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] encryptedData = encryptor.TransformFinalBlock(plainData, 0, plainData.Length);

                    using (FileStream fs = new FileStream(outputFile, FileMode.Create))
                    {
                        fs.Write(salt, 0, salt.Length);
                        fs.Write(iv, 0, iv.Length);
                        fs.Write(encryptedData, 0, encryptedData.Length);
                    }
                }
            }
        }

        public static void DecryptFile(string inputFile, string outputFile, string password)
        {
            byte[] fileData = File.ReadAllBytes(inputFile);

            byte[] salt = new byte[SALT_SIZE];
            byte[] iv = new byte[IV_SIZE];
            Array.Copy(fileData, 0, salt, 0, SALT_SIZE);
            Array.Copy(fileData, SALT_SIZE, iv, 0, IV_SIZE);

            int dataLen = fileData.Length - SALT_SIZE - IV_SIZE;
            byte[] encryptedData = new byte[dataLen];
            Array.Copy(fileData, SALT_SIZE + IV_SIZE, encryptedData, 0, dataLen);

            byte[] key = DeriveKey(password, salt);

            using (Aes aes = Aes.Create())
            {
                aes.KeySize = KEY_SIZE;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedData = decryptor.TransformFinalBlock(encryptedData, 0, encryptedData.Length);
                    File.WriteAllBytes(outputFile, decryptedData);
                }
            }
        }

        private static byte[] DeriveKey(string password, byte[] salt)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] combined = new byte[passwordBytes.Length + salt.Length];
            Buffer.BlockCopy(passwordBytes, 0, combined, 0, passwordBytes.Length);
            Buffer.BlockCopy(salt, 0, combined, passwordBytes.Length, salt.Length);

            using (var md4 = new MD4())
            {
                byte[] h1 = md4.ComputeHash(combined);
                byte[] h2 = md4.ComputeHash(h1); // Double hash to get 32 bytes for AES-256

                byte[] key = new byte[32];
                Buffer.BlockCopy(h1, 0, key, 0, 16);
                Buffer.BlockCopy(h2, 0, key, 16, 16);
                return key;
            }
        }

        private static byte[] GenerateRandomBytes(int size)
        {
            byte[] data = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }
            return data;
        }
    }

    // --- КОРЕКТНА РЕАЛІЗАЦІЯ MD4 ---
    public class MD4 : HashAlgorithm
    {
        private uint[] _state = new uint[4];
        private byte[] _buffer = new byte[64];
        private long _count;

        public MD4() { Initialize(); }

        public override void Initialize()
        {
            _state[0] = 0x67452301; _state[1] = 0xefcdab89;
            _state[2] = 0x98badcfe; _state[3] = 0x10325476;
            _count = 0;
        }

        protected override void HashCore(byte[] array, int ibStart, int cbSize)
        {
            while (cbSize > 0)
            {
                int bufferFill = (int)(_count % 64);
                int copySize = Math.Min(cbSize, 64 - bufferFill);
                Buffer.BlockCopy(array, ibStart, _buffer, bufferFill, copySize);
                _count += copySize; cbSize -= copySize; ibStart += copySize;
                if (_count % 64 == 0) Transform(_buffer);
            }
        }

        protected override byte[] HashFinal()
        {
            long bitCount = _count * 8;
            HashCore(new byte[] { 0x80 }, 0, 1);
            while (_count % 64 != 56) HashCore(new byte[] { 0x00 }, 0, 1);
            HashCore(BitConverter.GetBytes(bitCount), 0, 8);
            byte[] res = new byte[16];
            for (int i = 0; i < 4; i++) Buffer.BlockCopy(BitConverter.GetBytes(_state[i]), 0, res, i * 4, 4);
            return res;
        }

        private void Transform(byte[] block)
        {
            uint[] x = new uint[16];
            for (int i = 0; i < 16; i++) x[i] = BitConverter.ToUInt32(block, i * 4);
            uint a = _state[0], b = _state[1], c = _state[2], d = _state[3];

            // Round 1
            foreach (int i in new[] { 0, 4, 8, 12 })
            {
                a = Rot(a + ((b & c) | (~b & d)) + x[i], 3);
                d = Rot(d + ((a & b) | (~a & c)) + x[i + 1], 7);
                c = Rot(c + ((d & a) | (~d & b)) + x[i + 2], 11);
                b = Rot(b + ((c & d) | (~c & a)) + x[i + 3], 19);
            }
            // Round 2
            foreach (int i in new[] { 0, 1, 2, 3 })
            {
                a = Rot(a + ((b & c) | (b & d) | (c & d)) + x[i] + 0x5a827999, 3);
                d = Rot(d + ((a & b) | (a & c) | (b & c)) + x[i + 4] + 0x5a827999, 5);
                c = Rot(c + ((d & a) | (d & b) | (a & b)) + x[i + 8] + 0x5a827999, 9);
                b = Rot(b + ((c & d) | (c & a) | (d & a)) + x[i + 12] + 0x5a827999, 13);
            }
            // Round 3
            foreach (int i in new[] { 0, 2, 1, 3 })
            {
                a = Rot(a + (b ^ c ^ d) + x[i] + 0x6ed9eba1, 3);
                d = Rot(d + (a ^ b ^ c) + x[i + 8] + 0x6ed9eba1, 9);
                c = Rot(c + (d ^ a ^ b) + x[i + 4] + 0x6ed9eba1, 11);
                b = Rot(b + (c ^ d ^ a) + x[i + 12] + 0x6ed9eba1, 15);
            }
            _state[0] += a; _state[1] += b; _state[2] += c; _state[3] += d;
        }
        private uint Rot(uint val, int n) => (val << n) | (val >> (32 - n));
    }
}