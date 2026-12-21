using System.Net;

namespace GameScout.Core.Tests.TestSupport;

/// <summary>Serves fixed bytes for known URLs to an <see cref="HttpClient"/>; anything else is a 404.</summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Dictionary<string, byte[]> _files;

    public StubHttpMessageHandler(Dictionary<string, byte[]> files) => _files = files;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string url = request.RequestUri!.ToString();
        HttpResponseMessage response = _files.TryGetValue(url, out byte[]? bytes)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) }
            : new HttpResponseMessage(HttpStatusCode.NotFound);
        return Task.FromResult(response);
    }
}
