using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GatherActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RewardItemCache;

	private FrozenDictionary<int, int>? SubmitItemCache;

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

	public int PlayTask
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

	public string TaskClue
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubmitItemLength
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

	public int Reward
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

	public int LocationEntityConfigId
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

	public int MarkId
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

	public int RewardItemLength
	{
		get
		{
			int num = __p.__offset(18);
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

	public static GatherActivity GetRootAsGatherActivity(ByteBuffer _bb)
	{
		return GetRootAsGatherActivity(_bb, default);
	}

	public static GatherActivity GetRootAsGatherActivity(ByteBuffer _bb, GatherActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GatherActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTaskClueBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTaskClueArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? SubmitItem(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RewardItem(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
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

	public Dictionary<int, int> SubmitItem()
	{
		return SubmitItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SubmitItemIter()
	{
		int length = SubmitItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SubmitItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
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

	public int? GetSubmitItem(int key)
	{
		EnsureSubmitItemCacheIfNeeded();
		if (!SubmitItemCache.TryGetValue(key, out var value))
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

	private void EnsureSubmitItemCacheIfNeeded()
	{
		if (SubmitItemCache == null)
		{
			SubmitItemCache = SubmitItemIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRewardItemFrozenDict()
	{
		EnsureRewardItemCacheIfNeeded();
		return RewardItemCache;
	}

	public FrozenDictionary<int, int> GetSubmitItemFrozenDict()
	{
		EnsureSubmitItemCacheIfNeeded();
		return SubmitItemCache;
	}
}
