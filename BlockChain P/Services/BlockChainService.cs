using BlockChain_P.Models;

namespace BlockChain_P.Services
{
    public class BlockChainService
    {
        public List<Block> Chain { get; set; }
        public List<Transaction> Mempool { get; set; }

        private HashingService hashingService;
        private MiningService miningService;
        private TransactionService transactionService;

        public int Difficulty { get; set; } = 1;

        public BlockChainService()
        {
            hashingService = new HashingService();
            miningService = new MiningService(hashingService);
            transactionService = new TransactionService();
            Chain = new List<Block>();
            Mempool = new List<Transaction>();
            CreateGenesisBlock();
        }

        private void CreateGenesisBlock()
        {
            List<Transaction> genesisTx = new List<Transaction>();
            genesisTx.Add(new Transaction("System", "Genesis", 0));
            Block genesisBlock = new Block(0, DateTime.Now, genesisTx, "0");
            miningService.MineBlock(genesisBlock, Difficulty);
            Chain.Add(genesisBlock);
        }

        public void CreateAndAddTransaction(Wallet sender, string toAddress, double amount)
        {
            Transaction tx = new Transaction(sender.Address, toAddress, amount);
            tx.SenderPublicKey = sender.PublicKey;
            tx.Signature = sender.Sign(tx.GetDataToSign());
            AddTransaction(tx);
        }

        public void AddTransaction(Transaction tx)
        {
            transactionService.Validate(tx);

            if (transactionService.IsDuplicate(tx, Chain) ||
                transactionService.IsDuplicateInMempool(tx, Mempool))
            {
                throw new Exception("Duplicate transaction");
            }

            Mempool.Add(tx);
            Console.WriteLine("Transaction added to mempool: " + tx.ToString());
        }

        public void MinePendingTransactions()
        {
            if (Mempool.Count == 0)
            {
                Console.WriteLine("Mempool is empty");
                return;
            }

            int nextIndex = Chain[Chain.Count - 1].Index + 1;

            List<Transaction> toMine = new List<Transaction>();
            int count = Mempool.Count;
            if (count > 3)
            {
                count = 3;
            }
            for (int i = 0; i < count; i++)
            {
                toMine.Add(Mempool[i]);
            }

            Block prevBlock = Chain[Chain.Count - 1];
            Block newBlock = new Block(nextIndex, DateTime.Now, toMine, prevBlock.Hash);
            newBlock.Difficulty = Difficulty;
            miningService.MineBlock(newBlock, Difficulty);
            Chain.Add(newBlock);

            for (int i = 0; i < toMine.Count; i++)
            {
                Mempool.Remove(toMine[i]);
            }

            Console.WriteLine("Mined block " + nextIndex + " with " + toMine.Count + " tx");
        }

        public bool IsValid()
        {
            for (int i = 1; i < Chain.Count; i++)
            {
                Block currentBlock = Chain[i];
                Block prevBlock = Chain[i - 1];

                if (currentBlock.Hash != hashingService.ComputeHash(currentBlock))
                {
                    return false;
                }

                if (currentBlock.PrevHash != prevBlock.Hash)
                {
                    return false;
                }

                if (currentBlock.Hash.StartsWith(new string('0', currentBlock.Difficulty)) == false)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
