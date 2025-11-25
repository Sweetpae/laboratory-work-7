using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace Practice_7;

internal static class Task1_HttpAverage
{
    private static readonly HttpClient client = new HttpClient();

    // Метод, который ты вызываешь из Program.cs
    public static async Task Run()
    {
        const int requestCount = 100;
        var stopwatch = Stopwatch.StartNew();

        Task[] tasks = new Task[requestCount];
        for (int i = 0; i < requestCount; i++)
        {
            tasks[i] = SendRequestAsync();
        }

        await Task.WhenAll(tasks);

        stopwatch.Stop();

        double avgMs = stopwatch.ElapsedMilliseconds / (double)requestCount;
        Console.WriteLine($"Всего запросов: {requestCount}");
        Console.WriteLine($"Общее время: {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"Среднее время выполнения одного запроса: {avgMs:F2} мс");
    }

    private static async Task SendRequestAsync()
    {
        try
        {
            HttpResponseMessage response = await client.GetAsync("https://www.saucedemo.com/");
            Console.WriteLine($"Код ответа: {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запроса: {ex.Message}");
        }
    }
}
