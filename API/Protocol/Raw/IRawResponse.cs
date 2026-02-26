namespace GenHTTP.Api.Draft.Protocol.Raw;

public interface IRawResponse
{
    
    int StatusCode { get; set; }
    
    ReadOnlyMemory<byte> StatusPhrase { get; set; }

    void AddHeader(ReadOnlyMemory<byte> name, ReadOnlyMemory<byte> value);

    IResponseContent? Content { get; set; }
    
}
