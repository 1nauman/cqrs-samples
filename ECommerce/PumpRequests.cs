#!/usr/local/share/dotnet/dotnet run
#nullable enable

using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

if (args.Length == 0 || !int.TryParse(args[0], out int count))
{
    Console.WriteLine("Usage: dotnet run LoadTest.cs -- <numberOfRequests>");
    return;
}

Console.WriteLine($"Sending {count} requests...");

var http = new HttpClient();
var rnd = new Random();

// Setup JSON options using a resolver to allow serialization
var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = false,
    TypeInfoResolver = new DefaultJsonTypeInfoResolver()
};

// Some sample product ids you can tweak
var productIds = new[]
{
    Guid.Parse("a1111111-1111-1111-1111-111111111111"),
    Guid.Parse("b1111111-1111-1111-1111-111111111111"),
    Guid.Parse("c1111111-1111-1111-1111-111111111111"),
    Guid.Parse("d1111111-1111-1111-1111-111111111111"),
    Guid.Parse("e1111111-1111-1111-1111-111111111111"),
    Guid.Parse("f1111111-1111-1111-1111-111111111111")
};

for (int i = 0; i < count; i++)
{
    var order = new OrderRequest
    {
        CustomerId = Guid.NewGuid(), // random customer
        Items = Enumerable.Range(1, rnd.Next(1, 6)) // 1–3 items
            .Select(_ => new OrderItem
            {
                ProductId = productIds[rnd.Next(productIds.Length)],
                Quantity = rnd.Next(1, 10),
                UnitPrice = Math.Round(rnd.NextDouble() * 500 + 50, 2) // 50–550
            })
            .ToList()
    };

    // Manual JSON serialization (reflection-free, file-based app safe)
    var json = JsonSerializer.Serialize(order, jsonOptions);
    var content = new StringContent(json, Encoding.UTF8, "application/json");
    
    try
    {
        var response = await http.PostAsync("http://localhost:5001/api/orders", content);

        Console.WriteLine($"[{i + 1}/{count}] Status: {(int)response.StatusCode}");

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Error: {err}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Request {i + 1} failed: {ex.Message}");
    }
}

Console.WriteLine("Done.");


// Data models
public class OrderRequest
{
    public Guid CustomerId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public double UnitPrice { get; set; }
}