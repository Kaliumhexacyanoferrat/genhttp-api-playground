using System.Buffers;
using System.IO.Pipelines;

using GenHTTP.Engine.Context;
using GenHTTP.Engine.Parser;

using Microsoft.Extensions.ObjectPool;

namespace GenHTTP.Engine;

public class ClientHandler
{
    private static readonly DefaultObjectPool<ClientContext> ContextPool = new(new ClientContextPolicy(), 65536);

    public Task RunAsync(byte[][] requests)
    {
        var pipe = new Pipe();

        var writerTask = Task.Run(() =>
        {
            foreach (var requestData in requests)
            {
                pipe.Writer.Write(requestData);
            }

            return pipe.Writer.CompleteAsync();
        });

        var readerTask = Task.Run(() => HandleAsync(pipe.Reader));

        return Task.WhenAll(writerTask, readerTask);
    }

    private static async Task HandleAsync(PipeReader reader)
    {
        var context = ContextPool.Get();

        try
        {
            SequencePosition? consumed;

            while ((consumed = await RequestParser.TryParseAsync(reader, context.Request)) != null)
            {
                // todo: handle

                reader.AdvanceTo(consumed.Value);
            }

            await reader.CompleteAsync();
        }
        finally
        {
            ContextPool.Return(context);
        }
    }

}
