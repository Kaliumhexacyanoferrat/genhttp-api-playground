using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

public sealed class KeyValueList : IKeyValueList
{
    private KeyValue[] _headers = [];

    public int Count => _headers.Length;

    public void Apply(KeyValue[] headers)
    {
        _headers = headers;
    }

    public KeyValue this[int index] => _headers[index];

}
