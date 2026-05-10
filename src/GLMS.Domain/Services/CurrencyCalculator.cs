namespace GLMS.Domain.Services;

public interface ICurrencyCalculator
{
    decimal ConvertUsdToZar(decimal usdAmount, decimal usdToZarRate);
}

/// <summary>
/// Pure business logic used by MVC, API and tests.
/// </summary>
public class CurrencyCalculator : ICurrencyCalculator
{
    public decimal ConvertUsdToZar(decimal usdAmount, decimal usdToZarRate)
    {
        if (usdAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usdAmount), "USD amount must be greater than zero.");
        }

        if (usdToZarRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usdToZarRate), "Exchange rate must be greater than zero.");
        }

        return Math.Round(usdAmount * usdToZarRate, 2, MidpointRounding.AwayFromZero);
    }
}
