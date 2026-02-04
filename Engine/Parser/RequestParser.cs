using System.Buffers;
using System.IO.Pipelines;
using GenHTTP.Engine.Types;
using GenHTTP.Engine.Utils;

namespace GenHTTP.Engine.Parser;

public static class RequestParser
{

    public static async Task<SequencePosition?> TryParseAsync(
        PipeReader reader,
        RawRequest into,
        CancellationToken ct = default)
    {
        while (true)
        {
            var result = await reader.ReadAsync(ct);
            var buffer = result.Buffer;

            if (TryParse(buffer, into, out var consumed))
            {
                return consumed;
            }

            reader.AdvanceTo(buffer.Start, buffer.End);

            if (result.IsCompleted)
                return null;
        }
    }

    public static bool TryParse(
        ReadOnlySequence<byte> buffer,
        RawRequest into,
        out SequencePosition consumed)
    {
        consumed = buffer.Start;

        var reader = new SequenceReader<byte>(buffer);

        if (!reader.TryReadTo(out ReadOnlySequence<byte> method, (byte)' ')) return false;
        if (!reader.TryReadTo(out ReadOnlySequence<byte> pathAndQuery, (byte)' ')) return false;
        if (!reader.TryReadTo(out ReadOnlySequence<byte> version, (byte)'\r')) return false;
        if (!reader.TryRead(out var lf) || lf != '\n') return false;

        // split path/query inline
        var path = pathAndQuery;
        var query = ReadOnlySequence<byte>.Empty;

        var pqReader = new SequenceReader<byte>(pathAndQuery);

        if (pqReader.TryReadTo(out ReadOnlySequence<byte> p, (byte)'?'))
        {
            path = p;
            query = pathAndQuery.Slice(pqReader.Position);
        }

        // === PASS 1: count headers ===
        var headerReader = reader;
        int headerCount = 0;

        while (true)
        {
            if (headerReader.TryPeek(out var b) && b == '\r')
            {
                headerReader.Advance(2);
                break;
            }

            if (!headerReader.TryReadTo(out ReadOnlySequence<byte> _, (byte)':')) return false;

            if (headerReader.TryPeek(out b) && b == ' ') headerReader.Advance(1);
            if (!headerReader.TryReadTo(out ReadOnlySequence<byte> _, (byte)'\r')) return false;
            if (!headerReader.TryRead(out lf) || lf != '\n') return false;

            headerCount++;
        }

        // allocate exact backing store
        var headers = new RawHeader[headerCount];

        // === PASS 2: fill headers ===
        for (int i = 0; i < headerCount; i++)
        {
            if (!reader.TryReadTo(out ReadOnlySequence<byte> name, (byte)':')) return false;

            if (reader.TryPeek(out var b) && b == ' ') reader.Advance(1);
            if (!reader.TryReadTo(out ReadOnlySequence<byte> value, (byte)'\r')) return false;
            if (!reader.TryRead(out lf) || lf != '\n') return false;

            headers[i] = new RawHeader(name.ToMemory(), value.ToMemory());
        }

        // skip final CRLF
        if (reader.TryPeek(out var end) && end == '\r')
            reader.Advance(2);

        consumed = reader.Position;

        into.Apply(method.ToMemory(), path.ToMemory(), query.ToMemory(), version.ToMemory(), headers);

        return true;
    }

}
