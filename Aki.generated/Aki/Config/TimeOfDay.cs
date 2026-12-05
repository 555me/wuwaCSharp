using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TimeOfDay : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? StateSpanCache;

	private FrozenDictionary<int, string>? TimePresetCache;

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

	public int InitTime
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

	public int Rate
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

	public int StateSpanLength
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

	public int A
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

	public int V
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

	public int BanTagLength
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

	public int TimePresetLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TimeOfDay GetRootAsTimeOfDay(ByteBuffer _bb)
	{
		return GetRootAsTimeOfDay(_bb, default);
	}

	public static TimeOfDay GetRootAsTimeOfDay(ByteBuffer _bb, TimeOfDay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TimeOfDay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? StateSpan(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string BanTag(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntString? TimePreset(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string[] BanTag()
	{
		return BanTagIter().ToArray();
	}

	public IEnumerable<string> BanTagIter()
	{
		int length = BanTagLength;
		for (int i = 0; i < length; i++)
		{
			string text = BanTag(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> StateSpan()
	{
		return StateSpanIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> StateSpanIter()
	{
		int length = StateSpanLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = StateSpan(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> TimePreset()
	{
		return TimePresetIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TimePresetIter()
	{
		int length = TimePresetLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TimePreset(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int? GetStateSpan(int key)
	{
		EnsureStateSpanCacheIfNeeded();
		if (!StateSpanCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetTimePreset(int key)
	{
		EnsureTimePresetCacheIfNeeded();
		if (!TimePresetCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureStateSpanCacheIfNeeded()
	{
		if (StateSpanCache == null)
		{
			StateSpanCache = StateSpanIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureTimePresetCacheIfNeeded()
	{
		if (TimePresetCache == null)
		{
			TimePresetCache = TimePresetIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetStateSpanFrozenDict()
	{
		EnsureStateSpanCacheIfNeeded();
		return StateSpanCache;
	}

	public FrozenDictionary<int, string> GetTimePresetFrozenDict()
	{
		EnsureTimePresetCacheIfNeeded();
		return TimePresetCache;
	}
}
