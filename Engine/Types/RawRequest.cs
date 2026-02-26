using GenHTTP.Api.Draft.Protocol.Raw;

using Glyph11.Protocol;

namespace GenHTTP.Engine.Draft.Types;

using System;

public sealed class RawRequest : IRawRequest
{
    private bool _bodyObtained;
    
    private readonly RawRequestHeader _header;

    private IRawRequestHeader? _retainedHeader;

    public IRawRequestHeader Header
    {
        get
        {
            if (_bodyObtained)
            {
                if (_retainedHeader == null)
                {
                    throw new InvalidOperationException("Header information can not longer be accessed");
                }

                return _retainedHeader;
            }

            return _header;
        }
    }

    internal BinaryRequest Source { get; }

    public RawRequest()
    {
        Source = new();

        _header = new(this);
    }

    public IRawRequestBody? GetBody(HeaderAccess headerAccess, BodyAccess bodyAccess)
    {
        if (_bodyObtained)
        {
            throw new InvalidOperationException("Request body can only be fetched once.");
        }

        if (headerAccess == HeaderAccess.Retain)
        {
            
        }
        
        _bodyObtained = true;
    }

    public void Apply()
    {
        _header.Apply();

        _bodyObtained = false;
        _retainedHeader = null;
    }

}
