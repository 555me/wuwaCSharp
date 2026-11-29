using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomRarity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? PolishCostCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Rare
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

	public int Cost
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

	public string Desc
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

	public int PolishCostLength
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

	public static PhantomRarity GetRootAsPhantomRarity(ByteBuffer _bb)
	{
		return GetRootAsPhantomRarity(_bb, default);
	}

	public static PhantomRarity GetRootAsPhantomRarity(ByteBuffer _bb, PhantomRarity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomRarity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? PolishCost(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> PolishCost()
	{
		return PolishCostIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PolishCostIter()
	{
		int length = PolishCostLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PolishCost(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetPolishCost(int key)
	{
		EnsurePolishCostCacheIfNeeded();
		if (!PolishCostCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsurePolishCostCacheIfNeeded()
	{
		if (PolishCostCache == null)
		{
			PolishCostCache = PolishCostIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetPolishCostFrozenDict()
	{
		EnsurePolishCostCacheIfNeeded();
		return PolishCostCache;
	}
}
