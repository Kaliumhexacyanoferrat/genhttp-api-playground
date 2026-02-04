using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

public sealed class RawHeaderCollection : IRawHeaderCollection
{
    private RawHeader[] _headers = [];

    public int Count => _headers.Length;

    public void Apply(RawHeader[] headers)
    {
        _headers = headers;
    }

    public RawHeader this[int index] => _headers[index];

}
