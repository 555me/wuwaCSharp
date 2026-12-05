using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FishingDelivery : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? NeedItemsCache;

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

	public int NeedItemsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FishingDelivery GetRootAsFishingDelivery(ByteBuffer _bb)
	{
		return GetRootAsFishingDelivery(_bb, default);
	}

	public static FishingDelivery GetRootAsFishingDelivery(ByteBuffer _bb, FishingDelivery obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FishingDelivery __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntIntArray? NeedItems(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, IntArray> NeedItems()
	{
		return NeedItemsIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> NeedItemsIter()
	{
		int length = NeedItemsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = NeedItems(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public IntArray? GetNeedItems(int key)
	{
		EnsureNeedItemsCacheIfNeeded();
		if (!NeedItemsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureNeedItemsCacheIfNeeded()
	{
		if (NeedItemsCache == null)
		{
			NeedItemsCache = NeedItemsIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetNeedItemsFrozenDict()
	{
		EnsureNeedItemsCacheIfNeeded();
		return NeedItemsCache;
	}
}
