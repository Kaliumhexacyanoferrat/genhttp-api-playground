namespace GenHTTP.Api.Draft.Protocol.Raw;

public interface IRawRequestTarget
{

    ReadOnlyMemory<byte>? Current { get; }

    int CurrentHash { get; }

    void Advance(int segments = 1);

    void Reset();

}
