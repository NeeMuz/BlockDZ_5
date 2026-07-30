using BlockChain_P.Models;
using System.Diagnostics;

namespace BlockChain_P.Services
{
    public class MiningService
    {
        private HashingService hashingService;

        public MiningService(HashingService hashingService)
        {
            this.hashingService = hashingService;
        }

        public long MineBlock(Block block, int difficulty)
        {
            string target = new string('0', difficulty);
            block.Difficulty = difficulty;
            block.Nonce = 0;
            block.Hash = "";

            Stopwatch timer = Stopwatch.StartNew();

            while (block.Hash.StartsWith(target) == false)
            {
                block.Nonce++;
                block.Hash = hashingService.ComputeHash(block);
            }

            timer.Stop();
            block.MiningDuration = timer.ElapsedMilliseconds;
            Console.WriteLine("Mined in " + block.MiningDuration + " ms");
            return block.Nonce;
        }
    }
}
