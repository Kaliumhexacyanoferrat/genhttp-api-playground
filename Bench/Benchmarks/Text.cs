using BenchmarkDotNet.Attributes;
using GenHTTP.Engine.Draft;
using GenHTTP.Engine.Draft.Types;
using GenHTTP.Modules.Content;

namespace GenHTTP.Bench.Benchmarks;

[MemoryDiagnoser]
public class Text
{
    private static readonly TextHandler _text = new("Hello World");

    private static readonly Request _request = new();

    private static readonly Sink _sink = new();

    [Benchmark]
    public async ValueTask BenchmarkSimpleResponse()
    {
        _request.Apply();
        
        var response = await _text.HandleAsync(_request);

        var content = response?.Raw.Content;
        
        if (content != null)
        {
            await content.WriteAsync(_sink);
            
            _sink.Reset();
        }
        
        _request.Reset();
    }

}
