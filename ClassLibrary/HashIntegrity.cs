using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class HashIntegrity
    {
        /// <summary>
        /// Compares the SHA256 hashes of two files.
        /// </summary>
        /// <param name="filePath1">Filepath of the first file. Preferably the encrypted file.</param>
        /// <param name="filePath2">Filepath of the second file. Preferably the decrypted file.</param>
        /// <returns>Returns true if file hashes are equal, false if they are not equal. Returns hashes for both files.</returns>
        /// <exception cref="FileNotFoundException"></exception>
        public static (bool, string? hash1, string? hash2) CompareFileHashes(string filePath1, string filePath2)
        {
            if (!File.Exists(filePath1))
                throw new FileNotFoundException($"File not found: {filePath1}");
            if (!File.Exists(filePath2))
                throw new FileNotFoundException($"File not found: {filePath2}");

            using (var sha256 = SHA256.Create())
            {
                byte[] hash1 = sha256.ComputeHash(File.ReadAllBytes(filePath1));
                byte[] hash2 = sha256.ComputeHash(File.ReadAllBytes(filePath2));

                return (hash1.SequenceEqual(hash2), Convert.ToBase64String(hash1), Convert.ToBase64String(hash2));
            }
        }

        /// <summary>
        /// Generates a SHA256 hash for the input string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns>Returns the SHA256 hash for the input string.</returns>
        /// <exception cref="ArgumentException"></exception>
        public static string GetInputHash(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new ArgumentException("Input cannot be null or empty.", nameof(input));

            using (var sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(File.ReadAllBytes(input));
                return Convert.ToBase64String(hash);
            }
        }



        public static string HashDocument(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Bestand niet gevonden.", filePath);

            using (var sha256 = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                var hashBytes = sha256.ComputeHash(stream);
                return BytesToHexString(hashBytes);
            }
        }

        private static string BytesToHexString(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (var b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }


    }
}
