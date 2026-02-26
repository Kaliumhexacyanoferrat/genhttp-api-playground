using System.Buffers;
using GenHTTP.Api.Draft.Protocol;

namespace GenHTTP.Engine.Draft;

public class Sink : IResponseSink
{
    private readonly ArrayBufferWriter<byte> _writer = new(8192);

    public IBufferWriter<byte> Writer => _writer;

    public Stream Stream => throw new NotImplementedException();

    public void Reset()
    {
        _writer.Clear();
    }
    
}
