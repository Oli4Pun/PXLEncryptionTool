using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EncryptionTool
{
	public static class SelectieMappen
	{
		private static string _selectedMapAESKeyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AESKeys");
		private static string _selectedMapRSAKeyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RSAKeys");
		private static string _selectedMapCipherTextPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CipherTexts");

		public static string SelectedMapAESKeyPath
		{
			get
			{
				if (!Directory.Exists(_selectedMapAESKeyPath))
				{
					Directory.CreateDirectory(_selectedMapAESKeyPath);
				}
				return _selectedMapAESKeyPath;
			}
			set { _selectedMapAESKeyPath = value; }
		}

		public static string SelectedMapRSAKeyPath
		{
			get
			{
				if (!Directory.Exists(_selectedMapRSAKeyPath))
				{
					Directory.CreateDirectory(_selectedMapRSAKeyPath);
				}
				return _selectedMapRSAKeyPath;
			}
			set { _selectedMapRSAKeyPath = value; }
		}

		public static string SelectedMapCipherTextPath
		{
			get
			{
				if (!Directory.Exists(_selectedMapCipherTextPath))
				{
					Directory.CreateDirectory(_selectedMapCipherTextPath);
				}
				return _selectedMapCipherTextPath;
			}
			set { _selectedMapCipherTextPath = value; }
		}

		public static void SelectMapAESKey()
		{
			OpenFolderDialog ofd = new OpenFolderDialog();
			if (ofd.ShowDialog() == true)
			{
				SelectedMapAESKeyPath = ofd.FolderName;
			}
		}

		public static void SelectMapRSAKey()
		{
			OpenFolderDialog ofd = new OpenFolderDialog();
			if (ofd.ShowDialog() == true)
			{
				SelectedMapRSAKeyPath = ofd.FolderName;
			}
		}

		public static void SelectMapCipherText()
		{
			OpenFolderDialog ofd = new OpenFolderDialog();
			if (ofd.ShowDialog() == true)
			{
				SelectedMapCipherTextPath = ofd.FolderName;
			}
		}

		public static List<string> GetAvailableRSAPublicKeys()
		{
			var keys = new List<string>();
			if (Directory.Exists(SelectedMapRSAKeyPath))
			{
				var files = Directory.GetFiles(SelectedMapRSAKeyPath, "*_public.xml");
				foreach (var file in files)
				{
					keys.Add(file);
				}
			}
			return keys;
		}

		public static List<string> GetAvailableRSAPrivateKeys()
		{
			var keys = new List<string>();
			if (Directory.Exists(SelectedMapRSAKeyPath))
			{
				var files = Directory.GetFiles(SelectedMapRSAKeyPath, "*_private.xml");
				foreach (var file in files)
				{
					keys.Add(file);
				}
			}
			return keys;
		}

		public static List<string> GetAvailableAESKeys()
		{
			var keys = new List<string>();
			if (Directory.Exists(SelectedMapAESKeyPath))
			{
				var files = Directory.GetFiles(SelectedMapAESKeyPath, "*.txt")
					.Where(f => !f.EndsWith("_decrypted.txt"));

				foreach (var file in files)
				{
					keys.Add(file);
				}
			}
			return keys;
		}

		public static List<string> GetAvailableDecryptedAESKeys()
		{
			var keys = new List<string>();
			if (Directory.Exists(SelectedMapAESKeyPath))
			{
				var files = Directory.GetFiles(SelectedMapAESKeyPath, "*_decrypted.txt");
				foreach (var file in files)
				{
					keys.Add(file);
				}
			}
			return keys;
		}

		public static string SelectedSavePath { get; set; }

		public static void SelectSavePath()
		{
			OpenFolderDialog ofd = new OpenFolderDialog();

			if (ofd.ShowDialog() == true)
			{
				SelectedSavePath = ofd.FolderName;
			}
		}

		public static string SelectedPngFile { get; set; }
		public static string SelectedTextFile { get; set; }
		public static string SelectedEncryptedPngFile { get; private set; }
		public static string SelectedEncryptedTextFile { get; private set; }

		public static void SelectPngFile()
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "PNG files (*.png)|*.png";

			if (ofd.ShowDialog() == true)
			{
				SelectedPngFile = ofd.FileName;
			}
		}

		public static void SelectEncryptedPngFile()
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "TXT files (*.txt)|*.txt";

			if (ofd.ShowDialog() == true)
			{
				SelectedEncryptedPngFile = ofd.FileName;
			}
		}

		public static void SelectTextFile()
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "TXT files (*.txt)|*.txt";

			if (ofd.ShowDialog() == true)
			{
				SelectedTextFile = ofd.FileName;
			}
		}

		public static void SelectEncryptedTextFile()
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "TXT files (*.txt)|*.txt";

			if (ofd.ShowDialog() == true)
			{
				SelectedEncryptedTextFile = ofd.FileName;
			}
		}

        public static List<string> GetAvailableEncryptedAESKeys()
        {
            var keys = new List<string>();
            if (Directory.Exists(SelectedMapCipherTextPath))
            {
                var files = Directory.GetFiles(SelectedMapCipherTextPath, "*.enc");
                foreach (var file in files)
                {
                    keys.Add(file);
                }
            }
            return keys;
        }
    }
}
