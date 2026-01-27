using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;

public class CatalogRepository
{
    private readonly string _connectionString;

    public CatalogRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // VERSION A – intentionally inefficient
    public void LoadCatalog_VersionA()
    {
        Console.WriteLine("Running Version A (inefficient)...");

        int commandCount = 0;
        var stopwatch = Stopwatch.StartNew();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // 1) Load all Categories first
        var categories = new List<Category>();
        using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM dbo.Categories", conn))
        {
            commandCount++;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    CategoryId = reader.GetInt32(0),
                    CategoryName = reader.GetString(1)
                });
            }
        }

        foreach (var category in categories)
        {
            // 2) Load SubCategories for this Category into a list (reader closes BEFORE product queries)
            var subCategories = new List<SubCategory>();

            using (var subCmd = new SqlCommand(
                "SELECT SubCategoryId, SubCategoryName FROM dbo.SubCategories WHERE CategoryId = @CategoryId",
                conn))
            {
                subCmd.Parameters.Add("@CategoryId", System.Data.SqlDbType.Int).Value = category.CategoryId;
                commandCount++;

                using var subReader = subCmd.ExecuteReader();
                while (subReader.Read())
                {
                    subCategories.Add(new SubCategory
                    {
                        SubCategoryId = subReader.GetInt32(0),
                        SubCategoryName = subReader.GetString(1)
                    });
                }
            }

            foreach (var sub in subCategories)
            {
                // 3) Products per SubCategory (this is the inefficient loop query part)
                using var prodCmd = new SqlCommand(
                    "SELECT TOP 3 ProductName FROM dbo.Products WHERE SubCategoryId = @SubCategoryId ORDER BY ProductId",
                    conn);

                prodCmd.Parameters.Add("@SubCategoryId", System.Data.SqlDbType.Int).Value = sub.SubCategoryId;
                commandCount++;

                using var prodReader = prodCmd.ExecuteReader();
                int shown = 0;
                while (prodReader.Read())
                {
                    shown++;
                    // optional: print a couple names so you prove output structure
                    // Console.WriteLine($"   - {prodReader.GetString(0)}");
                }
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Version A Commands: {commandCount}");
        Console.WriteLine($"Version A Time: {stopwatch.ElapsedMilliseconds} ms");
    }
    // VERSION B – optimized
    public void LoadCatalog_VersionB()
    {
        Console.WriteLine("Running Version B (optimized)...");

        int commandCount = 0;
        var stopwatch = Stopwatch.StartNew();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        string sql = @"
            SELECT 
                c.CategoryName,
                sc.SubCategoryName,
                p.ProductName
            FROM Categories c
            JOIN SubCategories sc ON c.CategoryId = sc.CategoryId
            JOIN Products p ON sc.SubCategoryId = p.SubCategoryId
        ";

        using var cmd = new SqlCommand(sql, conn);
        commandCount++;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            // You don't even need to store the data for this lab
            // Reading it proves the hierarchy loads correctly
        }

        stopwatch.Stop();
        Console.WriteLine($"Version B Commands: {commandCount}");
        Console.WriteLine($"Version B Time: {stopwatch.ElapsedMilliseconds} ms");
    }
}