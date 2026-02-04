using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private readonly KeyValueList _headers, _query;

    public ReadOnlyMemory<byte> Method { get; private set; }

    public ReadOnlyMemory<byte> Path { get; private set; }

    public IKeyValueList Query => _query;

    public ReadOnlyMemory<byte> Version { get; private set; }

    public IKeyValueList Headers => _headers;

    public RawRequest()
    {
        _headers = new KeyValueList();
        _query = new KeyValueList();
    }

    public void Apply(
        ReadOnlyMemory<byte> method, ReadOnlyMemory<byte> path,
        KeyValue[] query, ReadOnlyMemory<byte> version,
        KeyValue[] headers)
    {
        Method = method;
        Path = path;
        Version = version;

        _query.Apply(query);
        _headers.Apply(headers);
    }

}
