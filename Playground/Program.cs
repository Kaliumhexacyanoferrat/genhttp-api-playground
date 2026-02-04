using GenHTTP.Engine;

var requests = new[]
{
    "GET / HTTP/1.1\r\nHost: Test\r\n\r\n"u8.ToArray()
};

await new ClientHandler().RunAsync(requests);
