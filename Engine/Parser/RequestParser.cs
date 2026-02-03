using GenHTTP.Engine.Types;

namespace GenHTTP.Engine.Parser;

public static class RequestParser
{

    public static void Parse(byte[] buffer, RawRequest into)
    {
        var span = buffer.AsSpan();
        int i = 0;

        // ==== REQUEST LINE ====

        // METHOD
        int methodStart = i;
        while (span[i] != (byte)' ') i++;
        int methodLen = i - methodStart;
        i++; // skip space

        // PATH + QUERY
        int pathStart = i;
        int queryStart = -1;

        while (span[i] != (byte)' ')
        {
            if (span[i] == (byte)'?' && queryStart == -1)
                queryStart = i + 1;
            i++;
        }

        int pathLen;
        int queryLen;

        if (queryStart == -1)
        {
            pathLen = i - pathStart;
            queryLen = 0;
            queryStart = 0;
        }
        else
        {
            pathLen = (queryStart - 1) - pathStart;
            queryLen = i - queryStart;
        }

        i++; // skip space

        // VERSION
        int versionStart = i;
        while (!(span[i] == '\r' && span[i + 1] == '\n')) i++;
        int versionLen = i - versionStart;
        i += 2; // skip CRLF

        // ==== HEADERS ====

        var headers = new List<(int, int, int, int)>(16);

        while (!(span[i] == '\r' && span[i + 1] == '\n'))
        {
            int nameStart = i;
            while (span[i] != (byte)':') i++;
            int nameLen = i - nameStart;
            i++; // skip :

            if (span[i] == (byte)' ') i++;

            int valueStart = i;
            while (!(span[i] == '\r' && span[i + 1] == '\n')) i++;
            int valueLen = i - valueStart;

            headers.Add((nameStart, nameLen, valueStart, valueLen));

            i += 2; // skip CRLF
        }

        into.Apply(
            buffer,
            methodStart, methodLen,
            pathStart, pathLen,
            queryStart, queryLen,
            versionStart, versionLen,
            headers.ToArray()
        );
    }

}
