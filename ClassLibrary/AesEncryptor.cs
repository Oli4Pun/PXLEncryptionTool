using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ClassLibrary
{
    public class AesEncryptor
    {
        public static (byte[] key, byte[] iv) LoadKeyAndIVFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Key file not found.", filePath);
            }

            string[] lines = File.ReadAllLines(filePath);

            string base64Key = lines.FirstOrDefault(line => line.StartsWith("Key="))?.Substring(4);
            string base64IV = lines.FirstOrDefault(line => line.StartsWith("IV="))?.Substring(3);

            if (string.IsNullOrEmpty(base64Key) || string.IsNullOrEmpty(base64IV))
            {
                throw new FormatException("Key or IV not found in the file.");
            }

            byte[] key = Convert.FromBase64String(base64Key);
            byte[] iv = Convert.FromBase64String(base64IV);

            return (key, iv);
        }

        public static void EncryptPngFile(string filePath, string folderPath, string fileName, byte[] key, byte[] iv)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"PNG file not found.", filePath);

            byte[] fileBytes = File.ReadAllBytes(filePath);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(fileBytes, 0, fileBytes.Length);
                    cs.FlushFinalBlock();

                    byte[] encryptedBytes = ms.ToArray();
                    string outputPath = Path.Combine(folderPath, $"{fileName}.txt");

                    File.WriteAllBytes(outputPath, encryptedBytes);
                }
            }
        }

        public static void EncryptText(string input, string folderPath, string fileName, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(input);
                    }

                    byte[] encryptedBytes = ms.ToArray();
                    string outputPath = Path.Combine(folderPath, $"{fileName}.txt");

                    File.WriteAllBytes(outputPath, encryptedBytes);
                }
            }
        }
    }
}
