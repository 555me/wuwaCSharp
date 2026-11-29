using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueInst : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? HotEntryUnlockCondCache;

	private FrozenDictionary<int, string>? UnlockTipsCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InstId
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

	public int FirstReadEntrysLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HotEntryUnlockCondLength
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

	public int UnlockTipsLength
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

	public string InstIcon
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SpecialBossIndex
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueInst GetRootAsRogueInst(ByteBuffer _bb)
	{
		return GetRootAsRogueInst(_bb, default);
	}

	public static RogueInst GetRootAsRogueInst(ByteBuffer _bb, RogueInst obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueInst __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FirstReadEntrys(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFirstReadEntrysBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetFirstReadEntrysArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntIntArray? HotEntryUnlockCond(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? UnlockTips(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetInstIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetInstIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int[] FirstReadEntrys()
	{
		return GetFirstReadEntrysArray();
	}

	public IEnumerable<int> FirstReadEntrysIter()
	{
		int length = FirstReadEntrysLength;
		for (int i = 0; i < length; i++)
		{
			yield return FirstReadEntrys(i);
		}
	}

	public Dictionary<int, IntArray> HotEntryUnlockCond()
	{
		return HotEntryUnlockCondIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> HotEntryUnlockCondIter()
	{
		int length = HotEntryUnlockCondLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = HotEntryUnlockCond(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, string> UnlockTips()
	{
		return UnlockTipsIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> UnlockTipsIter()
	{
		int length = UnlockTipsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = UnlockTips(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public IntArray? GetHotEntryUnlockCond(int key)
	{
		EnsureHotEntryUnlockCondCacheIfNeeded();
		if (!HotEntryUnlockCondCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetUnlockTips(int key)
	{
		EnsureUnlockTipsCacheIfNeeded();
		if (!UnlockTipsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureHotEntryUnlockCondCacheIfNeeded()
	{
		if (HotEntryUnlockCondCache == null)
		{
			HotEntryUnlockCondCache = HotEntryUnlockCondIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureUnlockTipsCacheIfNeeded()
	{
		if (UnlockTipsCache == null)
		{
			UnlockTipsCache = UnlockTipsIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetHotEntryUnlockCondFrozenDict()
	{
		EnsureHotEntryUnlockCondCacheIfNeeded();
		return HotEntryUnlockCondCache;
	}

	public FrozenDictionary<int, string> GetUnlockTipsFrozenDict()
	{
		EnsureUnlockTipsCacheIfNeeded();
		return UnlockTipsCache;
	}
}
