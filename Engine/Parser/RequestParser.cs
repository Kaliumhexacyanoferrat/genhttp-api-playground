using System.Buffers;
using System.IO.Pipelines;
using GenHTTP.Engine.Draft.Types;
using GenHTTP.Engine.Draft.Utils;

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
                return consumed;
            }

            reader.AdvanceTo(buffer.Start, buffer.End);

            if (result.IsCompleted)
                return null;
        }
    }

    public static bool TryParse(
        ReadOnlySequence<byte> buffer,
        Request into,
        out SequencePosition consumed)
    {
        consumed = buffer.Start;

        var reader = new SequenceReader<byte>(buffer);

        if (!reader.TryReadTo(out ReadOnlySequence<byte> method, (byte)' ')) return false;
        if (!reader.TryReadTo(out ReadOnlySequence<byte> pathAndQuery, (byte)' ')) return false;
        if (!reader.TryReadTo(out ReadOnlySequence<byte> version, (byte)'\r')) return false;
        if (!reader.TryRead(out var lf) || lf != '\n') return false;

        var path = pathAndQuery;
        var query = ReadOnlySequence<byte>.Empty;

        var pqReader = new SequenceReader<byte>(pathAndQuery);

        if (pqReader.TryReadTo(out ReadOnlySequence<byte> p, (byte)'?'))
        {
            path = p;
            query = pathAndQuery.Slice(pqReader.Position);
        }

        int queryCount = 0;

        if (!query.IsEmpty)
        {
            var qReader = new SequenceReader<byte>(query);

            while (!qReader.End)
            {
                queryCount++;

                if (!qReader.TryReadTo(out ReadOnlySpan<byte> _, (byte)'&'))
                    break;
            }
        }

        var queryPairs = queryCount == 0
            ? Array.Empty<KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>>()
            : new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[queryCount];

        if (queryCount > 0)
        {
            var qReader = new SequenceReader<byte>(query);
            int i = 0;

            while (!qReader.End)
            {
                ReadOnlySequence<byte> name;
                ReadOnlySequence<byte> value = ReadOnlySequence<byte>.Empty;

                if (qReader.TryReadTo(out name, (byte)'='))
                {
                    if (qReader.TryReadTo(out value, (byte)'&'))
                    {
                        // ok
                    }
                    else
                    {
                        value = query.Slice(qReader.Position);
                        qReader.Advance(value.Length);
                    }
                }
                else
                {
                    // no '=' → key only
                    if (qReader.TryReadTo(out name, (byte)'&'))
                    {
                        // ok
                    }
                    else
                    {
                        name = query.Slice(qReader.Position);
                        qReader.Advance(name.Length);
                    }
                }

                queryPairs[i++] = new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>(name.ToMemory(), value.ToMemory());
            }
        }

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

        var headers = new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[headerCount];

        for (int i = 0; i < headerCount; i++)
        {
            if (!reader.TryReadTo(out ReadOnlySequence<byte> name, (byte)':')) return false;

            if (reader.TryPeek(out var b) && b == ' ') reader.Advance(1);
            if (!reader.TryReadTo(out ReadOnlySequence<byte> value, (byte)'\r')) return false;
            if (!reader.TryRead(out lf) || lf != '\n') return false;

            headers[i] = new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>(name.ToMemory(), value.ToMemory());
        }

        if (reader.TryPeek(out var end) && end == '\r')
            reader.Advance(2);

        consumed = reader.Position;

        into.Apply(method.ToMemory(), path.ToMemory(), queryPairs, version.ToMemory(), headers);

        return true;
    }

}
