namespace BlockChain_P.Models
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime TimeStamp { get; set; }
        public List<Transaction> Transactions { get; set; }
        public string Hash { get; set; } = "";
        public string PrevHash { get; set; }
        public int Nonce { get; set; }
        public double MiningDuration { get; set; }
        public int Difficulty { get; set; }

        public Block(int index, DateTime timeStamp, List<Transaction> transactions, string prevHash)
        {
            Index = index;
            TimeStamp = timeStamp;
            Transactions = transactions;
            PrevHash = prevHash;
        }
    }
}
