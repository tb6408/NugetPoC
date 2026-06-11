using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PayloadGetter.Core;
using Viewer.App.Models;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var url = config["Retriever:Url"]
    ?? throw new InvalidOperationException("Retriever:Url not configured");

var headers = config
    .GetSection("Retriever:Headers")
    .Get<Dictionary<string, string>>();

var client = RetrieverClientFactory.Create<Post>(url, headers);
var result = await client.FetchAsync();

Console.WriteLine($"Fetching from: {url}");
Console.WriteLine(new string('-', 60));

if (result.Success)
{
    Console.WriteLine("SUCCESS");
    Console.WriteLine($"Retrieved at: {result.RetrievedAt}");
    Console.WriteLine($"Test Metadata: {result.TestMetadata}");
    Console.WriteLine("\nResult:");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine(JsonSerializer.Serialize(
        result.Data,
        new JsonSerializerOptions { WriteIndented = true }));
}
else
{
    Console.WriteLine("FAILURE");
    Console.WriteLine($"Error: {result.ErrorMessage}");
}