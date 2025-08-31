using FXExchangeConsoleApp.Interface;
using FXExchangeConsoleApp.Logic;
using FXExchangeConsoleApp.Model;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FXExchangeConsoleApp.Test
{
    public class CurrencyExchangerTest
    {
        private readonly IExRateProvider _provider;

        public CurrencyExchangerTest()
        {
            _provider = new ExRateProvider();
        }
        [Fact]
        public void SameCurrency_ReturnsSameAmountUsingMoqData()
        {
            var mockProvider = new Mock<IExRateProvider>();
            decimal eurRate = 743.94m;
            mockProvider.Setup(p => p.TryGetRate("EUR", out eurRate)).Returns(true);

            var converter = new CurrencyExchanger(mockProvider.Object);

            var result = converter.GetValue("EUR", "EUR", 1);

            decimal output1 = result.Item1;
            Assert.Equal(1m, output1);
        }

        [Fact]
        public void SameCurrency_ReturnsSameAmount_UsingDefault_Implementation()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("EUR", "EUR", 1);

            decimal output1 = result.Item1;
            Assert.Equal(1m, output1);
        }

        [Fact]
        public void EurToUsd_ConvertsCorrectly()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("EUR", "USD", 1);
            decimal output1 = result.Item1;
            Assert.True(output1 > 0);
        }

        [Fact]
        public void InvalidCurrency_Returns_FromCurrencyNotFound()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("ABC", "EUR", 1);
            int output1 = result.Item2;
            Assert.True(output1 == 2);
        }

        [Fact]
        public void InvalidCurrency_Returns_ToCurrencyNotFound()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("EUR", "ABC", 1);
            int output1 = result.Item2;
            Assert.True(output1 == 3);
        }

        [Fact]
        public void DkkToEur_ConvertsCorrectly()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("DKK", "EUR", 1);
            decimal output1 = result.Item1;
            Assert.True(output1 > 0);
        }

        [Fact]
        public void EuroToDkk_ExactOutputMatch()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("EUR", "DKK", 1);
            decimal output1 = result.Item1;
            Assert.Equal(7.4394m, output1);
        }

        [Fact]
        public void DkkToEuro_ExactOutputMatch()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("DKK", "EUR", 1);
            decimal output1 = result.Item1;
            Assert.Equal(0.1344m, output1);
        }
        [Fact]
        public void UsdToEuri_ExactOutputMatch()
        {
            var converter = new CurrencyExchanger(_provider);

            var result = converter.GetValue("USD", "EUR", 1);
            decimal output1 = result.Item1;
            Assert.Equal(0.8913m, output1);
        }
    }
}
