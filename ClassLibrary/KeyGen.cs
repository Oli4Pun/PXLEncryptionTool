using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class KeyGen
    {
        #region AES
        public static (string key, string iv) GenerateAESKeyAndIV()
        {
            using (Aes aes = Aes.Create())
            {
                aes.GenerateKey();
                aes.GenerateIV();

                string key = Convert.ToBase64String(aes.Key);
                string iv = Convert.ToBase64String(aes.IV);

                return (key, iv);
            }
        }

        public static void SaveAESToFile(string folderPath, string fileName, string key, string iv)
        {
            if (string.IsNullOrEmpty(folderPath))
                throw new ArgumentException("Folder path is required!", nameof(folderPath));

            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is required!", nameof(fileName));

            string filePath = Path.Combine(folderPath, $"{fileName}.txt");
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine($"Key={key}");
                writer.WriteLine($"IV={iv}");
            }
        }
        #endregion

        #region RSA
        public static (string publicKey, string privateKey) GenerateRSAKeyPair(int keySize = 2048)
        {
            using (RSA rsa = RSA.Create())
            {
                rsa.KeySize = keySize;

                string publicKeyXml = rsa.ToXmlString(false);
                string privateKeyXml = rsa.ToXmlString(true);

                return (publicKeyXml, privateKeyXml);
            }
        }

        public static void SaveRSAToFiles(string folderPath, string fileName, string publicKey, string privateKey)
        {
            if (string.IsNullOrEmpty(folderPath))
                throw new ArgumentException("Folder path is required!", nameof(folderPath));

            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is required!", nameof(fileName));

            string publicKeyPath = Path.Combine(folderPath, $"{fileName}_public.xml");
            string privateKeyPath = Path.Combine(folderPath, $"{fileName}_private.xml");

            File.WriteAllText(publicKeyPath, publicKey);
            File.WriteAllText(privateKeyPath, privateKey);
        }
        #endregion
    }
}
