namespace GenHTTP.Api.Raw;

public interface IRawHeaderCollection
{

    int Count { get; }

    RawHeader this[int index] { get; }

}
