using FXExchangeConsoleApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FXExchangeConsoleApp.Test
{
    public class InputValidatorsTest
    {
        private readonly InputValidators _validator;

        public InputValidatorsTest()
        {
            _validator = new InputValidators();
        }

        [Fact]
        public void ValidateInput_ValidFormat_ReturnsTrueAndAllValues()
        {
            string input = "Exchange EUR/DKK 7,4394";

            var result = _validator.ValidateInput(input);

            //It is valid as everything is as expected
            Assert.True(result.Item1);
            Assert.Equal("EUR", result.Item2);
            Assert.Equal("DKK", result.Item3);
            //And Amount is 7.4394
            Assert.Equal(7.4394m, result.Item4);
        }

        [Fact]
        public void ValidateInput_InvalidCommand_ReturnsFalse()
        {
            string input = "Convert EUR/DKK 7,4394";

            var result = _validator.ValidateInput(input);

            //Its not valid as Convert is used so it should return False
            Assert.False(result.Item1);
            Assert.Equal(string.Empty, result.Item2);
            Assert.Equal(string.Empty, result.Item3);
            //And Amount is 0
            Assert.Equal(0.0m, result.Item4);
        }

        [Fact]
        public void ValidateInput_InvalidFormat_ReturnsFalse()
        {
            string input = "Exchange EURDKK 7,4394";
            var result = _validator.ValidateInput(input);

            //It is not Valid Format so it should return False
            Assert.False(result.Item1);
        }

        [Fact]
        public void ValidateInput_InvalidAmount_ReturnsFalse()
        {
            string input = "Exchange EUR/DKK abc";

            var result = _validator.ValidateInput(input);

            // abc is not valid decimal or Number so False
            Assert.False(result.Item1);
            Assert.Equal(string.Empty, result.Item2);
            Assert.Equal(string.Empty, result.Item3);
            //And Amount is 0
            Assert.Equal(0.0m, result.Item4);
        }

        [Fact]
        public void ValidateInput_NotEnoughParts_ReturnsFalse()
        {
            string input = "Exchange EUR/DKK";

            var result = _validator.ValidateInput(input);

            // amount is missing so it will return false
            Assert.False(result.Item1);
        }

        [Fact]
        public void ValidateInput_TooManyCurrency_ReturnsFalse()
        {
            string input = "Exchange EUR/DKK 7,4394 USD";

            var result = _validator.ValidateInput(input);

            // extra values can be found after the amount so it should return False
            Assert.False(result.Item1);
        }
    }
}
