using System.Text.Json;

namespace Part2.GLMS.Monolith.Services;

public class MonolithCurrencyRateProvider
{
    private readonly HttpClient _client;

    public MonolithCurrencyRateProvider(HttpClient client)
    {
        _client = client;
    }

    public async Task<decimal> GetUsdToZarRateAsync()
    {
        try
        {
            using var response = await _client.GetAsync("USD");
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            return json.RootElement.GetProperty("rates").GetProperty("ZAR").GetDecimal();
        }
        catch
        {
            return 18.50m;
        }
    }
}
