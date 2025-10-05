namespace Async_Prodigy
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ProcessData("file1");
            ProcessData("file2");
            ProcessData("file3");

            await ProcessDataAsync("file4");
            await ProcessDataAsync("file5");
            await ProcessDataAsync("file6");

            // Или так

            var file4 = ProcessDataAsync("file4");
            var file5 = ProcessDataAsync("file5");
            var file6 = ProcessDataAsync("file6");
            
            await file4;
            await file5;
            await file6;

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
