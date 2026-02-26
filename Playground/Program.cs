using GenHTTP.Engine.Draft;

using GenHTTP.Modules.Content;
using GenHTTP.Modules.Draft.Layouting;

var requests = new[]
{
    "GET /one/two/three/ HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray()
};

var app = Layout.Create().Add("/one/two/three/", new TextHandler("Hello World!")).Build();

var handler = new ClientHandler(app);

await handler.RunAsync(requests);
