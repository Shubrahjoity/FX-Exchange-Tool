using FXExchangeConsoleApp.Interface;
using FXExchangeConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FXExchangeConsoleApp.Test
{
    public class ExRateProviderTest
    {
        private readonly IExRateProvider _provider;

        public ExRateProviderTest()
        {
            _provider = new ExRateProvider();
        }

        [Fact]
        public void TryGetRate_KnownCurrency_ReturnsTrueAndCorrectRate()
        {
            var result = _provider.TryGetRate("EUR", out decimal rate);

            Assert.True(result);
            Assert.Equal(743.94m, rate);
        }
        [Fact]
        public void TryGetRate_KnownCurrency_LowerCase()
        {
            var result = _provider.TryGetRate("usd", out decimal rate);

            Assert.True(result);
            Assert.Equal(663.11m, rate);
        }
        [Fact]
        public void TryGetRate_UnknownCurrency_ReturnsFalse()
        {
            var result = _provider.TryGetRate("ABC", out decimal rate);

            Assert.False(result);
            Assert.Equal(0m, rate);
        }
    }
}

