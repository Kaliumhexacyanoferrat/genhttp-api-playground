using GenHTTP.Api.Draft.Draft.Content;

namespace GenHTTP.Modules.Content;

public class TextHandlerBuilder(string text) : IHandlerBuilder
{

    public IHandler Build() => new TextHandler(text);

}
