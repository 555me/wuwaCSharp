using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BattlePassReward : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? FreeRewardCache;

	private FrozenDictionary<int, int>? PayRewardCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BattlePassId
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

	public int Level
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

	public int FreeRewardLength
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

	public int PayRewardLength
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

	public bool IsMilestone
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsRemind
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BattlePassReward GetRootAsBattlePassReward(ByteBuffer _bb)
	{
		return GetRootAsBattlePassReward(_bb, default);
	}

	public static BattlePassReward GetRootAsBattlePassReward(ByteBuffer _bb, BattlePassReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BattlePassReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? FreeReward(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PayReward(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> FreeReward()
	{
		return FreeRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FreeRewardIter()
	{
		int length = FreeRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FreeReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> PayReward()
	{
		return PayRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PayRewardIter()
	{
		int length = PayRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PayReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetFreeReward(int key)
	{
		EnsureFreeRewardCacheIfNeeded();
		if (!FreeRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPayReward(int key)
	{
		EnsurePayRewardCacheIfNeeded();
		if (!PayRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFreeRewardCacheIfNeeded()
	{
		if (FreeRewardCache == null)
		{
			FreeRewardCache = FreeRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePayRewardCacheIfNeeded()
	{
		if (PayRewardCache == null)
		{
			PayRewardCache = PayRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetFreeRewardFrozenDict()
	{
		EnsureFreeRewardCacheIfNeeded();
		return FreeRewardCache;
	}

	public FrozenDictionary<int, int> GetPayRewardFrozenDict()
	{
		EnsurePayRewardCacheIfNeeded();
		return PayRewardCache;
	}
}
