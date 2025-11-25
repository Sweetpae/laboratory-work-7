
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Practice_7;

internal static class Task5_Scenario
{
    private static readonly HttpClient client = new HttpClient();

    public static async Task Run()
    {
        Console.WriteLine("Задание 5: нагрузочный сценарий с разным уровнем параллелизма");
        Console.WriteLine();

        string url = "https://www.saucedemo.com/";

        // уровни параллельности: 1, 2, 4, 8, 16, 32
        int[] parallelLevels = { 1, 2, 4, 8, 16, 32 };

        var lines = new List<string> { "Parallelism;TotalMs;AvgPerRequestMs;TotalRequests" };

        foreach (int level in parallelLevels)
        {
            // например, на каждый уровень делаем 10 * P запросов
            int totalRequests = level * 10;

            // запускаем нагрузку и получаем общее время и фактическое число запросов
            var (totalTime, actualCount) = await RunLoadAsync(url, level, totalRequests);
            double avgPerReq = totalTime / (double)actualCount;

            Console.WriteLine(
                $"P={level}: запросов={actualCount}, " +
                $"общее время={totalTime} мс, среднее={avgPerReq:F2} мс");

            lines.Add($"{level};{totalTime};{avgPerReq:F2};{actualCount}");
        }

        // сохраняем результаты в CSV
        File.WriteAllLines("load_scenario.csv", lines);
        Console.WriteLine();
        Console.WriteLine("Результаты сохранены в load_scenario.csv");
        Console.WriteLine("Файл можно открыть в Excel и построить график:");
        Console.WriteLine("X — Parallelism, Y — TotalMs или AvgPerRequestMs.");
    }

    /// <summary>
    /// Запускает нагрузку с заданным уровнем параллелизма.
    /// Возвращает общее время и количество выполненных запросов.
    /// </summary>
    private static async Task<(long totalTime, int actualCount)> RunLoadAsync(
        string url,
        int parallelism,
        int totalRequests)
    {
        var sw = Stopwatch.StartNew();
        int done = 0;

        while (done < totalRequests)
        {
            int batchSize = Math.Min(parallelism, totalRequests - done);
            Task[] batch = new Task[batchSize];

            for (int i = 0; i < batchSize; i++)
                batch[i] = SendRequestAsync(url);

            await Task.WhenAll(batch);
            done += batchSize;
        }

        sw.Stop();
        return (sw.ElapsedMilliseconds, done);
    }

    private static async Task SendRequestAsync(string url)
    {
        try
        {
            using var response = await client.GetAsync(url);
            // тело можно не читать — нам важно только время ответа
        }
        catch
        {
            // ошибки запросов можно игнорировать для нагрузки
        }
    }
}
