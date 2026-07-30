using System.Security.Cryptography;
using System.Text;

namespace BlockChain_P.Models
{
    public class Wallet
    {
        public string Address { get; set; }
        public string PublicKey { get; set; }

        private RSA rsa;

        public Wallet()
        {
            rsa = RSA.Create(2048);

            byte[] pubBytes = rsa.ExportSubjectPublicKeyInfo();
            PublicKey = Convert.ToBase64String(pubBytes);

            Address = MakeAddress(PublicKey);
        }

        public static string MakeAddress(string publicKey)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(publicKey);
                byte[] hash = sha.ComputeHash(bytes);
                string hex = BitConverter.ToString(hash).Replace("-", "").ToLower();
                return hex.Substring(0, 40);
            }
        }

        public string Sign(string data)
        {
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);
            byte[] signature = rsa.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return Convert.ToBase64String(signature);
        }

        public static bool Verify(string data, string signatureBase64, string publicKeyBase64)
        {
            try
            {
                using (RSA rsaCheck = RSA.Create())
                {
                    byte[] pubBytes = Convert.FromBase64String(publicKeyBase64);
                    rsaCheck.ImportSubjectPublicKeyInfo(pubBytes, out _);

                    byte[] dataBytes = Encoding.UTF8.GetBytes(data);
                    byte[] signature = Convert.FromBase64String(signatureBase64);

                    return rsaCheck.VerifyData(dataBytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
