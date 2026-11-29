using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ShopFixed : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? OriginalPriceCache;

	private FrozenDictionary<int, int>? PriceCache;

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

	public int ShopId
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

	public int SortIndex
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

	public int ItemId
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

	public int ItemNum
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CondId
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

	public int VisableCondition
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

	public int DisableCondition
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

	public int LimitNum
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OriginalPriceLength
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

	public int PriceLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool Show
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Label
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

	public string SwitchText
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PurchaseText
	{
		get
		{
			int num = __p.__offset(32);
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

	public static ShopFixed GetRootAsShopFixed(ByteBuffer _bb)
	{
		return GetRootAsShopFixed(_bb, default);
	}

	public static ShopFixed GetRootAsShopFixed(ByteBuffer _bb, ShopFixed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ShopFixed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? OriginalPrice(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Price(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetLabelBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetLabelArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSwitchTextBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetSwitchTextArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPurchaseTextBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetPurchaseTextArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> OriginalPrice()
	{
		return OriginalPriceIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> OriginalPriceIter()
	{
		int length = OriginalPriceLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = OriginalPrice(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> Price()
	{
		return PriceIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PriceIter()
	{
		int length = PriceLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Price(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetOriginalPrice(int key)
	{
		EnsureOriginalPriceCacheIfNeeded();
		if (!OriginalPriceCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPrice(int key)
	{
		EnsurePriceCacheIfNeeded();
		if (!PriceCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureOriginalPriceCacheIfNeeded()
	{
		if (OriginalPriceCache == null)
		{
			OriginalPriceCache = OriginalPriceIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePriceCacheIfNeeded()
	{
		if (PriceCache == null)
		{
			PriceCache = PriceIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetOriginalPriceFrozenDict()
	{
		EnsureOriginalPriceCacheIfNeeded();
		return OriginalPriceCache;
	}

	public FrozenDictionary<int, int> GetPriceFrozenDict()
	{
		EnsurePriceCacheIfNeeded();
		return PriceCache;
	}
}
