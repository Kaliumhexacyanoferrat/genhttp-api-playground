using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private byte[] _buffer;

    private int _methodStart, _methodLength;
    private int _pathStart, _pathLength;
    private int _queryStart, _queryLength;
    private int _versionStart, _versionLength;

    private readonly RawHeaderCollection _headers;

    public ReadOnlyMemory<byte> Method => _buffer.AsMemory(_methodStart, _methodLength);

    public ReadOnlyMemory<byte> Path => _buffer.AsMemory(_pathStart, _pathLength);

    public ReadOnlyMemory<byte> Query => _buffer.AsMemory(_queryStart, _queryLength);

    public ReadOnlyMemory<byte> Version => _buffer.AsMemory(_versionStart, _versionLength);

    public IRawHeaderCollection Headers => _headers;

    public RawRequest()
    {
        _buffer = [];

        _methodStart = 0;
        _methodLength = 0;
        _pathStart = 0;
        _pathLength = 0;
        _queryStart = 0;
        _queryLength = 0;
        _versionStart = 0;
        _versionLength = 0;

        _headers = new RawHeaderCollection();
    }

    public void Apply(
        byte[] buffer,
        int methodStart, int methodLength,
        int pathStart, int pathLength,
        int queryStart, int queryLength,
        int versionStart, int versionLength,
        (int nameStart, int nameLen, int valueStart, int valueLen)[] headers)
    {
        _buffer = buffer;
        _methodStart = methodStart;
        _methodLength = methodLength;
        _pathStart = pathStart;
        _pathLength = pathLength;
        _queryStart = queryStart;
        _queryLength = queryLength;
        _versionStart = versionStart;
        _versionLength = versionLength;

        _headers.Apply(buffer, headers);
    }

}
