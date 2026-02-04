namespace GenHTTP.Api.Raw;

public interface IKeyValueList
{

    int Count { get; }

    KeyValue this[int index] { get; }

}
