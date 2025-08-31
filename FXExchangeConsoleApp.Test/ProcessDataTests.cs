using FXExchangeConsoleApp.Interface;
using FXExchangeConsoleApp.Logic;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FXExchangeConsoleApp.Test
{
    public class ProcessDataTests
    {
        private readonly Mock<ICurrencyExchanger> _mockExchanger;
        private readonly Mock<IInputValidators> _mockValidator;
        private readonly Mock<IStatusCode> _mockStatusCode;

        public ProcessDataTests()
        {
            _mockExchanger = new Mock<ICurrencyExchanger>();
            _mockValidator = new Mock<IInputValidators>();
            _mockStatusCode = new Mock<IStatusCode>();
        }

        private string RunWithInput(string input)
        {
            using var inputReader = new StringReader(input);
            using var outputWriter = new StringWriter();

            Console.SetIn(inputReader);
            Console.SetOut(outputWriter);

            var processData = new ProcessData(
                _mockExchanger.Object,
                _mockValidator.Object,
                _mockStatusCode.Object);

            processData.Run();

            return outputWriter.ToString();
        }

        [Fact]
        public void Run_ExitCommand_ExitsApp()
        {
            string input = "exit\n";

            var output = RunWithInput(input);

            //This confirms the application recognizes exit and doesn’t keep running.
            Assert.Contains("Type 'exit' to quit.", output);
            Assert.DoesNotContain("Error found:", output);
        }

        [Fact]
        public void Run_SameCurrency_PrintsSameAmount()
        {
            string input = "Exchange EUR/EUR 10,00\nexit\n";

            _mockValidator
                .Setup(v => v.ValidateInput(It.IsAny<string>()))
                .Returns((true, "EUR", "EUR", 10m));

            var output = RunWithInput(input);

            //This ensures the program handles the same currency shortcut case correctly.
            Assert.Contains("10,0000 EUR = 10,0000 EUR", output);
        }

        [Fact]
        public void Run_DifferentCurrency_PrintsConvertedAmount()
        {
            string input = "Exchange EUR/USD 5,00\nexit\n";

            _mockValidator
                .Setup(v => v.ValidateInput(It.IsAny<string>()))
                .Returns((true, "EUR", "USD", 5m));

            _mockExchanger
                .Setup(e => e.GetValue("EUR", "USD", 5m))
                .Returns((7.5m, 0));

            var output = RunWithInput(input);

            //This verifies that a valid cross-currency conversion goes through the exchanger and prints the result.
            Assert.Contains("5,0000 EUR = 7,5000 USD", output);
        }
        [Fact]
        public void Run_EuroToDkk_PrintsConvertedAmount()
        {
            string input = "Exchange EUR/DKK 1\nexit\n";

            _mockValidator
                .Setup(v => v.ValidateInput(It.IsAny<string>()))
                .Returns((true, "EUR", "DKK", 1m));

            _mockExchanger
                .Setup(e => e.GetValue("EUR", "DKK", 1m))
                .Returns((7.4394m, 0));

            var output = RunWithInput(input);

            //This verifies that a valid cross-currency conversion goes through the exchanger and prints the result.
            Assert.Contains("1,0000 EUR = 7,4394 DKK", output);
        }

        [Fact]
        public void Run_ConversionError_PrintsErrorMessage()
        {
            string input = "Exchange EUR/XXX 1,00\nexit\n";

            _mockValidator
                .Setup(v => v.ValidateInput(It.IsAny<string>()))
                .Returns((true, "EUR", "XXX", 1m));

            _mockExchanger
                .Setup(e => e.GetValue("EUR", "XXX", 1m))
                .Returns((0m, 3));

            _mockStatusCode
                .Setup(s => s.TryGetStatusCode(3, out It.Ref<string?>.IsAny!))
                .Returns((int _, out string? msg) =>
                {
                    msg = "Exchange To Currency not Found";
                    return true;
                });

            var output = RunWithInput(input);

            //Tests that error handling works correctly: instead of showing numbers, the app displays the mapped error string.
            Assert.Contains("Error found: Exchange To Currency not Found", output);
        }

        [Fact]
        public void Run_InvalidInput_DoesNothing()
        {
            string input = "InvalidInput\nexit\n";

            _mockValidator
                .Setup(v => v.ValidateInput(It.IsAny<string>()))
                .Returns((false, string.Empty, string.Empty, 0m));

            var output = RunWithInput(input);

            //Verifies that the app does nothing when the input format is invalid.
            Assert.DoesNotContain("Error found:", output);
            Assert.DoesNotContain("=", output);
        }


    }
}

