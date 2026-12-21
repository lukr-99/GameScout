using GameScout.Core.Abstractions;

namespace GameScout.Core.Tests.TestSupport;

/// <summary>Answers known URLs with fixed text; any other URL fails like a 404.</summary>
internal sealed class StubHttpTextClient : IHttpTextClient
{
    private readonly Dictionary<string, string> _responses;

    public StubHttpTextClient(Dictionary<string, string> responses) => _responses = responses;

    public List<string> Requested { get; } = [];

    public Task<string> GetStringAsync(string url, CancellationToken cancellationToken = default)
    {
        Requested.Add(url);
        return _responses.TryGetValue(url, out string? text)
            ? Task.FromResult(text)
            : Task.FromException<string>(new HttpRequestException("404"));
    }
}
