using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueRandomGood : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, int>? GoodsPoolWeightCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GoodsPoolWeightLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Discount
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RogueRandomGood GetRootAsRogueRandomGood(ByteBuffer _bb)
	{
		return GetRootAsRogueRandomGood(_bb, default);
	}

	public static RogueRandomGood GetRootAsRogueRandomGood(ByteBuffer _bb, RogueRandomGood obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueRandomGood __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringInt? GoodsPoolWeight(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, int> GoodsPoolWeight()
	{
		return GoodsPoolWeightIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> GoodsPoolWeightIter()
	{
		int length = GoodsPoolWeightLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = GoodsPoolWeight(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int? GetGoodsPoolWeight(string key)
	{
		EnsureGoodsPoolWeightCacheIfNeeded();
		if (!GoodsPoolWeightCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureGoodsPoolWeightCacheIfNeeded()
	{
		if (GoodsPoolWeightCache == null)
		{
			GoodsPoolWeightCache = GoodsPoolWeightIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, int> GetGoodsPoolWeightFrozenDict()
	{
		EnsureGoodsPoolWeightCacheIfNeeded();
		return GoodsPoolWeightCache;
	}
}
