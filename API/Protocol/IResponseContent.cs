namespace GenHTTP.Api.Draft.Protocol;

public interface IResponseContent
{

    ValueTask WriteAsync(IResponseSink sink);

}
