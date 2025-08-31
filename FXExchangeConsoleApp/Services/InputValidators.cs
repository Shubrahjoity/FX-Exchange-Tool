using FXExchangeConsoleApp.Interface;
using System.Globalization;

namespace FXExchangeConsoleApp.Services
{
    public class InputValidators :IInputValidators
    {
        public (bool,string,string,decimal) ValidateInput(string input)
        {
            try
            {
                var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 3)
                {
                    Console.WriteLine("Format is Invalid. Use: Exchange EUR/DKK 7,4394");
                    return (false,string.Empty, string.Empty, 0.0m);
                }
                if (!parts[0].ToString().ToUpper().Equals("EXCHANGE"))
                {
                    Console.WriteLine("Format is Invalid. Use: Exchange EUR/DKK 7,4394");
                    return (false, string.Empty, string.Empty, 0.0m);
                }

                var pair = parts[1].Split('/');
                if (pair.Length != 2)
                {
                    Console.WriteLine("Pair format is not Valid. Use: EUR/DKK");
                    return (false, string.Empty, string.Empty, 0.0m);
                }
                var culture = new CultureInfo("de-DE");
                string fromInput = pair[0];
                string toInput = pair[1];
                string inputAmount= parts[2].Replace(".",",");
                if (!decimal.TryParse(inputAmount, NumberStyles.Any, culture, out decimal amount))
                {
                    Console.WriteLine("Amount is not Valid.");
                    return (false, string.Empty, string.Empty, 0.0m);
                }
                
                return (true, fromInput, toInput,amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                return (false, string.Empty, string.Empty, 0.0m);
            }
        }
    }
}
