using System.Buffers;

using BenchmarkDotNet.Attributes;

using GenHTTP.Engine.Draft.Parser;
using GenHTTP.Engine.Draft.Types;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Parser
{
    private readonly Request _into = new();

    private readonly ReadOnlySequence<byte> _buffer = new("GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());

    [Benchmark]
    public void BenchmarkParser() => RequestParser.TryParse(_buffer, _into, out _);

}
