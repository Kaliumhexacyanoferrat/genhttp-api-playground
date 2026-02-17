namespace GenHTTP.Api.Draft.Protocol.Raw;


public interface IRawRequest
{

    IRawRequestHeader Header { get;}

    IRawRequestBody? GetBody(HeaderAccess headerAccess, BodyAccess bodyAccess);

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
