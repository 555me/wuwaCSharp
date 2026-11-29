using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GiftPackage : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ContentCache;

	private FrozenDictionary<int, int>? WeightCache;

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

	public GiftType Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return GiftType.Fixed;
			}
			return (GiftType)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public int ContentLength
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

	public int WeightLength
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

	public int AvailableNum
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

	public int ShowType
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

	public int CheckGoodsMethod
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GiftPackage GetRootAsGiftPackage(ByteBuffer _bb)
	{
		return GetRootAsGiftPackage(_bb, default);
	}

	public static GiftPackage GetRootAsGiftPackage(ByteBuffer _bb, GiftPackage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GiftPackage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Content(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Weight(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> Content()
	{
		return ContentIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ContentIter()
	{
		int length = ContentLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Content(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> Weight()
	{
		return WeightIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WeightIter()
	{
		int length = WeightLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Weight(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetContent(int key)
	{
		EnsureContentCacheIfNeeded();
		if (!ContentCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetWeight(int key)
	{
		EnsureWeightCacheIfNeeded();
		if (!WeightCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureContentCacheIfNeeded()
	{
		if (ContentCache == null)
		{
			ContentCache = ContentIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureWeightCacheIfNeeded()
	{
		if (WeightCache == null)
		{
			WeightCache = WeightIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetContentFrozenDict()
	{
		EnsureContentCacheIfNeeded();
		return ContentCache;
	}

	public FrozenDictionary<int, int> GetWeightFrozenDict()
	{
		EnsureWeightCacheIfNeeded();
		return WeightCache;
	}
}
