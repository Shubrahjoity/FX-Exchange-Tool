using FXExchangeConsoleApp.Interface;
using System.Globalization;

namespace FXExchangeConsoleApp.Logic
{
    public class ProcessData : IProcessData
    {
        private readonly ICurrencyExchanger _currencyExchanger;
        private readonly IInputValidators _inputValidators;
        private readonly IStatusCode _statusCode;
        public ProcessData(ICurrencyExchanger currencyExchanger,IInputValidators inputValidators,IStatusCode statusCode) 
        { 
            _currencyExchanger = currencyExchanger;
            _inputValidators = inputValidators; 
            _statusCode = statusCode;
        }
        public void Run()
        {
            Console.WriteLine("FX Exchange Console Tool Application");
            Console.WriteLine("Usage: Exchange [CurrencyPair] [Amount to Exchange]\nEUR/DKK 7,4394, would denote that 1 EUR can be exchange with 7,4394 DKK.");
            Console.WriteLine("Type 'exit' to quit.");
            while (true)
            {
                Console.Write("\nEnter request: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;
                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;
                if(input.ToUpper().Contains("EXCHANGE"))
                {
                    var validatedInput = _inputValidators.ValidateInput(input.Trim());
                    if (validatedInput.Item1)
                    {
                        string? FromCurrency = validatedInput.Item2.ToString().ToUpper().Trim();
                        string? ToCurrency = validatedInput.Item3.ToString().ToUpper().Trim();
                        decimal amount = validatedInput.Item4;
                        var culture = new CultureInfo("de-DE");
                        if (FromCurrency.Equals(ToCurrency, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"{amount.ToString("F4", culture)} {FromCurrency.ToUpper()} = {amount.ToString("F4", culture)} {ToCurrency.ToUpper()}");
                            continue;
                        }
                        var result = _currencyExchanger.GetValue(FromCurrency, ToCurrency, amount);
                        decimal ExchangedValueFromResult = result.Item1;
                        int statuscode = result.Item2;
                        string? StatusDetails = string.Empty;
                        if (statuscode == 0)
                        {
                            Console.WriteLine($"{amount.ToString("F4", culture)} {FromCurrency.ToUpper()} = {result.Item1.ToString("F4", culture)} {ToCurrency.ToUpper()}");
                            continue;
                        }
                        if (_statusCode.TryGetStatusCode(statuscode, out StatusDetails))
                        {
                            Console.WriteLine("Error found: " + StatusDetails);
                        }
                        continue;
                    }
                }    
                
            }
        }
    }
}
