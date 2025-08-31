namespace FXExchangeConsoleApp.Interface
{
    public interface IExRateProvider
    {
        public bool TryGetRate(string iso, out decimal rate);
    }
}
