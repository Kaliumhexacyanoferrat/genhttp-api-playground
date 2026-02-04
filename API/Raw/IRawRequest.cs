using System.Buffers;

namespace GenHTTP.Api.Raw;

public interface IRawRequest
{

    ReadOnlyMemory<byte> Method { get; }

    ReadOnlyMemory<byte> Path { get; }

    ReadOnlyMemory<byte> Query { get; }

    ReadOnlyMemory<byte> Version { get; }

    IRawHeaderCollection Headers { get; }

}
