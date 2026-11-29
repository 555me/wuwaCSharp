using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DrinksOrnament : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? LocationCache;

	private FrozenDictionary<int, IntArray>? RotationCache;

	private FrozenDictionary<int, int>? ScaleCache;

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

	public string Name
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

	public string Icon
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

	public string Mesh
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

	public int ScaleLength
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

	public int LocationLength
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

	public int RotationLength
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

	public int MeshTagId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DrinksOrnament GetRootAsDrinksOrnament(ByteBuffer _bb)
	{
		return GetRootAsDrinksOrnament(_bb, default);
	}

	public static DrinksOrnament GetRootAsDrinksOrnament(ByteBuffer _bb, DrinksOrnament obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DrinksOrnament __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public DicIntInt? Scale(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? Location(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntIntArray? Rotation(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, IntArray> Location()
	{
		return LocationIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> LocationIter()
	{
		int length = LocationLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = Location(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, IntArray> Rotation()
	{
		return RotationIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> RotationIter()
	{
		int length = RotationLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = Rotation(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public Dictionary<int, int> Scale()
	{
		return ScaleIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ScaleIter()
	{
		int length = ScaleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Scale(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public IntArray? GetLocation(int key)
	{
		EnsureLocationCacheIfNeeded();
		if (!LocationCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public IntArray? GetRotation(int key)
	{
		EnsureRotationCacheIfNeeded();
		if (!RotationCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetScale(int key)
	{
		EnsureScaleCacheIfNeeded();
		if (!ScaleCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureLocationCacheIfNeeded()
	{
		if (LocationCache == null)
		{
			LocationCache = LocationIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureRotationCacheIfNeeded()
	{
		if (RotationCache == null)
		{
			RotationCache = RotationIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	private void EnsureScaleCacheIfNeeded()
	{
		if (ScaleCache == null)
		{
			ScaleCache = ScaleIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetLocationFrozenDict()
	{
		EnsureLocationCacheIfNeeded();
		return LocationCache;
	}

	public FrozenDictionary<int, IntArray> GetRotationFrozenDict()
	{
		EnsureRotationCacheIfNeeded();
		return RotationCache;
	}

	public FrozenDictionary<int, int> GetScaleFrozenDict()
	{
		EnsureScaleCacheIfNeeded();
		return ScaleCache;
	}
}
