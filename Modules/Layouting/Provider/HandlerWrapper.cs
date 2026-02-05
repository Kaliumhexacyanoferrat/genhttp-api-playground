using GenHTTP.Api.Draft.Draft.Content;

namespace GenHTTP.Modules.Draft.Layouting.Provider;

internal sealed class HandlerWrapper(IHandler handler) : IHandlerBuilder
{

    public IHandler Build() => handler;

}
