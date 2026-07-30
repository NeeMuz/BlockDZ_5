using BlockChain_P.Models;
using BlockChain_P.Services;

BlockChainService blockchain = new BlockChainService();
BlockChainDisplayService display = new BlockChainDisplayService();

Wallet alice = new Wallet();
Wallet bob = new Wallet();

Console.WriteLine("Alice address: " + alice.Address);
Console.WriteLine("Bob (hacker) address: " + bob.Address);
Console.WriteLine();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1. Normal tx (Alice -> Bob)");
    Console.WriteLine("2. Attack Level 1 (identity theft)");
    Console.WriteLine("3. Attack Level 2 (spoofing / key swap)");
    Console.WriteLine("4. Mine pending transactions");
    Console.WriteLine("5. Show blockchain");
    Console.WriteLine("6. Validate blockchain");
    Console.WriteLine("0. Exit");
    Console.Write("Select: ");

    string select = Console.ReadLine();

    if (select == "1")
    {
        try
        {
            blockchain.CreateAndAddTransaction(alice, bob.Address, 100);
            Console.WriteLine("OK: normal transaction created");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
    else if (select == "2")
    {

        Console.WriteLine("--- Level 1: Identity theft attack ---");
        Console.WriteLine("Hacker tries to send money FROM Alice address...");
        Console.WriteLine("but signs with Bob private key");

        try
        {
            Transaction fakeTx = new Transaction(alice.Address, bob.Address, 500);
            fakeTx.SenderPublicKey = bob.PublicKey;
            fakeTx.Signature = bob.Sign(fakeTx.GetDataToSign());

            blockchain.AddTransaction(fakeTx);
            Console.WriteLine("ERROR: attack was NOT blocked!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Attack FAILED (good): " + ex.Message);
            Console.WriteLine("Level 1: identity theft attack blocked!");
        }
    }
    else if (select == "3")
    {

        Console.WriteLine("--- Level 2: Spoofing attack ---");
        Console.WriteLine("From = Alice address");
        Console.WriteLine("SenderPublicKey = Bob public key");
        Console.WriteLine("Signature = Bob signature");

        try
        {
            Transaction spoofTx = new Transaction(alice.Address, bob.Address, 999);
            spoofTx.SenderPublicKey = bob.PublicKey;
            spoofTx.Signature = bob.Sign(spoofTx.GetDataToSign());

            blockchain.AddTransaction(spoofTx);
            Console.WriteLine("ERROR: spoofing was NOT blocked!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Spoofing blocked: " + ex.Message);
            Console.WriteLine("Level 2: key spoofing protection worked!");
        }
    }
    else if (select == "4")
    {
        blockchain.MinePendingTransactions();
    }
    else if (select == "5")
    {
        display.ShowBlockChain(blockchain.Chain);
    }
    else if (select == "6")
    {
        display.ShowValidationResult(blockchain.IsValid());
    }
    else if (select == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid selection");
    }
}
