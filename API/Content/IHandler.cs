using GenHTTP.Api.Draft.Protocol;

namespace GenHTTP.Api.Draft.Draft.Content;

public interface IHandler
{

    ValueTask<IResponse?> HandleAsync(IRequest request);

}
