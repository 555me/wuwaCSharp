using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FishingEntrust : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? EntrustRewardCache;

	private FrozenDictionary<int, int>? EntrustTargetCache;

	private FrozenDictionary<int, string>? TargetDesTextCache;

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

	public string Name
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

	public bool IsNight
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Desc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PreviewItem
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

	public int Star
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

	public int EntrustType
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

	public int EntrustPool
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockCondition
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntrustTargetLength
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

	public int EntrustDestination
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

	public int EntrustRewardLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AccessPath
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TargetDesTextLength
	{
		get
		{
			int num = __p.__offset(30);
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

	public static FishingEntrust GetRootAsFishingEntrust(ByteBuffer _bb)
	{
		return GetRootAsFishingEntrust(_bb, default);
	}

	public static FishingEntrust GetRootAsFishingEntrust(ByteBuffer _bb, FishingEntrust obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FishingEntrust __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public DicIntInt? EntrustTarget(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? EntrustReward(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TargetDesText(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> EntrustReward()
	{
		return EntrustRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> EntrustRewardIter()
	{
		int length = EntrustRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = EntrustReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> EntrustTarget()
	{
		return EntrustTargetIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> EntrustTargetIter()
	{
		int length = EntrustTargetLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = EntrustTarget(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> TargetDesText()
	{
		return TargetDesTextIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TargetDesTextIter()
	{
		int length = TargetDesTextLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TargetDesText(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int? GetEntrustReward(int key)
	{
		EnsureEntrustRewardCacheIfNeeded();
		if (!EntrustRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetEntrustTarget(int key)
	{
		EnsureEntrustTargetCacheIfNeeded();
		if (!EntrustTargetCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetTargetDesText(int key)
	{
		EnsureTargetDesTextCacheIfNeeded();
		if (!TargetDesTextCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureEntrustRewardCacheIfNeeded()
	{
		if (EntrustRewardCache == null)
		{
			EntrustRewardCache = EntrustRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureEntrustTargetCacheIfNeeded()
	{
		if (EntrustTargetCache == null)
		{
			EntrustTargetCache = EntrustTargetIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureTargetDesTextCacheIfNeeded()
	{
		if (TargetDesTextCache == null)
		{
			TargetDesTextCache = TargetDesTextIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetEntrustRewardFrozenDict()
	{
		EnsureEntrustRewardCacheIfNeeded();
		return EntrustRewardCache;
	}

	public FrozenDictionary<int, int> GetEntrustTargetFrozenDict()
	{
		EnsureEntrustTargetCacheIfNeeded();
		return EntrustTargetCache;
	}

	public FrozenDictionary<int, string> GetTargetDesTextFrozenDict()
	{
		EnsureTargetDesTextCacheIfNeeded();
		return TargetDesTextCache;
	}
}
