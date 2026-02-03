namespace GenHTTP.Api.Raw;

public interface IRawRequest
{

    ReadOnlySpan<byte> Method { get; }

    ReadOnlySpan<byte> Path { get; }

    ReadOnlySpan<byte> Query { get; }

    ReadOnlySpan<byte> Version { get; }

    IRawHeaderCollection Headers { get; }

}
