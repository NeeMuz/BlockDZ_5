using System.Security.Cryptography;
using System.Text;

namespace BlockChain_P.Models
{
    public class Transaction
    {
        public string Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public double Amount { get; set; }

        public string SenderPublicKey { get; set; } = "";
        public string Signature { get; set; } = "";

        public Transaction(string from, string to, double amount)
        {
            From = from;
            To = to;
            Amount = amount;
            Timestamp = DateTime.Now;
            Id = GenerateId();
        }

        private string GenerateId()
        {
            string data = From + To + Amount + Timestamp;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public string GetDataToSign()
        {
            return From + To + Amount.ToString() + Timestamp.ToString("o");
        }

        public override string ToString()
        {
            return From + " -> " + To + ": " + Amount + " Coin";
        }
    }
}
