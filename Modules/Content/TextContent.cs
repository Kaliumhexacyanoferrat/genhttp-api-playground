using System.Buffers;
using System.Text;

using GenHTTP.Api.Draft.Protocol;

namespace GenHTTP.Modules.Content;

public class TextContent(string text) : IResponseContent
{
    private readonly ReadOnlyMemory<byte> _data = Encoding.UTF8.GetBytes(text);
    
    public ValueTask WriteAsync(IResponseSink sink)
    {
        sink.Writer.Write(_data.Span);
        return ValueTask.CompletedTask;
    }
    
}
