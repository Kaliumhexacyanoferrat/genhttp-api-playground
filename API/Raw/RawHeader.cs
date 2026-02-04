public readonly struct RawHeader
{
    public readonly ReadOnlyMemory<byte> Name;
    public readonly ReadOnlyMemory<byte> Value;

    public RawHeader(ReadOnlyMemory<byte> name, ReadOnlyMemory<byte> value)
    {
        Name = name;
        Value = value;
    }
}
