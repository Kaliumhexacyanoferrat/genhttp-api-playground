using GenHTTP.Api.Draft.Protocol.Raw;

using Glyph11.Protocol;

namespace GenHTTP.Engine.Draft.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private readonly RawRequestHeader _header;

    public IRawRequestHeader Header => _header;

    internal BinaryRequest Source { get; }

    public RawRequest()
    {
        Source = new();

        _header = new(this);
    }

    public IRawRequestBody? GetBody(HeaderAccess headerAccess, BodyAccess bodyAccess) => throw new NotImplementedException();

    public void Apply()
    {
        _header.Apply();
    }

}
