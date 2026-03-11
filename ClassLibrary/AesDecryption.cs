using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
        public static class AesDecryption
        {
        public static string TextHashing { get; set; }

        public static string ImgHashing { get; set; }

        public static async void DecryptText(byte[] key, byte[] iv, string pathTextFile, string savePath, string fileName)
            {
            string fullOutputPath;
                    using (FileStream fileStream = new(pathTextFile, FileMode.Open))
                    {
                        using (Aes aes = Aes.Create())
                        {
                            using (CryptoStream cryptoStream = new(
                               fileStream,
                               aes.CreateDecryptor(key, iv),
                               CryptoStreamMode.Read))
                            {
                                using (StreamReader decryptReader = new(cryptoStream))
                                {
                                    string decryptedMessage = await decryptReader.ReadToEndAsync();
                                    fullOutputPath = Path.Combine(savePath, $"{fileName}.txt");
                                    await File.WriteAllTextAsync(fullOutputPath, decryptedMessage);
                                }
                            }
                        }
                    }

            TextHashing = HashIntegrity.HashDocument(fullOutputPath);
          
            }

        public static async Task DecryptImageAsync(byte[] key, byte[] iv, string encryptedImagePath, string savePath, string fileName)
        {
            string fullOutputPath;
            using (FileStream fileStream = new(encryptedImagePath, FileMode.Open))
            using (Aes aes = Aes.Create())
            using (CryptoStream cryptoStream = new(fileStream, aes.CreateDecryptor(key, iv), CryptoStreamMode.Read))
            using (MemoryStream memoryStream = new())
            {
                await cryptoStream.CopyToAsync(memoryStream); 
                byte[] decryptedBytes = memoryStream.ToArray();

                fullOutputPath = Path.Combine(savePath, $"{fileName}.png");
                await File.WriteAllBytesAsync(fullOutputPath, decryptedBytes); 
            }

            ImgHashing = HashIntegrity.HashDocument(fullOutputPath);

        }
    }
}
