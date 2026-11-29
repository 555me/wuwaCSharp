using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MapTravelConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? TabIconCache;

	private FrozenDictionary<int, string>? TabNameCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int MaxLevel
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

	public int ExpItemId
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

	public int FinalRewardId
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

	public int TabNameLength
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

	public int TabIconLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MapTravelConfig GetRootAsMapTravelConfig(ByteBuffer _bb)
	{
		return GetRootAsMapTravelConfig(_bb, default);
	}

	public static MapTravelConfig GetRootAsMapTravelConfig(ByteBuffer _bb, MapTravelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MapTravelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntString? TabName(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? TabIcon(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, string> TabIcon()
	{
		return TabIconIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TabIconIter()
	{
		int length = TabIconLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TabIcon(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> TabName()
	{
		return TabNameIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TabNameIter()
	{
		int length = TabNameLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TabName(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetTabIcon(int key)
	{
		EnsureTabIconCacheIfNeeded();
		if (!TabIconCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetTabName(int key)
	{
		EnsureTabNameCacheIfNeeded();
		if (!TabNameCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTabIconCacheIfNeeded()
	{
		if (TabIconCache == null)
		{
			TabIconCache = TabIconIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureTabNameCacheIfNeeded()
	{
		if (TabNameCache == null)
		{
			TabNameCache = TabNameIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetTabIconFrozenDict()
	{
		EnsureTabIconCacheIfNeeded();
		return TabIconCache;
	}

	public FrozenDictionary<int, string> GetTabNameFrozenDict()
	{
		EnsureTabNameCacheIfNeeded();
		return TabNameCache;
	}
}
