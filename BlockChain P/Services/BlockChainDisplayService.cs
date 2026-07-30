using BlockChain_P.Models;

namespace BlockChain_P.Services
{
    public class BlockChainDisplayService
    {
        public void ShowBlockChain(List<Block> chain)
        {
            for (int i = 0; i < chain.Count; i++)
            {
                Block block = chain[i];
                Console.WriteLine("Index: " + block.Index);
                Console.WriteLine("Timestamp: " + block.TimeStamp);
                Console.WriteLine("Hash: " + block.Hash);
                Console.WriteLine("Nonce: " + block.Nonce);
                Console.WriteLine("Previous Hash: " + block.PrevHash);
                Console.WriteLine("Difficulty: " + block.Difficulty);
                Console.WriteLine("Transactions:");

                for (int j = 0; j < block.Transactions.Count; j++)
                {
                    Transaction tx = block.Transactions[j];
                    Console.WriteLine("  " + tx.ToString());
                    if (tx.From != "System")
                    {
                        Console.WriteLine("  Signature: " + (tx.Signature.Length > 20 ? tx.Signature.Substring(0, 20) + "..." : tx.Signature));
                    }
                }

                Console.WriteLine("------------------------------");
            }
        }

        public void ShowValidationResult(bool isValid)
        {
            if (isValid)
            {
                Console.WriteLine("The blockchain is valid.");
            }
            else
            {
                Console.WriteLine("The blockchain is NOT valid.");
            }
        }
    }
}
