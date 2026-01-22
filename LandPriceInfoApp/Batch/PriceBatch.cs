using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppFramework;
using LandPriceInfoApp.Models.Request;
using LandPriceInfoApp.Models.Response;
using LandPriceInfoApp.Services;

namespace LandPriceInfoApp.Batch
{
    public class PriceBatch : ConsoleAppBase
    {
        private readonly LandPriceInfoApiClient _api;

        public PriceBatch(LandPriceInfoApiClient api)
        {
            _api = api;
        }

        public async Task<int> Output(
            [Option("priceType", "価格情報区分コード")] string? priceType,
            [Option("year","取引時期（年）")] int year,
            [Option("quarter", "取引時期（四半期）")] string? quarter,
            [Option("area", "都道府県コード")] string? area,
            [Option("city", "市区町村コード")] string? city,
            [Option("station", "駅コード")] string? station,
            [Option("outDir", "出力先パス")] string outDir
            )
        {
            var req = new PriceRequest
            {
                PriceClassification = priceType,
                Year = year,
                Quarter = string.IsNullOrEmpty(quarter) ? null : quarter,
                Area = string.IsNullOrEmpty(area) ? null : area,
                City = string.IsNullOrEmpty(city) ? null : city,
                Station = string.IsNullOrEmpty(station) ? null : station
            };

            var data = await _api.GetPriceAsync(req);

            // null は API 層で潰す前提だが、念のため
            if (data == null || data.Status != "OK" || data.Data == null || data.Data.Count == 0)
            {
                Console.WriteLine("取得できたデータがありません。");
                return 0;
            }

            Console.WriteLine("APIのから取得できました。");

            Console.WriteLine("CSVファイルを書き出します。");

            int? prefectureCode = null;
            int? cityCode = null;
            int? stationCode = null;

            if (!string.IsNullOrEmpty(area))
            {
                prefectureCode = Convert.ToInt32(area);
            }

            if (!string.IsNullOrEmpty(city))
            {
                cityCode = Convert.ToInt32(city);
            }

            if (!string.IsNullOrEmpty(station))
            {
                stationCode = Convert.ToInt32(station);
            }

            var file = Path.Combine(outDir, $"price_{year}_{prefectureCode ?? cityCode ?? stationCode}.csv");

            CsvWriter.Write(file, data.Data);

            Console.WriteLine("CSVファイルへの書き出しが完了しました。");

            return 0;
        }
    }
}
