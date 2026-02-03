using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

public sealed class RawHeaderCollection : IRawHeaderCollection
{
    private byte[] _buffer;

    private (int nameStart, int nameLen, int valueStart, int valueLen)[] _headers;

    public int Count => _headers.Length;

    public RawHeaderCollection()
    {
        _buffer = [];
        _headers = [];
    }

    public void Apply(byte[] buffer, (int nameStart, int nameLen, int valueStart, int valueLen)[] headers)
    {
        _buffer = buffer;
        _headers = headers;
    }

    public (ReadOnlyMemory<byte> Name, ReadOnlyMemory<byte> Value) this[int index]
    {
        get
        {
            var h = _headers[index];
            return (
                new ReadOnlyMemory<byte>(_buffer, h.nameStart, h.nameLen),
                new ReadOnlyMemory<byte>(_buffer, h.valueStart, h.valueLen)
            );
        }
    }
}
