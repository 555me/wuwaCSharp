using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchEventGroup : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ProtectCache;

	private FrozenDictionary<int, int>? RoundCache;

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

	public int ActivityId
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

	public int Group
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

	public int Period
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

	public int Rate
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

	public int EventLength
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

	public int RoundLength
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

	public int ProtectLength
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

	public static FloroRanchEventGroup GetRootAsFloroRanchEventGroup(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchEventGroup(_bb, default);
	}

	public static FloroRanchEventGroup GetRootAsFloroRanchEventGroup(ByteBuffer _bb, FloroRanchEventGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchEventGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Event(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEventBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetEventArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public DicIntInt? Round(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Protect(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] Event()
	{
		return GetEventArray();
	}

	public IEnumerable<int> EventIter()
	{
		int length = EventLength;
		for (int i = 0; i < length; i++)
		{
			yield return Event(i);
		}
	}

	public Dictionary<int, int> Protect()
	{
		return ProtectIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ProtectIter()
	{
		int length = ProtectLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Protect(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> Round()
	{
		return RoundIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RoundIter()
	{
		int length = RoundLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Round(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetProtect(int key)
	{
		EnsureProtectCacheIfNeeded();
		if (!ProtectCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRound(int key)
	{
		EnsureRoundCacheIfNeeded();
		if (!RoundCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureProtectCacheIfNeeded()
	{
		if (ProtectCache == null)
		{
			ProtectCache = ProtectIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRoundCacheIfNeeded()
	{
		if (RoundCache == null)
		{
			RoundCache = RoundIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetProtectFrozenDict()
	{
		EnsureProtectCacheIfNeeded();
		return ProtectCache;
	}

	public FrozenDictionary<int, int> GetRoundFrozenDict()
	{
		EnsureRoundCacheIfNeeded();
		return RoundCache;
	}
}
