using BenchmarkDotNet.Attributes;

using GenHTTP.Engine;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Pipelined
{
    private static readonly byte[][] Requests = GetRequests(128);

    private static ClientHandler _handler = new();

    [Benchmark]
    public Task BenchmarkPipeline() => _handler.RunAsync(Requests);

    private static byte[][] GetRequests(int count)
    {
        var result = new List<byte[]>();

        for (int i = 0; i < count; i++)
        {
            result.Add("GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());
        }

        return result.ToArray();
    }

}
