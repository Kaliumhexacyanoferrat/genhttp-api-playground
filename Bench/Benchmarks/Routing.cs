using System.Text;
using BenchmarkDotNet.Attributes;

using GenHTTP.Api.Routing;
using GenHTTP.Engine.Draft.Types;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Routing
{
    private static readonly ReadOnlyMemory<byte> Path = "/one/two/three/"u8.ToArray();

    private static readonly RawRequestTarget Target = new();

    [Benchmark(Baseline = true)]
    public void OldRouting()
    {
        var pathString = Encoding.ASCII.GetString(Path.Span);

        var path = WebPath.FromString(pathString);

        var target = new RoutingTarget(path);

        while (target.Current is not null)
        {
            target.Advance();
        }
    }

    [Benchmark]
    public void NewRouting()
    {
        var t = Target;

        t.Apply(Path);

        while (t.Current is not null)
        {
            t.Advance();
        }
    }

}
