using FXExchangeConsoleApp.Interface;

namespace FXExchangeConsoleApp.Logic
{
    public class CurrencyExchanger : ICurrencyExchanger
    {
        private readonly IExRateProvider _exRateProvider;
        public CurrencyExchanger(IExRateProvider exRateProvider)
        {
            _exRateProvider = exRateProvider;
        }
        public (decimal,int) GetValue(string fromCurrency, string toCurrency, decimal amount)
        {
            
            if(!_exRateProvider.TryGetRate(fromCurrency,out decimal fromCurrencyRate))
            {
                return (0,2);
            }
            if(!_exRateProvider.TryGetRate(toCurrency, out decimal toCurrencyRate))
            {
                return (0,3);
            }
            decimal amountInDKK = amount * (fromCurrencyRate / 100m);
            decimal converted = amountInDKK / (toCurrencyRate / 100m);

            return (Math.Round(converted, 4),0);
        }
    }
}
