using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TowerSeasonReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int Difficulty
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

	public int RewardGroup
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TowerSeasonReward GetRootAsTowerSeasonReward(ByteBuffer _bb)
	{
		return GetRootAsTowerSeasonReward(_bb, default);
	}

	public static TowerSeasonReward GetRootAsTowerSeasonReward(ByteBuffer _bb, TowerSeasonReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TowerSeasonReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IntPair? Reward(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntPair[] Reward()
	{
		return RewardIter().ToArray();
	}

	public IEnumerable<IntPair> RewardIter()
	{
		int length = RewardLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = Reward(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
		}
	}
}
