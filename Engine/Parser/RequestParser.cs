using System.Buffers;
using System.IO.Pipelines;

using GenHTTP.Engine.Draft.Types;

using Glyph11.Parser;

namespace GenHTTP.Engine.Draft.Parser;

public static class RequestParser
{

    public static async Task<SequencePosition?> TryParseAsync(
        PipeReader reader,
        Request into,
        CancellationToken ct = default)
    {
        while (true)
        {
            var result = await reader.ReadAsync(ct);
            var buffer = result.Buffer;

            if (TryParse(buffer, into, out var consumed))
            {
                into.Apply();
                return buffer.GetPosition(consumed);
            }

            if (result.IsCompleted)
                return null;
        }
    }

    public static bool TryParse(ReadOnlySequence<byte> buffer, Request into, out int bytesRead)
    {
        var raw = into._raw;

        if (Parser11.TryExtractFullHeader(ref buffer, raw, out bytesRead))
        {
            into.Apply();
            return true;
        }

        return false;
    }

}
