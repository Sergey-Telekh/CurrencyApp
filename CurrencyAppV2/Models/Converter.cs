using System.Collections.Generic;

namespace CurrencyAppV2.Models;

public static class Converter
{
    public static readonly Dictionary<string, decimal> Rates = new()
    {
        ["EUR"] = 1m,
        ["USD"] = 1.1m,
        ["GBP"] = 0.9m,
        ["JPY"] = 160m,
        ["CNY"] = 8m,
        ["CHF"] = 1m,
        ["CAD"] = 1.5m,
        ["AUD"] = 1.6m,
        ["PLN"] = 4.3m,
        ["SEK"] = 11m,
        ["TRY"] = 35m,
        ["RUB"] = 100m
    };

    public static bool IsValidCurrency(string? code)
    {
        return !string.IsNullOrWhiteSpace(code) && Rates.ContainsKey(code);
    }

    public static decimal Convert(string from, string to, decimal amount)
    {
        var amountInEur = amount / Rates[from];
        return amountInEur * Rates[to];
    }
}