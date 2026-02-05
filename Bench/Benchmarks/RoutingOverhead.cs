using System.Buffers;
using BenchmarkDotNet.Attributes;

using GenHTTP.Api.Draft.Draft.Content;
using GenHTTP.Api.Draft.Protocol;

using GenHTTP.Engine.Draft.Parser;
using GenHTTP.Engine.Draft.Types;

using GenHTTP.Modules;
using GenHTTP.Modules.Draft.Layouting;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class RoutingOverhead
{
    private static readonly IRequest Request = SetupRequest();

    private static readonly IHandler LayoutHandler = SetupApp();

    private static readonly IHandler EmptyHandler = new EmptyHandler();

    // [Benchmark]
    public ValueTask<IResponse?> WithoutLayout()
    {
        Request.Raw.Target.Reset();
        return EmptyHandler.HandleAsync(Request);
    }

    [Benchmark]
    public ValueTask<IResponse?> WithLayout()
    {
        Request.Raw.Target.Reset();
        return LayoutHandler.HandleAsync(Request);
    }

    private static IHandler SetupApp() => Layout.Create().Add("/one/two/three/", new EmptyHandler()).Build();

    private static Request SetupRequest()
    {
        ReadOnlySequence<byte> buffer = new("GET /one/two/three/ HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());

        var request = new Request();

        RequestParser.TryParse(buffer, request, out _);

        return request;
    }

}
