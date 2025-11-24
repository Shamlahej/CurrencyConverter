using System;
using System.Net.Http;
using Avalonia.Controls;
using System.Text.Json;
using Avalonia.Interactivity;

namespace CurrencyConverterGUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        convertCurrency();

    }

    async void convertCurrency()
    {
        var client = new HttpClient();
        string json =
            await client.GetStringAsync("https://api.frankfurter.dev/v1/latest?base=DKK");
        var dkk_in_eur = JsonDocument.Parse(json).RootElement.GetProperty("rates").GetProperty("EUR").GetDouble();
        

        var dkk_amount = Convert.ToDouble(DkkAmountTextBox.Text);
        var eur_amount = dkk_amount * dkk_in_eur;

        EurAmountTextBox.Text = Convert.ToString(eur_amount);
    }
    
    private void DkkAmountTextBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        convertCurrency(); 
    }
}