using System.Net.Http;
using System.Text.Json;
using PayloadGetter.Core.Models;

namespace PayloadGetter.Core;

public class RetrieverClient<T> : IRetrieverClient<T>
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public RetrieverClient(HttpClient httpClient, string url)
    {
        _httpClient = httpClient;
        _url = url;
    }

    public async Task<RetrievedResult<T>> FetchAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(_url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<T>(
                stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                cancellationToken);

            return new RetrievedResult<T>
            {
                Success = true,
                Data = data,
                RetrievedAt = DateTime.UtcNow,
                TestMetadata = "test2"
            };
        }
        catch (Exception ex)
        {
            return new RetrievedResult<T>
            {
                Success = false,
                ErrorMessage = ex.Message,
                RetrievedAt = DateTime.UtcNow
            };
        }
    }
}