using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct HonamiStoryDangerLevel : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConsumeItemsCache;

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

	public int Level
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

	public int MonsterEnhanceLevel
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

	public int ConsumeItemsLength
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

	public int SafeLeavePrice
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

	public int AddDropLevel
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

	public int DangerLv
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

	public int PollutionGroup
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LvShow
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FallQuaId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int HightQuality
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BoZaiTalk
	{
		get
		{
			int num = __p.__offset(28);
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

	public static HonamiStoryDangerLevel GetRootAsHonamiStoryDangerLevel(ByteBuffer _bb)
	{
		return GetRootAsHonamiStoryDangerLevel(_bb, default);
	}

	public static HonamiStoryDangerLevel GetRootAsHonamiStoryDangerLevel(ByteBuffer _bb, HonamiStoryDangerLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public HonamiStoryDangerLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? ConsumeItems(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetLvShowBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLvShowArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFallQuaIdBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetFallQuaIdArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> ConsumeItems()
	{
		return ConsumeItemsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConsumeItemsIter()
	{
		int length = ConsumeItemsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ConsumeItems(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetConsumeItems(int key)
	{
		EnsureConsumeItemsCacheIfNeeded();
		if (!ConsumeItemsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConsumeItemsCacheIfNeeded()
	{
		if (ConsumeItemsCache == null)
		{
			ConsumeItemsCache = ConsumeItemsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConsumeItemsFrozenDict()
	{
		EnsureConsumeItemsCacheIfNeeded();
		return ConsumeItemsCache;
	}
}
