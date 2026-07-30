using BlockChain_P.Models;

namespace BlockChain_P.Services
{
    public class TransactionService
    {
        public void Validate(Transaction tx)
        {
            if (tx.From == "System")
            {
                return;
            }

            if (string.IsNullOrEmpty(tx.SenderPublicKey) || string.IsNullOrEmpty(tx.Signature))
            {
                throw new Exception("Transaction rejected: missing signature or public key");
            }

            string addressFromKey = Wallet.MakeAddress(tx.SenderPublicKey);
            if (addressFromKey != tx.From)
            {
                throw new Exception("Critical error: Public key does not match sender address");
            }

            bool ok = Wallet.Verify(tx.GetDataToSign(), tx.Signature, tx.SenderPublicKey);
            if (ok == false)
            {
                throw new Exception("Transaction rejected: invalid signature (identity theft attack?)");
            }
        }

        public bool IsDuplicate(Transaction tx, List<Block> chain)
        {
            for (int i = 0; i < chain.Count; i++)
            {
                for (int j = 0; j < chain[i].Transactions.Count; j++)
                {
                    if (chain[i].Transactions[j].Id == tx.Id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool IsDuplicateInMempool(Transaction tx, List<Transaction> mempool)
        {
            for (int i = 0; i < mempool.Count; i++)
            {
                if (mempool[i].Id == tx.Id)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
