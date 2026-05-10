namespace GLMS.Api.Services;

public interface ICurrencyRateProvider
{
    Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);
}
