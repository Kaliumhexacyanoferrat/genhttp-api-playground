using System.Buffers;
using System.ComponentModel.Design.Serialization;
using System.IO.Pipelines;
using GenHTTP.Api.Draft.Draft.Content;
using GenHTTP.Engine.Draft.Context;
using GenHTTP.Engine.Draft.Parser;
using Glyph11.Parser;
using Microsoft.Extensions.ObjectPool;

namespace GenHTTP.Engine.Draft;

public class ClientHandler(IHandler root)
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

    private async Task HandleAsync(PipeReader reader)
    {
        var context = ContextPool.Get();

        try
        {
            SequencePosition? consumed;

            while ((consumed = await RequestParser.TryParseAsync(reader, context.Request)) != null)
            {
                await root.HandleAsync(context.Request);

                // todo: response handling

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
