using System.Buffers;

using BenchmarkDotNet.Attributes;

using GenHTTP.Api.Draft.Draft.Content;

using GenHTTP.Engine.Draft;
using GenHTTP.Engine.Draft.Parser;
using GenHTTP.Engine.Draft.Types;

using GenHTTP.Modules.Content;
using GenHTTP.Modules.Draft.Layouting;
using GenHTTP.Modules.Draft.Layouting.Provider;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class FullMiddleware
{
    private static readonly Request _request = SetupRequest();

    private static readonly Sink _sink = new();

    private static readonly LayoutHandler _handler = SetupApp();
    
    [Benchmark]
    public async ValueTask MiddlewarePass()
    {
        _request.Apply();
        
        var response = await _handler.HandleAsync(_request);

        var content = response?.Raw.Content;
        
        if (content != null)
        {
            await content.WriteAsync(_sink);
            
            _sink.Reset();
        }
        
        _request.Reset();
    }

    private static LayoutHandler SetupApp() => (LayoutHandler)Layout.Create().Add("/one/two/three/", new TextHandler("Hello World!")).Build();

    private static Request SetupRequest()
    {
        ReadOnlySequence<byte> buffer = new("GET /one/two/three/ HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());

        var request = new Request();

        RequestParser.TryParse(buffer, request, out _);

        return request;
    }

}
