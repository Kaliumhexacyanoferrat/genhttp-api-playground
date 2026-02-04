namespace GenHTTP.Api.Raw;

public interface IRawRequest
{

    ReadOnlyMemory<byte> Method { get; }

    ReadOnlyMemory<byte> Path { get; }

    IKeyValueList Query { get; }

    ReadOnlyMemory<byte> Version { get; }

    IKeyValueList Headers { get; }

}
