namespace FXExchangeConsoleApp.Interface
{
    public interface ICurrencyExchanger
    {
        public (decimal, int) GetValue(string fromCurrency, string toCurrency, decimal amount);

    }
}
