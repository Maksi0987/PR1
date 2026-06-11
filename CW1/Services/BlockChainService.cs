using CW1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CW1.Services
{
    public class BlockChainService
    {
        public List<Block> Chain { get; set; }
        private readonly HashingService _hashingService;
        private readonly MiningService _miningService;
        public int Difficulty { get; private set; }
        public BlockChainService()
        {
            Chain = new List<Block>();
            _hashingService = new HashingService();
            _miningService = new MiningService(_hashingService);
            Difficulty = 7;
        }
        private void CreateGenesisBlock()
        {
            Block genesisBlock = new Block(0, DateTime.UtcNow, "Genesis Author", "Genesis Block", "0");
            genesisBlock.Hash = _hashingService.ComputeHash(genesisBlock);
            Chain.Add(genesisBlock);
        }

        public async Task AddBlockAsync(string data, CancellationToken cancellationToken = default)
        {
            if (Chain.Count == 0) CreateGenesisBlock();
            Block prev = Chain.Last();
            Block nb = new Block(prev.Index + 1, DateTime.UtcNow, "Author " + Chain.Count, data, prev.Hash);

            var res = await _miningService.MineBlockAsync(nb, Difficulty, cancellationToken);

            if (res.HasValue) Chain.Add(nb);
        }

        public Block FindBlockByHash(string targetHash)
        {
            return Chain.FirstOrDefault(b => b.Hash == targetHash);
        }
        public bool IsValid()
        {
            for (int i = 1; i < Chain.Count; i++)
            {
                Block cur = Chain[i];
                Block prev = Chain[i - 1];
                if (cur.Hash != _hashingService.ComputeHash(cur) || cur.PreviousHash != prev.Hash)
                {
                    return false;
                }
            }
            return true;
        }
        public void CompareHashes(string hash1, string hash2)
        {
            int same = 0;
            for (int i = 0; i < hash1.Length; i++)
            {
                if (hash1[i] == hash2[i]) same++;
            }

            Console.WriteLine($"Hash 1: {hash1}");
            Console.WriteLine($"Hash 2: {hash2}");
            Console.WriteLine($"Match: {same} of {hash1.Length} ({(double)same / hash1.Length * 100:F2}%)");
        }
        public Block GetLuckiestBlock()
        {
            foreach (Block b in Chain)
            {
                var first = b.Hash[0];
                var rep = 0;
                for (int i = 1; i <= 4; i++)
                {
                    if (first == b.Hash[i]) rep++;
                    else break;
                }

                if (rep >= 3) return b;
            }
            return null;
        }
    }
}
