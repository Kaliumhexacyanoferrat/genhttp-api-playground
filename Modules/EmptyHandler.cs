using System.Runtime.CompilerServices;

using GenHTTP.Api.Draft.Draft.Content;
using GenHTTP.Api.Draft.Protocol;

namespace GenHTTP.Modules;

public class EmptyHandler : IHandler
{

    public ValueTask<IResponse?> HandleAsync(IRequest request) => new();

}
