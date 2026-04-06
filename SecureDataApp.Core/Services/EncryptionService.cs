using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SecureDataApp.Core.Services
{
    public class EncryptionService
    {
        // In a real app, this key would be derived from the user's password
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("KSA_NESPAK_SECURE_KEY_2026_AES25"); // 32 chars = 256 bits
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456"); // 16 chars

        public static void EncryptFile(string inputFile, string outputFile)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (FileStream fsOutput = new FileStream(outputFile, FileMode.Create))
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                using (CryptoStream cs = new CryptoStream(fsOutput, encryptor, CryptoStreamMode.Write))
                using (FileStream fsInput = new FileStream(inputFile, FileMode.Open))
                {
                    fsInput.CopyTo(cs);
                }
            }
        }
    }
}