using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ClassLibrary
{
    public class RsaEncryptor
    {
        public static string EncryptAESKey(string aesKeyData, string publicKeyXml)
        {
            try
            {
                using (RSA rsa = RSA.Create())
                {
                    rsa.FromXmlString(publicKeyXml);

                    byte[] dataToEncrypt = Encoding.UTF8.GetBytes(aesKeyData);

                    byte[] encryptedData = rsa.Encrypt(dataToEncrypt, RSAEncryptionPadding.OaepSHA256);

                    return Convert.ToBase64String(encryptedData);
                }
            }
            catch (CryptographicException ex)
            {
                throw new CryptographicException("Encryption failed. Verify your RSA public key.", ex);
            }
        }

        public static string DecryptAESKey(string encryptedBase64Data, string privateKeyXml)
        {
            try
            {
                using (RSA rsa = RSA.Create())
                {
                    rsa.FromXmlString(privateKeyXml);

                    byte[] dataToDecrypt = Convert.FromBase64String(encryptedBase64Data);

                    byte[] decryptedData = rsa.Decrypt(dataToDecrypt, RSAEncryptionPadding.OaepSHA256);

                    return Encoding.UTF8.GetString(decryptedData);
                }
            }
            catch (CryptographicException ex)
            {
                throw new CryptographicException("Decryption failed. Verify your RSA private key.", ex);
            }
        }

        public static void SaveEncryptedAESKey(string folderPath, string fileName, string encryptedData)
        {
            if (string.IsNullOrEmpty(folderPath))
                throw new ArgumentException("Folder path is required!", nameof(folderPath));
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is required!", nameof(fileName));

            string filePath = Path.Combine(folderPath, $"{fileName}.enc");
            File.WriteAllText(filePath, encryptedData);
        }

        public static string LoadEncryptedAESKey(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified encrypted AES key file was not found.", filePath);

            return File.ReadAllText(filePath);
        }

        public static void SaveDecryptedAESKey(string folderPath, string fileName, string keyData, string ivData)
        {
            if (string.IsNullOrEmpty(folderPath))
                throw new ArgumentException("Folder path is required!", nameof(folderPath));
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("File name is required!", nameof(fileName));

            string filePath = Path.Combine(folderPath, $"{fileName}_decrypted.txt");
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine($"Key={keyData}");
                writer.WriteLine($"IV={ivData}");
            }
        }
    }
}