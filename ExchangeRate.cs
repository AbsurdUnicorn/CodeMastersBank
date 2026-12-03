namespace CodeMastersBank;


public class ExchangeRate
{
    // Store exchange rates
    private Dictionary<string, decimal> rates;

    // When rates were last updated
    public DateTime LastUpdated { get; private set; }

    // Constructor
    public ExchangeRate()
    {
        rates = new Dictionary<string, decimal>
        {
            { "SEK", 1m }
        };

        LastUpdated = DateTime.Now;
    }

    // Update an exchange rate
    public void UpdateRate(string currency, decimal rate)
    {
        currency = currency.ToUpper().Trim();

        if (rate <= 0)
        {
            throw new ArgumentException("Exchange rate must be greater than zero.");
        }

        if (currency == "SEK")
        {
            throw new ArgumentException("SEK is the base currency.");
        }

        rates[currency] = rate;

        LastUpdated = DateTime.Now;
    }

    // Convert an amount between two currencies
    public decimal Convert(decimal amount, string from, string to)
    {
        from = from.ToUpper().Trim();
        to = to.ToUpper().Trim();

        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative.");
        }

        if (!rates.ContainsKey(from) || !rates.ContainsKey(to))
        {
            throw new ArgumentException("Unknown currency.");
        }

        decimal convertedAmount = amount / rates[from] * rates[to];

        return Math.Round(convertedAmount, 2);
    }
}

