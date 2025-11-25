
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Practice_7;

internal static class Task3_Database
{
    // строка подключения — подправь, если у тебя другое имя сервера/БД
    private const string ConnectionString =
        @"Server=localhost\MSSQLLocalDB;Database=Cloth;Trusted_Connection=True;";

    public static async Task Run()
    {
        Console.WriteLine("Нагрузочное тестирование БД Cloth (Dapper)");
        Console.WriteLine();

        // 1) Вставка 100 записей
        var swInsert = Stopwatch.StartNew();
        await InsertTestDataAsync();
        swInsert.Stop();
        Console.WriteLine($"Вставка 100 записей заняла: {swInsert.ElapsedMilliseconds} мс");

        // 2) Выборка всех записей
        var swSelect = Stopwatch.StartNew();
        List<ClothItem> items = await RetrieveDataAsync();
        swSelect.Stop();
        Console.WriteLine($"Выборка {items.Count} записей заняла: {swSelect.ElapsedMilliseconds} мс");
        Console.WriteLine();

        // 3) Вывод нескольких строк для проверки
        Console.WriteLine("Примеры выбранных записей:");
        foreach (var item in items.Take(5))
        {
            Console.WriteLine(
                $"Артикул: {item.Артикул}, " +
                $"Наименование: {item.Наименование}, " +
                $"Ширина: {item.Ширина}, " +
                $"Длина: {item.Длина}, " +
                $"Комментарий: {item.Комментарий}");
        }
    }

    private static async Task InsertTestDataAsync()
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();

        var items = Enumerable.Range(1, 100)
            .Select(i => new ClothItem
            {
                Артикул = $"ART{i:000}",
                Наименование = $"Ткань {i}",
                Ширина = 100 + i,
                Длина = 200 + i,
                Изображение = "image.jpg",
                Комментарий = "Тестовая запись"
            })
            .ToList();

        const string insertSql = @"
INSERT INTO [dbo].[Изделие$]
    (Артикул, Наименование, Ширина, Длина, Изображение, Комментарий)
VALUES
    (@Артикул, @Наименование, @Ширина, @Длина, @Изображение, @Комментарий);";

        await connection.ExecuteAsync(insertSql, items);
    }

    private static async Task<List<ClothItem>> RetrieveDataAsync()
    {
        using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();

        const string selectSql = @"
SELECT Артикул, Наименование, Ширина, Длина, Изображение, Комментарий
FROM [dbo].[Изделие$];";

        var items = await connection.QueryAsync<ClothItem>(selectSql);
        return items.AsList();
    }
}

public class ClothItem
{
    public string Артикул { get; set; } = "";
    public string Наименование { get; set; } = "";
    public int Ширина { get; set; }
    public int Длина { get; set; }
    public string Изображение { get; set; } = "";
    public string Комментарий { get; set; } = "";
}
