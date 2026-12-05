using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlRound : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ShopPoolWeightCache;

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

	public int OpponentsLength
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

	public int RewardCoin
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

	public int ShopPoolWeightLength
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

	public int PointShopItemLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShopGridCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShopEvtGridCount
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

	public int ShopRateListLength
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

	public string ShopRateDesc
	{
		get
		{
			int num = __p.__offset(20);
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

	public static DangoBrawlRound GetRootAsDangoBrawlRound(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlRound(_bb, default);
	}

	public static DangoBrawlRound GetRootAsDangoBrawlRound(ByteBuffer _bb, DangoBrawlRound obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlRound __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IntArray? Opponents(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ShopPoolWeight(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntArray? PointShopItem(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float ShopRateList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetShopRateListBytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetShopRateListArray()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public Span<byte> GetShopRateDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetShopRateDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public IntArray[] Opponents()
	{
		return OpponentsIter().ToArray();
	}

	public IEnumerable<IntArray> OpponentsIter()
	{
		int length = OpponentsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = Opponents(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public IntArray[] PointShopItem()
	{
		return PointShopItemIter().ToArray();
	}

	public IEnumerable<IntArray> PointShopItemIter()
	{
		int length = PointShopItemLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = PointShopItem(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public Dictionary<int, int> ShopPoolWeight()
	{
		return ShopPoolWeightIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ShopPoolWeightIter()
	{
		int length = ShopPoolWeightLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ShopPoolWeight(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public float[] ShopRateList()
	{
		return GetShopRateListArray();
	}

	public IEnumerable<float> ShopRateListIter()
	{
		int length = ShopRateListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRateList(i);
		}
	}

	public int? GetShopPoolWeight(int key)
	{
		EnsureShopPoolWeightCacheIfNeeded();
		if (!ShopPoolWeightCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureShopPoolWeightCacheIfNeeded()
	{
		if (ShopPoolWeightCache == null)
		{
			ShopPoolWeightCache = ShopPoolWeightIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetShopPoolWeightFrozenDict()
	{
		EnsureShopPoolWeightCacheIfNeeded();
		return ShopPoolWeightCache;
	}
}
