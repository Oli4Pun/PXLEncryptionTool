## Over het project
EncryptionTool is een applicatie ontwikkeld in **C# en .NET** waarmee bestanden veilig versleuteld en ontsleuteld kunnen worden.  
De applicatie maakt gebruik van verschillende cryptografische technieken zoals **AES, RSA en hashing** om de integriteit en veiligheid van data te garanderen.

De tool laat gebruikers toe om mappen te selecteren en bestanden automatisch te beveiligen via encryptie.

## Technologieën

Dit project is ontwikkeld met:

- **C#**
- **.NET**
- **WPF**
- **Cryptography libraries**

## Projectstructuur

De applicatie bevat verschillende klassen die elk een specifieke cryptografische taak uitvoeren:

- **AesEncryptor.cs**  
  Bevat de logica voor het versleutelen van bestanden met het AES-algoritme.

- **AesDecryption.cs**  
  Verantwoordelijk voor het ontsleutelen van bestanden die met AES versleuteld zijn.

- **RsaEncryptor.cs**  
  Bevat functionaliteit voor RSA encryptie.

- **KeyGen.cs**  
  Genereert cryptografische sleutels voor encryptie.

- **HashIntegrity.cs**  
  Controleert de integriteit van bestanden door middel van hashing.

- **SelectieMappen.cs**  
  Laat gebruikers mappen selecteren die verwerkt moeten worden.

- **MainWindow.xaml**  
  De hoofdinterface van de applicatie.

## Doel van het project

Dit project werd ontwikkeld om ervaring op te doen met:

- Cryptografie in .NET
- Bestandsbeveiliging
- Implementatie van AES en RSA encryptie
- Hashing en data-integriteit
- WPF applicatieontwikkeling
