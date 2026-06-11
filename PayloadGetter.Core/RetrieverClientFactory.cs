using PayloadGetter.Core;


namespace PayloadGetter.Core;

public static class RetrieverClientFactory
{
    private static readonly HttpClient _httpClient = new();

    public static RetrieverClient<T> Create<T>(
        string url,
        Dictionary<string, string>? headers = null)
    {
        var client = new HttpClient();

        client.DefaultRequestHeaders.Add(
            "User-Agent", "PayloadGetter/1.0 (tb6408@gmail.com)");

        if (headers != null)
        {
            foreach (var header in headers)
                client.DefaultRequestHeaders.Add(header.Key, header.Value);
        }

        return new RetrieverClient<T>(client, url);
    }
}