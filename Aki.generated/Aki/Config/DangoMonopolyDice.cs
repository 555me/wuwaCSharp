using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoMonopolyDice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DiceNum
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoMonopolyDice GetRootAsDangoMonopolyDice(ByteBuffer _bb)
	{
		return GetRootAsDangoMonopolyDice(_bb, default);
	}

	public static DangoMonopolyDice GetRootAsDangoMonopolyDice(ByteBuffer _bb, DangoMonopolyDice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoMonopolyDice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
