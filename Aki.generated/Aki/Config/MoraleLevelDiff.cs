using Google.FlatBuffers;

namespace Aki.Config;

public struct MoraleLevelDiff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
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

	public int DamageRatio
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DropRatio
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 10000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MoraleLevelDiff GetRootAsMoraleLevelDiff(ByteBuffer _bb)
	{
		return GetRootAsMoraleLevelDiff(_bb, default);
	}

	public static MoraleLevelDiff GetRootAsMoraleLevelDiff(ByteBuffer _bb, MoraleLevelDiff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MoraleLevelDiff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
