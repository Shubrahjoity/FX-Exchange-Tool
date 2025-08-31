using FXExchangeConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FXExchangeConsoleApp.Test
{
    public class StatusCodeTest
    {
        private readonly StatusCode _statusCode;
        public StatusCodeTest()
        {
            _statusCode = new StatusCode();
        }

        [Fact]
        public void TryGetStatusCode_ValidCode2_ReturnsTrueAndCorrectMessage()
        {
            var result = _statusCode.TryGetStatusCode(2, out string? message);

            // It should return an error Message
            Assert.True(result);
            Assert.Equal("Exchange From Currency not Found", message);
        }

        [Fact]
        public void TryGetStatusCode_ValidCode3_ReturnsTrueAndCorrectMessage()
        {
            var result = _statusCode.TryGetStatusCode(3, out string? message);

            // It should return an error Message
            Assert.True(result);
            Assert.Equal("Exchange To Currency not Found", message);
        }

        [Fact]
        public void TryGetStatusCode_InvalidCode_ReturnsFalseAndNullMessage()
        {
            var result = _statusCode.TryGetStatusCode(99, out string? message);

            // Unknown Error Code so it will send Null and False
            Assert.False(result);
            Assert.Null(message);
        }
    }
}
