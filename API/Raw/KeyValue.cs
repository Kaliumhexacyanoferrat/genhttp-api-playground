public readonly struct KeyValue
{

    public readonly ReadOnlyMemory<byte> Name;

    public readonly ReadOnlyMemory<byte> Value;

    public KeyValue(ReadOnlyMemory<byte> name, ReadOnlyMemory<byte> value)
    {
        Name = name;
        Value = value;
    }

}
