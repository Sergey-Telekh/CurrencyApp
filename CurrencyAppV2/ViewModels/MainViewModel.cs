using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using CurrencyAppV2.Models;

namespace CurrencyAppV2.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public IReadOnlyList<string> Currencies => Converter.Rates.Keys.ToList();

    private string _fromCurrency = "EUR";
    public string FromCurrency
    {
        get => _fromCurrency;
        set
        {
            if (_fromCurrency != value)
            {
                _fromCurrency = value;
                OnPropertyChanged(nameof(FromCurrency));
            }
        }
    }

    private string _toCurrency = "USD";
    public string ToCurrency
    {
        get => _toCurrency;
        set
        {
            if (_toCurrency != value)
            {
                _toCurrency = value;
                OnPropertyChanged(nameof(ToCurrency));
            }
        }
    }

    private string _amountText = string.Empty;
    public string AmountText
    {
        get => _amountText;
        set
        {
            if (_amountText != value)
            {
                _amountText = value;
                OnPropertyChanged(nameof(AmountText));
            }
        }
    }

    private string _resultText = "0.00";
    public string ResultText
    {
        get => _resultText;
        set
        {
            if (_resultText != value)
            {
                _resultText = value;
                OnPropertyChanged(nameof(ResultText));
            }
        }
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
    }

    public ICommand ConvertCommand { get; }

    public MainViewModel()
    {
        ConvertCommand = new RelayCommand(Convert);
    }

    private void Convert()
    {
        ErrorMessage = string.Empty;

        if (!Converter.IsValidCurrency(FromCurrency))
        {
            ErrorMessage = "Выберите корректную исходную валюту.";
            return;
        }

        if (!Converter.IsValidCurrency(ToCurrency))
        {
            ErrorMessage = "Выберите корректную целевую валюту.";
            return;
        }

        if (string.IsNullOrWhiteSpace(AmountText))
        {
            ErrorMessage = "Введите сумму.";
            return;
        }

        var normalized = AmountText.Replace(',', '.');
        if (!decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            ErrorMessage = "Сумма должна быть положительным числом.";
            return;
        }

        var result = Converter.Convert(FromCurrency, ToCurrency, amount);

        ResultText = result.ToString("F2", CultureInfo.InvariantCulture);
    }
}