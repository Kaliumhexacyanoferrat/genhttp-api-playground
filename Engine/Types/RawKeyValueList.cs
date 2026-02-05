using GenHTTP.Api.Draft.Protocol.Raw;

using Glyph11.ProprietaryCollections;

namespace GenHTTP.Engine.Draft.Types;

public sealed class RawKeyValueList : IRawKeyValueList, IKeyValueList
{
    private readonly List<KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>> _headers = [];

    public int Count => _headers.Count;

    public KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>> this[int index] => _headers[index];

    public void Add(ReadOnlyMemory<byte> key, ReadOnlyMemory<byte> value)
    {
        _headers.Add(new KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>(key, value));
    }

    public void Clear()
    {
        _headers.Clear();
    }

}
