using System.Buffers;

using GenHTTP.Engine.Draft.Parser;
using GenHTTP.Engine.Draft.Types;

using GenHTTP.Modules;
using GenHTTP.Modules.Draft.Layouting;

ReadOnlySequence<byte> buffer = new("GET /one/two/three/ HTTP/1.1\r\nHost: test\r\n\r\n"u8.ToArray());

var request = new Request();

RequestParser.TryParse(buffer, request, out _);

var handler = Layout.Create().Add("/one/two/three/", new EmptyHandler()).Build();

await handler.HandleAsync(request);
