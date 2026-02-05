using GenHTTP.Api.Draft.Protocol.Raw;

using Glyph11.ProprietaryCollections;
using Glyph11.Protocol;

namespace GenHTTP.Engine.Draft.Types;

using System;

public sealed class RawRequest : IRawRequest, IBinaryRequest
{
    private readonly RawKeyValueList _headers, _query;

    private readonly RawRequestTarget _target;

    public ReadOnlyMemory<byte> Method { get; set; }

    public ReadOnlyMemory<byte> Path => Route;

    public ReadOnlyMemory<byte> Route { get; set; }

    public IRawRequestTarget Target => _target;

    public ReadOnlyMemory<byte> Version { get; set; }

    IRawKeyValueList IRawRequest.Headers => _headers;

    IRawKeyValueList IRawRequest.Query => _query;

    IKeyValueList IBinaryRequest.Headers => _headers;

    IKeyValueList IBinaryRequest.QueryParameters => _query;

    public ReadOnlyMemory<byte> Body { get; set; }

    public RawRequest()
    {
        _headers = new RawKeyValueList();
        _query = new RawKeyValueList();
        _target = new RawRequestTarget();
    }

    public void Reset()
    {
        _query.Clear();
        _headers.Clear();
    }

    public void Apply()
    {
        _target.Apply(Path);
    }

}
