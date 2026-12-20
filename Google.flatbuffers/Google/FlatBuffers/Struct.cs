namespace Google.FlatBuffers;

public struct Struct
{
	public int bb_pos;

	public ByteBuffer bb;

	public Struct(int _i, ByteBuffer _bb)
	{
		this = default;
		bb = _bb;
		bb_pos = _i;
	}
}
