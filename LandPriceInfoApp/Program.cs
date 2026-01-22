using LandPriceInfoApp.Batch;
using LandPriceInfoApp.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ConsoleAppFramework;

class Program
{
    static async Task Main(string[] args)
    {
        await Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory());
                config.AddJsonFile("appsettings.json", optional: false);
            })
            .ConfigureServices((context, services) =>
            {
                // Logging
                services.AddLogging(config =>
                {
                    config.AddConsole();
                });

                // API クライアント
                services.AddSingleton<LandPriceInfoApiClient>();

                // バッチ本体
                services.AddSingleton<PriceBatch>();
            })
            // ★ ここが最重要
            .RunConsoleAppFrameworkAsync(args);
    }
}