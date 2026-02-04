using BenchmarkDotNet.Attributes;

using GenHTTP.Engine;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Simple
{
    private static readonly byte[][] Request =
    [
        "GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray()
    ];

    private static ClientHandler _handler = new();

    [Benchmark]
    public Task BenchmarkSingleRequest() => _handler.RunAsync(Request);

}
