using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace WebAppCore.Helpers
{
    public class EncryptionHelper
    {
       
        private static byte[] GetKey()
        {            
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            var base64Key = config["Encryption:Key"];
            if (string.IsNullOrEmpty(base64Key))
                throw new InvalidOperationException("Encryption key not found in configuration (Encryption:Key).");

            var key = Convert.FromBase64String(base64Key);
            if (key.Length != 32) 
                throw new InvalidOperationException("Encryption key must be 32 bytes (base64-encoded).");
            return key;
        }

        public static string Encrypt(string plainText)
        {
            if (plainText == null) return null;
            var key = GetKey();

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.GenerateIV();
                var iv = aes.IV;

                using (var encryptor = aes.CreateEncryptor(aes.Key, iv))
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs, Encoding.UTF8))
                    {
                        sw.Write(plainText);
                    }

                    var cipherBytes = ms.ToArray();
                                        
                    var result = new byte[iv.Length + cipherBytes.Length];
                    Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
                    Buffer.BlockCopy(cipherBytes, 0, result, iv.Length, cipherBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

        public static string Decrypt(string base64IvPlusCipher)
        {
            if (string.IsNullOrEmpty(base64IvPlusCipher)) return null;
            var key = GetKey();
            var allBytes = Convert.FromBase64String(base64IvPlusCipher);
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                var ivLength = aes.BlockSize / 8; 
                var iv = new byte[ivLength];
                Buffer.BlockCopy(allBytes, 0, iv, 0, ivLength);

                var cipher = new byte[allBytes.Length - ivLength];
                Buffer.BlockCopy(allBytes, ivLength, cipher, 0, cipher.Length);

                using (var decryptor = aes.CreateDecryptor(aes.Key, iv))
                using (var ms = new MemoryStream(cipher))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}
