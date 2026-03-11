using ClassLibrary;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EncryptionTool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string selectedPublicKeyPath;
        private string selectedPrivateKeyPath;
        private string selectedAESKeyPath;
        private string selectedEncryptedAESKeyPath;

        public MainWindow()
        {
            InitializeComponent();
            LoadAvailableKeys();
        }

        private void LoadAvailableKeys()
        {
            comboPublicKeys.ItemsSource = SelectieMappen.GetAvailableRSAPublicKeys();
            comboPrivateKeys.ItemsSource = SelectieMappen.GetAvailableRSAPrivateKeys();
            comboAESKeysForEncryption.ItemsSource = SelectieMappen.GetAvailableAESKeys();
            comboEncryptedAESKeys.ItemsSource = SelectieMappen.GetAvailableEncryptedAESKeys();
        }

        private void selectMapForAESKeyButton_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectMapAESKey();
            LoadAvailableKeys();
        }

        private void selectMapForRSAKeyButton_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectMapRSAKey();
            LoadAvailableKeys();
        }

        private void selectMapForCipherTextButton_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectMapCipherText();
            LoadAvailableKeys();
        }

        private void generateAESKey_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var (key, iv) = KeyGen.GenerateAESKeyAndIV();
                KeyGen.SaveAESToFile(SelectieMappen.SelectedMapAESKeyPath, nameKeyTextBox.Text, key, iv);
                MessageBox.Show($"Key succesvol opgeslagen in {SelectieMappen.SelectedMapAESKeyPath} als {nameKeyTextBox.Text}.txt",
                                "Succes",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                LoadAvailableKeys();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Input error: {ex.Message}",
                                "Input error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                                "Unexpected error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void generateRSAKey_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var (publicKey, privateKey) = KeyGen.GenerateRSAKeyPair();
                KeyGen.SaveRSAToFiles(SelectieMappen.SelectedMapRSAKeyPath, nameKeyTextBox.Text, publicKey, privateKey);
                MessageBox.Show($"Key succesvol opgeslagen in {SelectieMappen.SelectedMapRSAKeyPath} als {nameKeyTextBox.Text}.xml",
                                "Succes",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                LoadAvailableKeys();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Input error: {ex.Message}",
                                "Input error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                                "Unexpected error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void comboPublicKeys_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedKey = comboPublicKeys.SelectedItem as string;
            if (selectedKey != null)
            {
                selectedPublicKeyPath = selectedKey;
            }
        }

        private void comboPrivateKeys_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedKey = comboPrivateKeys.SelectedItem as string;
            if (selectedKey != null)
            {
                selectedPrivateKeyPath = selectedKey;
            }
        }

        private void comboAESKeysForEncryption_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedKey = comboAESKeysForEncryption.SelectedItem as string;
            if (selectedKey != null)
            {
                selectedAESKeyPath = selectedKey;
            }
        }

        private void comboEncryptedAESKeys_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedKey = comboEncryptedAESKeys.SelectedItem as string;
            if (selectedKey != null)
            {
                selectedEncryptedAESKeyPath = selectedKey;
            }
        }

        private void encryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedPublicKeyPath))
                {
                    MessageBox.Show("Selecteer eerst een RSA public key.", "Waarschuwing", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(selectedAESKeyPath))
                {
                    MessageBox.Show("Selecteer eerst een AES key om te encrypteren.", "Waarschuwing", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string aesKeyContent = File.ReadAllText(selectedAESKeyPath);

                string publicKeyXml = File.ReadAllText(selectedPublicKeyPath);

                string encryptedData = RsaEncryptor.EncryptAESKey(aesKeyContent, publicKeyXml);

                string fileName = System.IO.Path.GetFileNameWithoutExtension(selectedAESKeyPath);

                RsaEncryptor.SaveEncryptedAESKey(SelectieMappen.SelectedMapCipherTextPath, fileName, encryptedData);

                MessageBox.Show($"AES key is succesvol geëncrypteerd en opgeslagen als {fileName}.enc in {SelectieMappen.SelectedMapCipherTextPath}",
                                "Encryptie Succesvol",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                LoadAvailableKeys();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij encryptie: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void decryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedPrivateKeyPath))
                {
                    MessageBox.Show("Selecteer eerst een RSA private key.", "Waarschuwing", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(selectedEncryptedAESKeyPath))
                {
                    MessageBox.Show("Selecteer eerst een geëncrypteerde AES key om te decrypteren.", "Waarschuwing", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string encryptedData = RsaEncryptor.LoadEncryptedAESKey(selectedEncryptedAESKeyPath);

                string privateKeyXml = File.ReadAllText(selectedPrivateKeyPath);

                string decryptedData = RsaEncryptor.DecryptAESKey(encryptedData, privateKeyXml);

                string key = null;
                string iv = null;

                using (StringReader reader = new StringReader(decryptedData))
                {
                    string keyLine = reader.ReadLine();
                    string ivLine = reader.ReadLine();

                    if (keyLine != null && keyLine.StartsWith("Key="))
                    {
                        key = keyLine.Substring(4);
                    }

                    if (ivLine != null && ivLine.StartsWith("IV="))
                    {
                        iv = ivLine.Substring(3);
                    }
                }

                if (key == null || iv == null)
                {
                    MessageBox.Show("Geëncrypteerde data heeft een ongeldig formaat.", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string fileName = System.IO.Path.GetFileNameWithoutExtension(selectedEncryptedAESKeyPath);

                RsaEncryptor.SaveDecryptedAESKey(SelectieMappen.SelectedMapAESKeyPath, fileName, key, iv);

                MessageBox.Show($"AES key is succesvol gedecrypteerd en opgeslagen als {fileName}_decrypted.txt in {SelectieMappen.SelectedMapAESKeyPath}",
                                "Decryptie Succesvol",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                LoadAvailableKeys();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij decryptie: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void encryptAESBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedKey = aesKeysListBox.SelectedItem as string;
                if (string.IsNullOrEmpty(selectedKey))
                {
                    MessageBox.Show("Selecteer een AES-sleutel om te versleutelen.",
                                    "Geen sleutel geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string fullPath = System.IO.Path.Combine(SelectieMappen.SelectedMapAESKeyPath, $"{selectedKey}.txt");
                var (key, iv) = AesEncryptor.LoadKeyAndIVFromFile(fullPath);

                string selectedSaveFolder = SelectieMappen.SelectedSavePath;
                if (string.IsNullOrEmpty(selectedSaveFolder) || !Directory.Exists(selectedSaveFolder))
                {
                    MessageBox.Show("Selecteer een map om de versleutelde bestanden op te slaan.",
                                    "Map niet geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string selectedFile = SelectieMappen.SelectedPngFile;
                if (string.IsNullOrEmpty(selectedFile) || !File.Exists(selectedFile))
                {
                    MessageBox.Show("Selecteer een PNG-bestand om te versleutelen.",
                                    "Bestand niet geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string fileName = saveFileNameTextBox.Text;
                if (string.IsNullOrEmpty(fileName))
                {
                    MessageBox.Show("Voer een bestandsnaam in voor het versleutelde bestand.",
                                    "Geen bestandsnaam opgegeven",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                AesEncryptor.EncryptPngFile(selectedFile, selectedSaveFolder, fileName, key, iv);
                MessageBox.Show($"Bestand succesvol versleuteld en opgeslagen in {selectedSaveFolder} als {fileName}.aes",
                                "Succes",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het versleutelen: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
        }

        private void encryptTextAESBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string input = textToEncryptTextBox.Text;
                if (string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Voer tekst in om te versleutelen.",
                                    "Geen tekst ingevoerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                }

                string selectedKey = aesKeysListBox.SelectedItem as string;
                if (string.IsNullOrEmpty(selectedKey))
                {
                    MessageBox.Show("Selecteer een AES-sleutel om te versleutelen.",
                                    "Geen sleutel geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string fullPath = System.IO.Path.Combine(SelectieMappen.SelectedMapAESKeyPath, $"{selectedKey}.txt");
                var (key, iv) = AesEncryptor.LoadKeyAndIVFromFile(fullPath);

                string selectedSaveFolder = SelectieMappen.SelectedSavePath;
                if (string.IsNullOrEmpty(selectedSaveFolder) || !Directory.Exists(selectedSaveFolder))
                {
                    MessageBox.Show("Selecteer een map om de versleutelde bestanden op te slaan.",
                                    "Map niet geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }
                string fileName = saveFileNameTextBox.Text;
                if (string.IsNullOrEmpty(fileName))
                {
                    MessageBox.Show("Voer een bestandsnaam in voor het versleutelde bestand.",
                                    "Geen bestandsnaam opgegeven",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                AesEncryptor.EncryptText(input, selectedSaveFolder, fileName, key, iv);
                MessageBox.Show($"Tekst succesvol versleuteld en opgeslagen in {selectedSaveFolder} als {fileName}.aes",
                                "Succes",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het versleutelen: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
        }


        private void selectAESKeyFolderBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectMapAESKey();
        }

        private void loadAESKeysBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadAESFiles();
        }

        private void LoadAESFiles()
        {
            string folderPath = SelectieMappen.SelectedMapAESKeyPath;

            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                MessageBox.Show("Selecteer een map om de AES-sleutels te laden.",
                                "Map niet geselecteerd",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                var keys = Directory.GetFiles(folderPath, "*.txt")
                    .Select(System.IO.Path.GetFileNameWithoutExtension)
                    .ToList();

                aesKeysListBox.ItemsSource = keys;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het laden van AES-sleutels: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
        }

        private void selectFileToEncryptAESBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectPngFile();
        }

        private void selectCipherTextFolder_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectSavePath();
        }


        private void selectAESKeyFolderBtnDecryptie_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectMapAESKey();
        }

        private void loadAESKeysBtnDecryptie_Click(object sender, RoutedEventArgs e)
        {
            LoadAESFilesDecryption();
        }

        private void LoadAESFilesDecryption()
        {
            string folderPath = SelectieMappen.SelectedMapAESKeyPath;

            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                MessageBox.Show("Selecteer een map om de AES-sleutels te laden.",
                                "Map niet geselecteerd",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                var keys = Directory.GetFiles(folderPath, "*.txt")
                    .Select(System.IO.Path.GetFileNameWithoutExtension)
                    .ToList();

                aesKeysListBoxDecryptie.ItemsSource = keys;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het laden van AES-sleutels: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
        }

        private void selectCipherTextFolderDecryptie_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectSavePath();
        }

        private void selecttextFileToDecryptieAESBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectEncryptedTextFile();
        }

        private void selectFileToDecryptieAESBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectEncryptedPngFile();
        }

        private void decryptieTextAESBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedKey = aesKeysListBoxDecryptie.SelectedItem as string;
                if (string.IsNullOrEmpty(selectedKey))
                {
                    MessageBox.Show("Selecteer een AES-sleutel om te ontsleutelen.",
                                    "Geen sleutel geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string fullPath = System.IO.Path.Combine(SelectieMappen.SelectedMapAESKeyPath, $"{selectedKey}.txt");
                var (key, iv) = AesEncryptor.LoadKeyAndIVFromFile(fullPath);
                string fileName = saveFileNameTextBoxDecryptie.Text;
                string savePath = SelectieMappen.SelectedSavePath;
                string pathTextFile = SelectieMappen.SelectedEncryptedTextFile;

                AesDecryption.DecryptText(key, iv, pathTextFile, savePath, fileName);

                MessageBox.Show($"Tekst succesvol gedecrypteerd en opgeslagen in {savePath} als {fileName}.txt", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het ontsleutelen: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            textDecryptHash.Text = AesDecryption.TextHashing;

        }

        private async void DecryptieAESBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedKey = aesKeysListBoxDecryptie.SelectedItem as string;
                if (string.IsNullOrEmpty(selectedKey))
                {
                    MessageBox.Show("Selecteer een AES-sleutel om te ontsleutelen.",
                                    "Geen sleutel geselecteerd",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                string fullPath = System.IO.Path.Combine(SelectieMappen.SelectedMapAESKeyPath, $"{selectedKey}.txt");
                var (key, iv) = AesEncryptor.LoadKeyAndIVFromFile(fullPath);
                string fileName = saveFileNameTextBoxDecryptie.Text;
                string savePath = SelectieMappen.SelectedSavePath;
                string pathTextFile = SelectieMappen.SelectedEncryptedPngFile;

                await AesDecryption.DecryptImageAsync(key, iv, pathTextFile, savePath, fileName);

                MessageBox.Show($"Tekst succesvol gedecrypteerd en opgeslagen in {savePath} als {fileName}.png", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het ontsleutelen: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            imgDecryptHash.Text = AesDecryption.ImgHashing;

        }

        private void file1SelectBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectEncryptedTextFile();
            file1PathTextBox.Text = SelectieMappen.SelectedEncryptedTextFile;
        }

        private void file2SelectBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectieMappen.SelectTextFile();
            file2PathTextBox.Text = SelectieMappen.SelectedTextFile;
        }

        private void compareHashBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var (areEqual, hash1, hash2) = HashIntegrity.CompareFileHashes(SelectieMappen.SelectedEncryptedTextFile, SelectieMappen.SelectedTextFile);

                hash1TextBox.Text = hash1;
                hash2TextBox.Text = hash2;

                if (areEqual)
                {
                    hashComparisonResultTextBlock.Text = "De hashes zijn gelijk.";
                    hashComparisonResultTextBlock.Foreground = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    hashComparisonResultTextBlock.Text = "De hashes zijn niet gelijk.";
                    hashComparisonResultTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"Bestand niet gevonden: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fout bij het vergelijken van hashes: {ex.Message}",
                             "Fout",
                             MessageBoxButton.OK,
                             MessageBoxImage.Error);
            }
        }
    }
}