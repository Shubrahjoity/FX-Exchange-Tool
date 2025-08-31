namespace FXExchangeConsoleApp.Interface
{
    public interface IStatusCode
    {
        public bool TryGetStatusCode(int statusCode, out string? strStatus);
    }
}
