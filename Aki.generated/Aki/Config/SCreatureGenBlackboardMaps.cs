using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SCreatureGenBlackboardMaps : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, bool>? MapBoolCache;

	private FrozenDictionary<string, int>? MapIntCache;

	private FrozenDictionary<string, string>? MapStringCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapStringLength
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

	public int MapIntLength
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

	public int MapBoolLength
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

	public static SCreatureGenBlackboardMaps GetRootAsSCreatureGenBlackboardMaps(ByteBuffer _bb)
	{
		return GetRootAsSCreatureGenBlackboardMaps(_bb, default);
	}

	public static SCreatureGenBlackboardMaps GetRootAsSCreatureGenBlackboardMaps(ByteBuffer _bb, SCreatureGenBlackboardMaps obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SCreatureGenBlackboardMaps __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringString? MapString(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringInt? MapInt(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringBool? MapBool(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringBool).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, bool> MapBool()
	{
		return MapBoolIter().ToDictionary((DicStringBool element) => element.Key, (DicStringBool element) => element.Value);
	}

	public IEnumerable<DicStringBool> MapBoolIter()
	{
		int length = MapBoolLength;
		for (int i = 0; i < length; i++)
		{
			DicStringBool? dicStringBool = MapBool(i);
			if (dicStringBool.HasValue)
			{
				yield return dicStringBool.Value;
			}
		}
	}

	public Dictionary<string, int> MapInt()
	{
		return MapIntIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> MapIntIter()
	{
		int length = MapIntLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = MapInt(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public Dictionary<string, string> MapString()
	{
		return MapStringIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> MapStringIter()
	{
		int length = MapStringLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = MapString(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public bool? GetMapBool(string key)
	{
		EnsureMapBoolCacheIfNeeded();
		if (!MapBoolCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetMapInt(string key)
	{
		EnsureMapIntCacheIfNeeded();
		if (!MapIntCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetMapString(string key)
	{
		EnsureMapStringCacheIfNeeded();
		if (!MapStringCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureMapBoolCacheIfNeeded()
	{
		if (MapBoolCache == null)
		{
			MapBoolCache = MapBoolIter().ToFrozenDictionary((DicStringBool kvp) => kvp.Key, (DicStringBool kvp) => kvp.Value);
		}
	}

	private void EnsureMapIntCacheIfNeeded()
	{
		if (MapIntCache == null)
		{
			MapIntCache = MapIntIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	private void EnsureMapStringCacheIfNeeded()
	{
		if (MapStringCache == null)
		{
			MapStringCache = MapStringIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, bool> GetMapBoolFrozenDict()
	{
		EnsureMapBoolCacheIfNeeded();
		return MapBoolCache;
	}

	public FrozenDictionary<string, int> GetMapIntFrozenDict()
	{
		EnsureMapIntCacheIfNeeded();
		return MapIntCache;
	}

	public FrozenDictionary<string, string> GetMapStringFrozenDict()
	{
		EnsureMapStringCacheIfNeeded();
		return MapStringCache;
	}
}
