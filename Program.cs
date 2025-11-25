using System.Threading.Tasks;

namespace Practice_7;

internal class Program
{
    static async Task Main()
    {
        // Здесь выбираем, какое задание запускать.
        // Остальные пока закомментированы, чтобы не мешали.

         //await Task1_HttpAverage.Run();
        // await Task2_HttpPlot.Run();
        // await Task3_Database.Run();
        // await Task4_ExpressionCompiler.Run();
        await Task5_Scenario.Run();   // ← сейчас запускаем задание 5
    }
}
