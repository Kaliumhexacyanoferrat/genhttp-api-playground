using System.Buffers;

using BenchmarkDotNet.Attributes;

using GenHTTP.Engine.Parser;
using GenHTTP.Engine.Types;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Parser
{
    private readonly RawRequest _into = new();

    private readonly ReadOnlySequence<byte> _buffer = new("GET / HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());

    [Benchmark]
    public void BenchmarkParser() => RequestParser.TryParse(_buffer, _into, out _);

}
