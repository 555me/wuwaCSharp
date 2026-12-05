using Google.FlatBuffers;

namespace Aki.Config;

public struct DicIntLong54 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public long Value
	{
		get
		{
			int num = __p.__offset(6);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DicIntLong54 GetRootAsDicIntLong54(ByteBuffer _bb)
	{
		return GetRootAsDicIntLong54(_bb, default);
	}

	public static DicIntLong54 GetRootAsDicIntLong54(ByteBuffer _bb, DicIntLong54 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DicIntLong54 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
