namespace GenHTTP.Api.Raw;

public interface IRawHeaderCollection
{

    int Count { get; }

    (ReadOnlyMemory<byte> Name, ReadOnlyMemory<byte> Value) this[int index] { get; }

}
