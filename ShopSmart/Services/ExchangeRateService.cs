using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShopSmart.Services
{
    public record ExchangeRateResponse(
        [property: JsonPropertyName("result")]    string Result,
        [property: JsonPropertyName("base_code")] string BaseCode,
        [property: JsonPropertyName("rates")]     Dictionary<string, decimal> Rates
    );

    public class ExchangeRateService
    {
        private const string ApiUrl = "https://open.er-api.com/v6/latest/USD";

        private Dictionary<string, decimal> _rates = new();
        private bool _isOffline = false;

        // Fallback rates (USD base)
        private static readonly Dictionary<string, decimal> FallbackRates = new()
        {
            ["USD"] = 1m,
            ["INR"] = 83.5m,
            ["EUR"] = 0.92m,
            ["GBP"] = 0.79m,
            ["JPY"] = 149.5m,
            ["AUD"] = 1.53m,
            ["CAD"] = 1.36m,
            ["SGD"] = 1.34m,
            ["AED"] = 3.67m,
        };

        public bool IsOffline => _isOffline;

        public async Task InitialiseAsync()
        {
            try
            {
                string? json = await HttpService.Instance.GetAsync(ApiUrl);
                if (json is not null)
                {
                    var response = JsonSerializer.Deserialize<ExchangeRateResponse>(json);
                    if (response?.Result == "success" && response.Rates?.Count > 0)
                    {
                        _rates = response.Rates;
                        _isOffline = false;
                        return;
                    }
                }
            }
            catch { }

            // Fall back to hardcoded rates
            _rates = new Dictionary<string, decimal>(FallbackRates);
            _isOffline = true;
        }

        /// <summary>
        /// Convert a USD amount directly to INR using live or fallback rates.
        /// </summary>
        public decimal UsdToInr(decimal usdAmount)
        {
            if (_rates.TryGetValue("INR", out decimal inrRate) && inrRate > 0)
                return Math.Round(usdAmount * inrRate, 2);
            return Math.Round(usdAmount * FallbackRates["INR"], 2);
        }

        /// <summary>
        /// Convert an INR amount to the target currency.
        /// </summary>
        public (decimal Amount, bool Offline) ConvertPrice(decimal inrAmount, string targetCurrency)
        {
            if (!_rates.TryGetValue("INR", out decimal inrRate) || inrRate == 0)
                inrRate = FallbackRates["INR"];

            decimal usdAmount = inrAmount / inrRate;

            string key = targetCurrency.ToUpper();
            if (!_rates.TryGetValue(key, out decimal targetRate))
                targetRate = 1m; // fallback to USD

            return (Math.Round(usdAmount * targetRate, 2), _isOffline);
        }

        /// <summary>
        /// Format a product price as "₹79,999 (~$959 USD)" style string.
        /// </summary>
        public string FormatWithConversion(decimal inrPrice, string targetCurrency = "USD")
        {
            var (converted, offline) = ConvertPrice(inrPrice, targetCurrency);
            string symbol = targetCurrency.ToUpper() switch
            {
                "USD" => "$",
                "EUR" => "€",
                "GBP" => "£",
                "JPY" => "¥",
                _     => targetCurrency + " "
            };
            string offlineTag = offline ? " (offline rates)" : "";
            return $"₹{inrPrice:N0} (~{symbol}{converted:N0} {targetCurrency}{offlineTag})";
        }
    }
}
