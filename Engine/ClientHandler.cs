using GenHTTP.Engine.Context;
using GenHTTP.Engine.Parser;

using Microsoft.Extensions.ObjectPool;

namespace GenHTTP.Engine;

public class ClientHandler
{
    private static readonly DefaultObjectPool<ClientContext> ContextPool = new(new ClientContextPolicy(), 65536);

    public ValueTask HandleAsync(List<byte[]> buffers)
    {
        var context = ContextPool.Get();

        try
        {
            foreach (var request in buffers)
            {
                RequestParser.Parse(request, context.Request);

                // todo: handle
            }
        }
        finally
        {
            ContextPool.Return(context);
        }

        return ValueTask.CompletedTask;
    }

}
