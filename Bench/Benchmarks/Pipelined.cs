using BenchmarkDotNet.Attributes;

using GenHTTP.Engine.Draft;
using GenHTTP.Modules;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Pipelined
{
    private static readonly byte[][] Requests = GetRequests(128);

    private static readonly ClientHandler Handler = new(new EmptyHandler());

    [Benchmark]
    public Task BenchmarkPipeline() => Handler.RunAsync(Requests);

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
