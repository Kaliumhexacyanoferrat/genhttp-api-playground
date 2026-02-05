using BenchmarkDotNet.Attributes;

using GenHTTP.Engine.Draft;
using GenHTTP.Modules;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Simple
{
    private static readonly byte[][] Request =
    [
        "GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray()
    ];

    private static readonly ClientHandler Handler = new(new EmptyHandler());

    [Benchmark]
    public Task BenchmarkSingleRequest() => Handler.RunAsync(Request);

}
