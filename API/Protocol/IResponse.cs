using GenHTTP.Api.Draft.Protocol.Raw;

namespace GenHTTP.Api.Draft.Protocol;

public interface IResponse
{
    
    IRawResponse Raw { get; }
    
}
