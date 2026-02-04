using GenHTTP.Api.Raw;

namespace GenHTTP.Engine.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private readonly RawHeaderCollection _headers;

    public ReadOnlyMemory<byte> Method { get; private set; }

    public ReadOnlyMemory<byte> Path { get; private set; }

    public ReadOnlyMemory<byte> Query { get; private set; }

    public ReadOnlyMemory<byte> Version { get; private set; }

    public IRawHeaderCollection Headers => _headers;

    public RawRequest()
    {
        _headers = new RawHeaderCollection();
    }

    public void Apply(
        ReadOnlyMemory<byte> method, ReadOnlyMemory<byte> path,
        ReadOnlyMemory<byte> query, ReadOnlyMemory<byte> version,
        RawHeader[] headers)
    {
        Method = method;
        Path = path;
        Query = query;
        Version = version;

        _headers.Apply(headers);
    }

}
