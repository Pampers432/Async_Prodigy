using System.Diagnostics;

namespace Async_Prodigy
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var timerSync = Stopwatch.StartNew();

            ProcessData("file1");
            ProcessData("file2");
            ProcessData("file3");

            timerSync.Stop();
            Console.WriteLine($"Синхронная обработка заняла: {timerSync.Elapsed.TotalSeconds} секунд\n");

            var timerAsync = Stopwatch.StartNew();

            var file4 = ProcessDataAsync("file4");
            var file5 = ProcessDataAsync("file5");
            var file6 = ProcessDataAsync("file6");

            await Task.WhenAll(file4, file5, file6);

            timerAsync.Stop();
            Console.WriteLine($"Асинхронная обработка заняла: {timerAsync.Elapsed.TotalSeconds} секунд");
        }

        static void ProcessData(string dataName)
        {
            Console.WriteLine($"Начинаю работу с {dataName}");
            Thread.Sleep(3000);
            Console.WriteLine($"Обработка {dataName} завершена за 3 секунды");
        }

        static async Task ProcessDataAsync(string dataName)
        {
            Console.WriteLine($"Начинаю работу с {dataName}");
            await Task.Delay(3000);
            Console.WriteLine($"Обработка {dataName} завершена за 3 секунды");
        }
    }
}
