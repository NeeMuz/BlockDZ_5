using BlockChain_P.Models;
using System.Text;

namespace BlockChain_P.Services
{
    public class HashingService
    {
        public string ComputeHash(Block block)
        {
            string txData = "";
            for (int i = 0; i < block.Transactions.Count; i++)
            {
                if (i > 0)
                {
                    txData += "|";
                }
                txData += block.Transactions[i].ToString();
            }

            string input = block.Index + block.TimeStamp.ToString("o") +
                           txData + block.PrevHash + block.Nonce + block.Difficulty;
            return ComputeHash(input);
        }

        public string ComputeHash(string input)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
