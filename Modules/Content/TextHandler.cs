using GenHTTP.Api.Draft.Draft.Content;
using GenHTTP.Api.Draft.Protocol;

namespace GenHTTP.Modules.Content;

public class TextHandler :IHandler
{
    private readonly ReadOnlyMemory<byte> _phrase = "OK"u8.ToArray();
    
    private readonly ReadOnlyMemory<byte> _contentTypeName = "Content-Type"u8.ToArray();
    private readonly ReadOnlyMemory<byte> _contentTypeValue = "text/plain"u8.ToArray();
    
    private readonly IResponseContent _content;

    public TextHandler(string text)
    {
        _content = new TextContent(text);
    }

    public ValueTask<IResponse?> HandleAsync(IRequest request)
    {
        var response = request.Respond();

        var raw = response.Raw;

        raw.StatusCode = 200;
        raw.StatusPhrase = _phrase;

        raw.AddHeader(_contentTypeName, _contentTypeValue);

        raw.Content = _content;

        return new(response);
    }
    
}
