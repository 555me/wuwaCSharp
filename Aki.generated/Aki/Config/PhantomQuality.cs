using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomQuality : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? IdentifyCostCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Quality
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

	public int LevelLimit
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

	public int SlotUnlockLevelLength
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

	public int IdentifyCostLength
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

	public int IdentifyCoin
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

	public string QualitySprite
	{
		get
		{
			int num = __p.__offset(14);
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

	public static PhantomQuality GetRootAsPhantomQuality(ByteBuffer _bb)
	{
		return GetRootAsPhantomQuality(_bb, default);
	}

	public static PhantomQuality GetRootAsPhantomQuality(ByteBuffer _bb, PhantomQuality obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomQuality __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SlotUnlockLevel(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSlotUnlockLevelBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetSlotUnlockLevelArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? IdentifyCost(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetQualitySpriteBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetQualitySpriteArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> IdentifyCost()
	{
		return IdentifyCostIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> IdentifyCostIter()
	{
		int length = IdentifyCostLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = IdentifyCost(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] SlotUnlockLevel()
	{
		return GetSlotUnlockLevelArray();
	}

	public IEnumerable<int> SlotUnlockLevelIter()
	{
		int length = SlotUnlockLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return SlotUnlockLevel(i);
		}
	}

	public int? GetIdentifyCost(int key)
	{
		EnsureIdentifyCostCacheIfNeeded();
		if (!IdentifyCostCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureIdentifyCostCacheIfNeeded()
	{
		if (IdentifyCostCache == null)
		{
			IdentifyCostCache = IdentifyCostIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetIdentifyCostFrozenDict()
	{
		EnsureIdentifyCostCacheIfNeeded();
		return IdentifyCostCache;
	}
}
