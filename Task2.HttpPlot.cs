using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ScottPlot;

namespace Practice_7;

internal static class Task2_HttpPlot
{
    private static readonly HttpClient client = new HttpClient();

    public static async Task Run()
    {
        Console.WriteLine("Задание 2: построение графика времени отклика");

        const int requestCount = 100;
        List<long> responseTimes = new List<long>();

        List<string> urls = Enumerable
            .Repeat("https://www.saucedemo.com/", requestCount)
            .ToList();

        var totalSw = Stopwatch.StartNew();

        await Task.WhenAll(urls.Select(async url =>
        {
            var sw = Stopwatch.StartNew();
            await SendRequestAsync(url);
            sw.Stop();

            lock (responseTimes)
            {
                responseTimes.Add(sw.ElapsedMilliseconds);
            }
        }));

        totalSw.Stop();

        Console.WriteLine($"Общее время выполнения: {totalSw.ElapsedMilliseconds} мс");

        // лог в файл
        File.WriteAllLines("log.txt", responseTimes.Select(t => t.ToString()));
        Console.WriteLine("Время отклика каждого запроса сохранено в log.txt");

        PlotGraph(responseTimes);
    }

    private static async Task SendRequestAsync(string url)
    {
        try
        {
            var response = await client.GetAsync(url);
            Console.WriteLine($"Response: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запроса: {ex.Message}");
        }
    }

    private static void PlotGraph(List<long> responseTimes)
    {
        // ScottPlot 4.x
        var plt = new ScottPlot.Plot(800, 600);

        double[] xs = Enumerable.Range(1, responseTimes.Count)
                                .Select(i => (double)i)
                                .ToArray();

        double[] ys = responseTimes.Select(t => (double)t).ToArray();

        plt.PlotScatter(xs, ys);
        plt.Title("График времени отклика запросов");
        plt.XLabel("Номер запроса");
        plt.YLabel("Время отклика (мс)");

        plt.SaveFig("response_time_plot.png");
        Console.WriteLine("График сохранён в response_time_plot.png");
    }
}
