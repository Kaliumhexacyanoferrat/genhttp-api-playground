using System.Buffers;

namespace GenHTTP.Api.Draft.Protocol;

public interface IResponseSink
{

    IBufferWriter<byte> Writer { get; }
    
    Stream Stream { get; }
    
}
