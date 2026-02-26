using GenHTTP.Api.Draft.Protocol;
using GenHTTP.Api.Draft.Protocol.Raw;

namespace GenHTTP.Engine.Draft.Types;

public class Response : IResponse
{
    private readonly RawResponse _raw = new();

    public IRawResponse Raw => _raw;
    
    public void Reset() => _raw.Reset();

}
