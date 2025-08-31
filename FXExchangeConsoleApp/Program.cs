using FXExchangeConsoleApp.Interface;
using FXExchangeConsoleApp.Logic;
using FXExchangeConsoleApp.Model;
using FXExchangeConsoleApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                {
                    services.AddSingleton<IExRateProvider, ExRateProvider>();
                    services.AddSingleton<IInputValidators, InputValidators>();
                    services.AddSingleton<ICurrencyExchanger,CurrencyExchanger>();
                    services.AddTransient<IProcessData,ProcessData>();
                    services.AddSingleton<IStatusCode,StatusCode>();
                })
                .Build();

var processData = host.Services.GetRequiredService<IProcessData>();

processData.Run();

