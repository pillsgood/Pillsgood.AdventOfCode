using AwesomeAssertions;
using Microsoft.Extensions.Caching.Hybrid;

namespace Pillsgood.AdventOfCode.Common;

internal sealed class SessionService
{
    private static readonly HybridCacheEntryOptions _sessionEntryOptions = new() { Expiration = TimeSpan.FromDays(30) };

    private readonly HybridCache _cache;
    private readonly ISessionProvider _sessionProvider;

    public SessionService(HybridCache cache, ISessionProvider sessionProvider)
    {
        _cache = cache;
        _sessionProvider = sessionProvider;
    }

    private static async Task<bool> IsSessionValidAsync(string session, CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(HttpService.UserAgent);
        httpClient.DefaultRequestHeaders.Add("Cookie", $"session={session}");

        using var response = await httpClient.GetAsync(
            "https://adventofcode.com/2015/day/1/input",
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if ((int)response.StatusCode is >= 400 and < 500) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<string> GetSessionAsync(CancellationToken cancellationToken = default)
    {
        var previous = await _cache.GetAsync<string>("session", cancellationToken: cancellationToken);
        if (previous is not null && (string.IsNullOrWhiteSpace(previous) || !await IsSessionValidAsync(previous, cancellationToken)))
        {
            await _cache.RemoveAsync("session", cancellationToken);
        }

        var session = await _cache.GetOrCreateAsync("session", _sessionProvider.GetSessionAsync, _sessionEntryOptions, cancellationToken: cancellationToken);

        session.Should().NotBeNullOrWhiteSpace();

        return session;
    }
}