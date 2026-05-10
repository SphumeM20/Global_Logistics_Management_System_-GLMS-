using System.Text.Json;

namespace GLMS.Api.Services;

public class ExchangeRateApiCurrencyRateProvider : ICurrencyRateProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExchangeRateApiCurrencyRateProvider> _logger;

    public ExchangeRateApiCurrencyRateProvider(HttpClient httpClient, ILogger<ExchangeRateApiCurrencyRateProvider> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync("USD", cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (document.RootElement.TryGetProperty("rates", out var rates) && rates.TryGetProperty("ZAR", out var zarRate))
            {
                return zarRate.GetDecimal();
            }

            throw new InvalidOperationException("The currency API response did not contain a ZAR rate.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not retrieve live USD/ZAR rate. Falling back to configured demo rate.");
            return 18.50m;
        }
    }
}
