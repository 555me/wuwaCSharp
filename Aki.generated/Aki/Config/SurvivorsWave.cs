using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsWave : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, int>? TreasurePoolCache;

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

	public int Level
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

	public int Wave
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

	public int WaveConditionsLength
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

	public int WaveTime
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

	public int EndlessModeWaveTime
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

	public int ConditionSpawnIdsLength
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

	public int EndlessModeConditionSpawnIdsLength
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

	public int WaveType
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

	public int TreasurePoolLength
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

	public static SurvivorsWave GetRootAsSurvivorsWave(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsWave(_bb, default);
	}

	public static SurvivorsWave GetRootAsSurvivorsWave(ByteBuffer _bb, SurvivorsWave obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsWave __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WaveConditions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaveConditionsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetWaveConditionsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int ConditionSpawnIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConditionSpawnIdsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetConditionSpawnIdsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int EndlessModeConditionSpawnIds(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEndlessModeConditionSpawnIdsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetEndlessModeConditionSpawnIdsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public DicStringInt? TreasurePool(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] ConditionSpawnIds()
	{
		return GetConditionSpawnIdsArray();
	}

	public IEnumerable<int> ConditionSpawnIdsIter()
	{
		int length = ConditionSpawnIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConditionSpawnIds(i);
		}
	}

	public int[] EndlessModeConditionSpawnIds()
	{
		return GetEndlessModeConditionSpawnIdsArray();
	}

	public IEnumerable<int> EndlessModeConditionSpawnIdsIter()
	{
		int length = EndlessModeConditionSpawnIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return EndlessModeConditionSpawnIds(i);
		}
	}

	public Dictionary<string, int> TreasurePool()
	{
		return TreasurePoolIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> TreasurePoolIter()
	{
		int length = TreasurePoolLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = TreasurePool(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int[] WaveConditions()
	{
		return GetWaveConditionsArray();
	}

	public IEnumerable<int> WaveConditionsIter()
	{
		int length = WaveConditionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return WaveConditions(i);
		}
	}

	public int? GetTreasurePool(string key)
	{
		EnsureTreasurePoolCacheIfNeeded();
		if (!TreasurePoolCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTreasurePoolCacheIfNeeded()
	{
		if (TreasurePoolCache == null)
		{
			TreasurePoolCache = TreasurePoolIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, int> GetTreasurePoolFrozenDict()
	{
		EnsureTreasurePoolCacheIfNeeded();
		return TreasurePoolCache;
	}
}
