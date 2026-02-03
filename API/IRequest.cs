using GenHTTP.Api.Raw;

namespace GenHTTP.Api;

public interface IRequest
{

    IRawRequest Raw { get; }

}
