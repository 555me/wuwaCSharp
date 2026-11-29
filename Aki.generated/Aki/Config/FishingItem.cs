using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FishingItem : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConvertItemCache;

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

	public int Type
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

	public int Category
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

	public string Name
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

	public string Desc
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

	public string Pic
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Shap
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

	public int Quality
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TechLength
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

	public int SizeWeightLength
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

	public int Relation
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

	public int ChildRelation
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConvertItemLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool CanDelete
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DetectionUnlockCondition
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Time
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Color
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Sprite
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int IllustratedNum
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Reputation
	{
		get
		{
			int num = __p.__offset(48);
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

	public static FishingItem GetRootAsFishingItem(ByteBuffer _bb)
	{
		return GetRootAsFishingItem(_bb, default);
	}

	public static FishingItem GetRootAsFishingItem(ByteBuffer _bb, FishingItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FishingItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPicBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetPicArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int Tech(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTechBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetTechArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int Price(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPriceBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetPriceArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public IntArray? SizeWeight(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ConvertItem(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Area(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetAreaArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public Span<byte> GetColorBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetColorArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpriteBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetSpriteArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public int[] Area()
	{
		return GetAreaArray();
	}

	public IEnumerable<int> AreaIter()
	{
		int length = AreaLength;
		for (int i = 0; i < length; i++)
		{
			yield return Area(i);
		}
	}

	public Dictionary<int, int> ConvertItem()
	{
		return ConvertItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConvertItemIter()
	{
		int length = ConvertItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ConvertItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] Price()
	{
		return GetPriceArray();
	}

	public IEnumerable<int> PriceIter()
	{
		int length = PriceLength;
		for (int i = 0; i < length; i++)
		{
			yield return Price(i);
		}
	}

	public IntArray[] SizeWeight()
	{
		return SizeWeightIter().ToArray();
	}

	public IEnumerable<IntArray> SizeWeightIter()
	{
		int length = SizeWeightLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = SizeWeight(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] Tech()
	{
		return GetTechArray();
	}

	public IEnumerable<int> TechIter()
	{
		int length = TechLength;
		for (int i = 0; i < length; i++)
		{
			yield return Tech(i);
		}
	}

	public int? GetConvertItem(int key)
	{
		EnsureConvertItemCacheIfNeeded();
		if (!ConvertItemCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConvertItemCacheIfNeeded()
	{
		if (ConvertItemCache == null)
		{
			ConvertItemCache = ConvertItemIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConvertItemFrozenDict()
	{
		EnsureConvertItemCacheIfNeeded();
		return ConvertItemCache;
	}
}
