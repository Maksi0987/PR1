using CW1.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CW1.Services
{
    public class MiningService
    {
        private readonly HashingService _hashingService;
        public MiningService(HashingService hashingService)
        {
            _hashingService = hashingService;
        }

        public async Task<long?> MineBlockAsync(Block block, int difficulty, CancellationToken cancellationToken)
        {
            string target = new string('0', difficulty);
            int threads = Math.Max(1, Environment.ProcessorCount);
            Console.WriteLine($"Старт майнінгу на {threads} потоках");

            long found = -1;
            string foundHash = null;

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var tasks = new List<Task>();
            int stride = threads;

            for (int t = 0; t < threads; t++)
            {
                int ti = t;
                tasks.Add(Task.Run(() =>
                {
                    var local = new Block(block.Index, block.TimeStep, block.Author, block.Data, block.PreviousHash);
                    long nonce = ti;
                    string hash = string.Empty;

                    while (!cts.Token.IsCancellationRequested)
                    {
                        local.Nonce = (int)nonce;
                        hash = _hashingService.ComputeHash(local);

                        if (hash.StartsWith(target, StringComparison.Ordinal))
                        {
                            if (System.Threading.Interlocked.CompareExchange(ref found, nonce, -1) == -1)
                            {
                                foundHash = hash;
                                Console.WriteLine();
                                Console.WriteLine($"Потік {ti} знайшов блок Nonce: {nonce}");
                            }
                            cts.Cancel();
                            break;
                        }

                        nonce += stride;

                        if (nonce % 100000 == 0)
                        {
                            var part = hash.Length > 16 ? hash.Substring(0, 16) + "..." : hash;
                            Console.Write($"\rT{ti} {nonce:n0} {part}   ");
                        }
                    }
                }, cts.Token));
            }

            try
            {
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException) { }

            if (found != -1)
            {
                block.Nonce = (int)found;
                block.Hash = foundHash;
                return found;
            }

            Console.WriteLine("\nМайнінг перервано мережею.");
            return null;
        }
    }
}
