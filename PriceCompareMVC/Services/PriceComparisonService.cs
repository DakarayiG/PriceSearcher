using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PriceCompareMVC.Models;
using Microsoft.Extensions.Logging;

namespace PriceCompareMVC.Services
{
    public class PriceComparisonService : IPriceComparisonService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PriceComparisonService> _logger;

        // ONLY ONE CONSTRUCTOR - using dependency injection
        public PriceComparisonService(HttpClient httpClient, ILogger<PriceComparisonService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Optional: Log the timeout to verify it's set correctly
            _logger.LogInformation($"HttpClient timeout set to: {_httpClient.Timeout.TotalSeconds} seconds");
        }

        public async Task<PriceComparisonResult> ComparePricesAsync(string productQuery, string country)
        {
            try
            {
                var request = new { query = productQuery, country = country };
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogInformation($"Sending request to API for {productQuery} in {country}");

                // Use a cancellation token if you want to be able to cancel manually
                using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(10));

                var response = await _httpClient.PostAsync("api/compare-prices", content, cts.Token);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<PriceComparisonResult>(responseJson);

                _logger.LogInformation($"API returned {result?.Results?.Count ?? 0} products");
                return result;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request timed out after 5 minutes");
                throw new Exception("The price comparison is taking longer than expected. Please try again.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling price API");
                return null;
            }
        }
    }
}