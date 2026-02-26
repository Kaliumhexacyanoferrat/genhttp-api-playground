using BenchmarkDotNet.Attributes;

using GenHTTP.Engine.Draft;
using GenHTTP.Modules;
using GenHTTP.Modules.Content;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Content
{
    private static readonly byte[][] Request =
    [
        "GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray()
    ];

    private static readonly ClientHandler Handler = new(new TextHandler("Hello, World!"));

    [Benchmark]
    public Task BenchmarkSimpleResponse() => Handler.RunAsync(Request);

}
