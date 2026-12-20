using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabInfiniteModeData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StandbyItemPoolLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RefreshIntervalCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int StageConfigsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ScoreRewardsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDollGrabInfiniteScoreReward? ScoreReward
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabInfiniteScoreReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int UnlockConditionGroupId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDollGrabInfiniteModeData GetRootAsIDollGrabInfiniteModeData(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabInfiniteModeData(_bb, default);
	}

	public static IDollGrabInfiniteModeData GetRootAsIDollGrabInfiniteModeData(ByteBuffer _bb, IDollGrabInfiniteModeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabInfiniteModeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDollGrabStandbyPoolItem? StandbyItemPool(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabStandbyPoolItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IDollGrabInfiniteStageConfig? StageConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabInfiniteStageConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IDollGrabInfiniteScoreReward? ScoreRewards(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabInfiniteScoreReward).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
