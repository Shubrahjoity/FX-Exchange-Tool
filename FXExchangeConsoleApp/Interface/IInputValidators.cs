namespace FXExchangeConsoleApp.Interface
{
    public interface IInputValidators
    {
        public (bool, string, string, decimal) ValidateInput(string input);
    }
}
