namespace CodeMastersBank;

using System;
using System.Collections.Generic;

public class ExchangeRate
{
    // Stores exchange rates in a dictionary. The currancies is just an example and can be modified as needed.
    private Dictionary<string, decimal> rates = new Dictionary<string, decimal>
    {
        { "SEK", 1.0m },
        { "EUR", 0.092m },
        { "USD", 0.108m },
        { "GBP", 0.108m }
    };

    // Property to track the last time the exchange rates were updated
    public DateTime LastUpdated { get; private set; }


    // Constructor
    public ExchangeRate()
    {
        LastUpdated = DateTime.Now;
    }


    // Updates an exchange rate
    public void UpdateRate(string currency, decimal rate)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty.");

            // ArgumentException is thrown if the provided currency string is null,
            // empty, or consists only of whitespace characters.
            // This ensures that a valid currency code is provided for updating the exchange rate.
        }

        if (rate <= 0)
        {
            throw new ArgumentException("Exchange rate must be greater than zero.");
        }

        currency = currency.ToUpper();

        // SEK is the base currency and must always be 1
        if (currency == "SEK")
        {
            throw new ArgumentException("SEK är basvalutan och kan inte ändras.");
        }

        rates[currency] = rate;

        LastUpdated = DateTime.Now;
    }


    // Gets the exchange rate for a specific currency
    public decimal GetRate(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty.");
        }

        currency = currency.ToUpper();

        if (!rates.ContainsKey(currency))
        {
            throw new KeyNotFoundException(
                $"Currency {currency} was not found.");
        }

        return rates[currency];
    }


    // Converts an amount from one currency to another
    public decimal Convert(decimal amount, string from, string to)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative.");
        }

        decimal fromRate = GetRate(from);
        decimal toRate = GetRate(to);

        decimal convertedAmount = amount * (toRate / fromRate);

        // Round the converted amount to 2 decimal places, using MidpointRounding.AwayFromZero
        return Math.Round(convertedAmount, 2, MidpointRounding.AwayFromZero);
    }
    
    public bool HasRate(string? currency)
    {
        return !string.IsNullOrWhiteSpace(currency) && rates.ContainsKey(currency.ToUpper());
    }
}
