using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BattlePass : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? FreeRecurringRewardCache;

	private FrozenDictionary<int, int>? PayRecurringRewardCache;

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

	public int InitialLevel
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

	public int BattlePassRewardId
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

	public int LevelLimit
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LevelUpExp
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConsumeId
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

	public int ConsumeCount
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsRecurringLevel
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FreeRecurringRewardLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PayRecurringRewardLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecurringLevelExp
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeekExpLimit
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ExclusiveRewardPath
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BattlePass GetRootAsBattlePass(ByteBuffer _bb)
	{
		return GetRootAsBattlePass(_bb, default);
	}

	public static BattlePass GetRootAsBattlePass(ByteBuffer _bb, BattlePass obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BattlePass __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? FreeRecurringReward(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PayRecurringReward(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetExclusiveRewardPathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetExclusiveRewardPathArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> FreeRecurringReward()
	{
		return FreeRecurringRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FreeRecurringRewardIter()
	{
		int length = FreeRecurringRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FreeRecurringReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> PayRecurringReward()
	{
		return PayRecurringRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PayRecurringRewardIter()
	{
		int length = PayRecurringRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PayRecurringReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetFreeRecurringReward(int key)
	{
		EnsureFreeRecurringRewardCacheIfNeeded();
		if (!FreeRecurringRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPayRecurringReward(int key)
	{
		EnsurePayRecurringRewardCacheIfNeeded();
		if (!PayRecurringRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFreeRecurringRewardCacheIfNeeded()
	{
		if (FreeRecurringRewardCache == null)
		{
			FreeRecurringRewardCache = FreeRecurringRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePayRecurringRewardCacheIfNeeded()
	{
		if (PayRecurringRewardCache == null)
		{
			PayRecurringRewardCache = PayRecurringRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetFreeRecurringRewardFrozenDict()
	{
		EnsureFreeRecurringRewardCacheIfNeeded();
		return FreeRecurringRewardCache;
	}

	public FrozenDictionary<int, int> GetPayRecurringRewardFrozenDict()
	{
		EnsurePayRecurringRewardCacheIfNeeded();
		return PayRecurringRewardCache;
	}
}
