namespace Google.FlatBuffers;

public struct Offset<T>(int value) where T : struct
{
	public int Value = value;
}
