using FXExchangeConsoleApp.Interface;

namespace FXExchangeConsoleApp.Model
{
    public class StatusCode : IStatusCode
    {
        private readonly Dictionary<int, string> _statusCode = new()
        {
            { 2, "Exchange From Currency not Found"},
            { 3, "Exchange To Currency not Found"}
        };
        public bool TryGetStatusCode(int statusCode, out string? strStatus)
        {
            return _statusCode.TryGetValue(statusCode,out strStatus);
        }
    }
}
