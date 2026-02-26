using GenHTTP.Api.Draft.Protocol;
using GenHTTP.Api.Draft.Protocol.Raw;

namespace GenHTTP.Engine.Draft.Types;

public class RawResponse : IRawResponse
{
    private static readonly ReadOnlyMemory<byte> NoContent = "No Content"u8.ToArray();
    
    private readonly List<KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>> _headers = new();
    
    public int StatusCode { get; set; }

    public ReadOnlyMemory<byte> StatusPhrase { get; set; }
    
    public IResponseContent? Content { get; set; }
    
    public void AddHeader(ReadOnlyMemory<byte> name, ReadOnlyMemory<byte> value)
    {
        // todo: allocates (clone KeyValueList?)
        _headers.Add(new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>(name, value));
    }
    
    public void Reset()
    {
        StatusCode = 204;
        StatusPhrase = NoContent;
        
        Content = null;
        
        _headers.Clear();
    }

}
