using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct IntIntMap : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? MapIntIntCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapIntIntLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IntIntMap GetRootAsIntIntMap(ByteBuffer _bb)
	{
		return GetRootAsIntIntMap(_bb, default);
	}

	public static IntIntMap GetRootAsIntIntMap(ByteBuffer _bb, IntIntMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IntIntMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? MapIntInt(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> MapIntInt()
	{
		return MapIntIntIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MapIntIntIter()
	{
		int length = MapIntIntLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MapIntInt(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetMapIntInt(int key)
	{
		EnsureMapIntIntCacheIfNeeded();
		if (!MapIntIntCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureMapIntIntCacheIfNeeded()
	{
		if (MapIntIntCache == null)
		{
			MapIntIntCache = MapIntIntIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetMapIntIntFrozenDict()
	{
		EnsureMapIntIntCacheIfNeeded();
		return MapIntIntCache;
	}
}
