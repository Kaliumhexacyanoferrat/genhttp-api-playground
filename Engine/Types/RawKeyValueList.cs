using GenHTTP.Api.Draft.Protocol.Raw;

namespace GenHTTP.Engine.Draft.Types;

public sealed class RawKeyValueList : IRawKeyValueList
{
    private KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[] _headers = [];

    public int Count => _headers.Length;

    public void Apply(KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[] headers)
    {
        _headers = headers;
    }

    public KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>> this[int index] => _headers[index];

}
