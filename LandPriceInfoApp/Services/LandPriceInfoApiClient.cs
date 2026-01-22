using LandPriceInfoApp.Models.Request;
using LandPriceInfoApp.Models.Response;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LandPriceInfoApp.Services
{
    public class LandPriceInfoApiClient
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public LandPriceInfoApiClient(IConfiguration config)
        {
            var apiConfig = config.GetSection("LandPriceInfoAppApi");

            _baseUrl = apiConfig["BaseUrl"];

            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };

            _client = new HttpClient(handler);

            //_client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiConfig["ApiKey"]);

            foreach(var h in apiConfig.GetSection("Headers").GetChildren())
            {
                _client.DefaultRequestHeaders.Add(h.Key, h.Value);   
            }
        }


        public async Task<PriceResponse> GetPriceAsync(PriceRequest req)
        {
            try
            {
                var query = new List<string>
                {
                    $"year={req.Year}",
                    $"lang={req.Language}"
                };

                if (!string.IsNullOrEmpty(req.Quarter))
                {
                    query.Add($"quarter={req.Quarter}");
                }

                if (!string.IsNullOrEmpty(req.Area))
                {
                    query.Add($"area={req.Area}");
                }

                if (!string.IsNullOrEmpty(req.City))
                {
                    query.Add($"city={req.City}");
                }

                if (!string.IsNullOrEmpty(req.Station))
                {
                    query.Add($"station={req.Station}");
                }

                var url = $"{_baseUrl}/XIT001?{string.Join("&", query)}";

                Console.WriteLine("不動産価格（取引価格・成約価格）情報を取得します。");

                var response = await _client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<PriceResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                )!;
            }
            catch(Exception ex)
            {
                Console.WriteLine("=== EXCEPTION ===");
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
