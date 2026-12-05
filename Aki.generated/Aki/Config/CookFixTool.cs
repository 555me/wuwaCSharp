using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CookFixTool : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ItemsCache;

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

	public string Description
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

	public int ItemsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static CookFixTool GetRootAsCookFixTool(ByteBuffer _bb)
	{
		return GetRootAsCookFixTool(_bb, default);
	}

	public static CookFixTool GetRootAsCookFixTool(ByteBuffer _bb, CookFixTool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CookFixTool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicIntInt? Items(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> Items()
	{
		return ItemsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ItemsIter()
	{
		int length = ItemsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Items(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetItems(int key)
	{
		EnsureItemsCacheIfNeeded();
		if (!ItemsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureItemsCacheIfNeeded()
	{
		if (ItemsCache == null)
		{
			ItemsCache = ItemsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetItemsFrozenDict()
	{
		EnsureItemsCacheIfNeeded();
		return ItemsCache;
	}
}
