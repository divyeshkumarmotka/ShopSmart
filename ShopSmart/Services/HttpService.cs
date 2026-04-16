namespace ShopSmart.Services
{
    public sealed class HttpService
    {
        private static readonly Lazy<HttpService> _instance =
            new Lazy<HttpService>(() => new HttpService());

        public static HttpService Instance => _instance.Value;

        private readonly HttpClient _client;
        private readonly Dictionary<string, (string Data, DateTime CachedAt)> _cache = new();
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        private HttpService()
        {
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(15);
            _client.DefaultRequestHeaders.Add("User-Agent", "ShopSmart/1.0");
        }

        public async Task<string?> GetAsync(string url, bool useCache = true)
        {
            if (useCache && _cache.TryGetValue(url, out var cached))
            {
                if (DateTime.Now - cached.CachedAt < CacheDuration)
                    return cached.Data;
            }

            try
            {
                string data = await _client.GetStringAsync(url);
                _cache[url] = (data, DateTime.Now);
                return data;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string?> GetWithRetryAsync(string url, int maxRetries = 3)
        {
            // Check cache first
            if (_cache.TryGetValue(url, out var cached) &&
                DateTime.Now - cached.CachedAt < CacheDuration)
                return cached.Data;

            int[] delays = { 0, 1000, 3000 };

            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                if (delays[attempt] > 0)
                {
                    Console.WriteLine($"  Retrying in {delays[attempt] / 1000}s (attempt {attempt + 1}/{maxRetries})...");
                    await Task.Delay(delays[attempt]);
                }

                try
                {
                    string data = await _client.GetStringAsync(url);
                    _cache[url] = (data, DateTime.Now);
                    return data;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Attempt {attempt + 1} failed: {ex.Message}");
                }
            }

            return null;
        }
    }
}
