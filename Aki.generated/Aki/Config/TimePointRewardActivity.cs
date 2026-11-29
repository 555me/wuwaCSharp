using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TimePointRewardActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RewardItemCache;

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

	public int ActivityId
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

	public int RewardItemLength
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

	public int RewardsLength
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

	public static TimePointRewardActivity GetRootAsTimePointRewardActivity(ByteBuffer _bb)
	{
		return GetRootAsTimePointRewardActivity(_bb, default);
	}

	public static TimePointRewardActivity GetRootAsTimePointRewardActivity(ByteBuffer _bb, TimePointRewardActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TimePointRewardActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? RewardItem(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntPair? Rewards(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> RewardItem()
	{
		return RewardItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RewardItemIter()
	{
		int length = RewardItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RewardItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntPair[] Rewards()
	{
		return RewardsIter().ToArray();
	}

	public IEnumerable<IntPair> RewardsIter()
	{
		int length = RewardsLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = Rewards(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
		}
	}

	public int? GetRewardItem(int key)
	{
		EnsureRewardItemCacheIfNeeded();
		if (!RewardItemCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRewardItemCacheIfNeeded()
	{
		if (RewardItemCache == null)
		{
			RewardItemCache = RewardItemIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRewardItemFrozenDict()
	{
		EnsureRewardItemCacheIfNeeded();
		return RewardItemCache;
	}
}
