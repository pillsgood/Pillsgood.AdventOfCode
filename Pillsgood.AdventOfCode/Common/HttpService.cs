namespace Pillsgood.AdventOfCode.Common;

internal class HttpService
{
    public static readonly string UserAgent =
        $"Pillsgood.AdventOfCode/{typeof(HttpService).Assembly.GetName().Version?.ToString(3)} (+https://github.com/pillsgood/Pillsgood.AdventOfCode)";

    private readonly HttpClient _httpClient;
    private readonly SessionService _session;
    private readonly Lock _lock = new();
    private Task<HttpClient>? _initialization;

    public HttpService(HttpClient httpClient, SessionService session)
    {
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        _httpClient = httpClient;
        _session = session;
    }

    private Task<HttpClient> GetClientAsync()
    {
        lock (_lock)
        {
            if (_initialization is null or { IsFaulted: true } or { IsCanceled: true })
            {
                _initialization = InitializeAsync();
            }

            return _initialization;
        }

        async Task<HttpClient> InitializeAsync()
        {
            var headers = await _session.GetHeadersAsync();
            foreach (var (key, value) in headers)
            {
                _httpClient.DefaultRequestHeaders.Add(key, value);
            }

            return _httpClient;
        }
    }

    public async Task<byte[]> GetAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        var httpClient = await GetClientAsync();
        return await httpClient.GetByteArrayAsync(uri, cancellationToken);
    }

    public async Task<string> GetStringAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        var httpClient = await GetClientAsync();
        return await httpClient.GetStringAsync(uri, cancellationToken);
    }

    public async Task<string> PostAsync(Uri uri, IDictionary<string, string> form, CancellationToken cancellationToken = default)
    {
        var httpClient = await GetClientAsync();
        var response = await httpClient.PostAsync(uri, new FormUrlEncodedContent(form), cancellationToken).EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}

file static class Extensions
{
    public static async Task<HttpResponseMessage> EnsureSuccessStatusCode(this Task<HttpResponseMessage> task)
    {
        var message = await task;
        return message.EnsureSuccessStatusCode();
    }
}