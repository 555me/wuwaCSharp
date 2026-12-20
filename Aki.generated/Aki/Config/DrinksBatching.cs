using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksBatching : IFlatbufferObject
{
	private Table __p;

	private Dictionary<int, int>? FlavorCache;

	private Dictionary<int, int>? HeighScaleMapCache;

	private Dictionary<int, IntArray>? PosOnLiquid1Cache;

	private Dictionary<int, IntArray>? PosOnLiquid2Cache;

	private Dictionary<int, int>? PosScaleMapCache;

	private Dictionary<int, int>? ScaleMapCache;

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

	public string Icon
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

	public string Name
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

	public int FlavorLength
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

	public int MeshTagId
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

	public int ScaleMapLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HeighScaleMapLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PosScaleMapLength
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

	public int PosOnLiquid1Length
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PosOnLiquid2Length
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DrinksBatching GetRootAsDrinksBatching(ByteBuffer _bb)
	{
		return GetRootAsDrinksBatching(_bb, default);
	}

	public static DrinksBatching GetRootAsDrinksBatching(ByteBuffer _bb, DrinksBatching obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksBatching __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? Flavor(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ScaleMap(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? HeighScaleMap(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PosScaleMap(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? PosOnLiquid1(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? PosOnLiquid2(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> Flavor()
	{
		return FlavorIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FlavorIter()
	{
		int length = FlavorLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Flavor(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> HeighScaleMap()
	{
		return HeighScaleMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> HeighScaleMapIter()
	{
		int length = HeighScaleMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = HeighScaleMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, IntArray> PosOnLiquid1()
	{
		return PosOnLiquid1Iter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> PosOnLiquid1Iter()
	{
		int length = PosOnLiquid1Length;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = PosOnLiquid1(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, IntArray> PosOnLiquid2()
	{
		return PosOnLiquid2Iter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> PosOnLiquid2Iter()
	{
		int length = PosOnLiquid2Length;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = PosOnLiquid2(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, int> PosScaleMap()
	{
		return PosScaleMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PosScaleMapIter()
	{
		int length = PosScaleMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PosScaleMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> ScaleMap()
	{
		return ScaleMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ScaleMapIter()
	{
		int length = ScaleMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ScaleMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetFlavor(int key)
	{
		EnsureFlavorCacheIfNeeded();
		if (!FlavorCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetHeighScaleMap(int key)
	{
		EnsureHeighScaleMapCacheIfNeeded();
		if (!HeighScaleMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetPosOnLiquid1(int key)
	{
		EnsurePosOnLiquid1CacheIfNeeded();
		if (!PosOnLiquid1Cache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetPosOnLiquid2(int key)
	{
		EnsurePosOnLiquid2CacheIfNeeded();
		if (!PosOnLiquid2Cache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPosScaleMap(int key)
	{
		EnsurePosScaleMapCacheIfNeeded();
		if (!PosScaleMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetScaleMap(int key)
	{
		EnsureScaleMapCacheIfNeeded();
		if (!ScaleMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFlavorCacheIfNeeded()
	{
		if (FlavorCache == null)
		{
			FlavorCache = FlavorIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureHeighScaleMapCacheIfNeeded()
	{
		if (HeighScaleMapCache == null)
		{
			HeighScaleMapCache = HeighScaleMapIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePosOnLiquid1CacheIfNeeded()
	{
		if (PosOnLiquid1Cache == null)
		{
			PosOnLiquid1Cache = PosOnLiquid1Iter().ToDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsurePosOnLiquid2CacheIfNeeded()
	{
		if (PosOnLiquid2Cache == null)
		{
			PosOnLiquid2Cache = PosOnLiquid2Iter().ToDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsurePosScaleMapCacheIfNeeded()
	{
		if (PosScaleMapCache == null)
		{
			PosScaleMapCache = PosScaleMapIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureScaleMapCacheIfNeeded()
	{
		if (ScaleMapCache == null)
		{
			ScaleMapCache = ScaleMapIter().ToDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}
}
