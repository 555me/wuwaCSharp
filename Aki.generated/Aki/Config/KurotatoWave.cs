using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoWave : IFlatbufferObject
{
	private Table __p;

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

	public int WaveType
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

	public int WaveConditionsLength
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

	public int WaveTime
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

	public bool HasEndlessModeSelection
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsPowerWave
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MonsterSpawnGroupLength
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

	public static KurotatoWave GetRootAsKurotatoWave(ByteBuffer _bb)
	{
		return GetRootAsKurotatoWave(_bb, default);
	}

	public static KurotatoWave GetRootAsKurotatoWave(ByteBuffer _bb, KurotatoWave obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoWave __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WaveConditions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWaveConditionsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetWaveConditionsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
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

	public int MonsterSpawnGroup(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterSpawnGroupBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetMonsterSpawnGroupArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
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

	public int[] MonsterSpawnGroup()
	{
		return GetMonsterSpawnGroupArray();
	}

	public IEnumerable<int> MonsterSpawnGroupIter()
	{
		int length = MonsterSpawnGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterSpawnGroup(i);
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
}
