namespace GenHTTP.Api.Draft.Protocol.Raw;


public interface IRawRequest
{

    IRawRequestHeader Header { get;}

    IRawRequestBody? GetBody(HeaderAccess headerAccess, BodyAccess bodyAccess);
    
    // todo: wrap body (e.g. content decoding)

}

public enum HeaderAccess
{
    Retain,
    Release
}

public enum BodyAccess
{
    Direct,
    Buffered
}
