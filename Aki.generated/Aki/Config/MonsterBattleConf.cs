using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MonsterBattleConf : IFlatbufferObject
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

	public int RoleMappingId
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

	public int ExecutionIdLength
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

	public float ExecutionRadius
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 3f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ForceLockOnCoefficient
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int MonsterSizeId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MonsterPerformanceId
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

	public bool FixedLocation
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

	public int WeaknessExploitWeapon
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

	public int BattleBubbleRadius
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BattleBubbleDismissParamsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AttributeRangeTagIdsLength
	{
		get
		{
			int num = __p.__offset(26);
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

	public static MonsterBattleConf GetRootAsMonsterBattleConf(ByteBuffer _bb)
	{
		return GetRootAsMonsterBattleConf(_bb, default);
	}

	public static MonsterBattleConf GetRootAsMonsterBattleConf(ByteBuffer _bb, MonsterBattleConf obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MonsterBattleConf __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExecutionId(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExecutionIdBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetExecutionIdArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int BattleBubbleDismissParams(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBattleBubbleDismissParamsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetBattleBubbleDismissParamsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int AttributeRangeTagIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAttributeRangeTagIdsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetAttributeRangeTagIdsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int[] AttributeRangeTagIds()
	{
		return GetAttributeRangeTagIdsArray();
	}

	public IEnumerable<int> AttributeRangeTagIdsIter()
	{
		int length = AttributeRangeTagIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AttributeRangeTagIds(i);
		}
	}

	public int[] BattleBubbleDismissParams()
	{
		return GetBattleBubbleDismissParamsArray();
	}

	public IEnumerable<int> BattleBubbleDismissParamsIter()
	{
		int length = BattleBubbleDismissParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BattleBubbleDismissParams(i);
		}
	}

	public int[] ExecutionId()
	{
		return GetExecutionIdArray();
	}

	public IEnumerable<int> ExecutionIdIter()
	{
		int length = ExecutionIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExecutionId(i);
		}
	}
}
