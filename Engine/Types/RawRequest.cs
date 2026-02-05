using GenHTTP.Api.Draft.Protocol.Raw;

namespace GenHTTP.Engine.Draft.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private readonly RawKeyValueList _headers, _query;

    private readonly RawRequestTarget _target;

    public ReadOnlyMemory<byte> Method { get; private set; }

    public ReadOnlyMemory<byte> Path { get; private set; }

    public IRawRequestTarget Target => _target;

    public IRawKeyValueList Query => _query;

    public ReadOnlyMemory<byte> Version { get; private set; }

    public IRawKeyValueList Headers => _headers;

    public RawRequest()
    {
        _headers = new RawKeyValueList();
        _query = new RawKeyValueList();
        _target = new RawRequestTarget();
    }

    public void Apply(
        ReadOnlyMemory<byte> method, ReadOnlyMemory<byte> path,
        KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[] query, ReadOnlyMemory<byte> version,
        KeyValuePair<ReadOnlyMemory<byte>, ReadOnlyMemory<byte>>[] headers)
    {
        Method = method;
        Path = path;
        Version = version;

        _query.Apply(query);
        _headers.Apply(headers);

        _target.Apply(path);
    }

}
