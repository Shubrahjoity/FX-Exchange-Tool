using FXExchangeConsoleApp.Interface;

namespace FXExchangeConsoleApp.Model
{
    public class ExRateProvider :IExRateProvider
    {
        private readonly Dictionary<string, decimal> _givenrate= new()
        {
            { "EUR", 743.94m },
            { "USD", 663.11m },
            { "GBP", 852.85m },
            { "SEK", 76.10m },
            { "NOK", 78.40m },
            { "CHF", 683.58m },
            { "JPY", 5.9740m },
            { "DKK", 100m }
        };
        public bool TryGetRate(string iso, out decimal rate)
        {
            return _givenrate.TryGetValue(iso.ToUpper(), out rate);
        }
    }
}
