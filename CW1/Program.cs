using CW1.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

var blockChain = new BlockChainService();
var displayService = new BlockChainDisplayService();

while (true)
{
    Console.WriteLine("1. Add Block");
    Console.WriteLine("2. List Blocks");
    Console.WriteLine("3. Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
        {
            Console.WriteLine("Enter block data:");
            var data = Console.ReadLine();

            using var cts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                var rnd = new Random();
                int delay = rnd.Next(500, 4500);
                await Task.Delay(delay);
                Console.WriteLine($"\n[Network] Зовнішній вузол знайшов блок за {delay} ms");
                cts.Cancel();
            });

            blockChain.AddBlockAsync(data, cts.Token).GetAwaiter().GetResult();

            var last = blockChain.Chain.Count > 0 ? blockChain.Chain[^1] : null;
            if (last != null && last.Data == data)
                Console.WriteLine("Блок додано!");
            else
                Console.WriteLine("Блок не додано, мережа знайшла блок швидше.");
            break;
        }

        case "2":
            displayService.PrintBlockChain(blockChain.Chain);
            break;

        case "3":
            Console.WriteLine("Exit");
            return;

        default:
            Console.WriteLine("Невірно");
            break;
    }
}