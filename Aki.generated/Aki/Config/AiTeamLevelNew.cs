using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiTeamLevelNew : IFlatbufferObject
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
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PositionIdLength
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

	public FloatRange? AllocationPeriodic
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AttackerNum
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public FloatRange? AttackCountDown
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? NoAttackCountDown
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? BeAttackCountDown
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EliteRatioLength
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

	public int RangeRatioLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiTeamLevelNew GetRootAsAiTeamLevelNew(ByteBuffer _bb)
	{
		return GetRootAsAiTeamLevelNew(_bb, default);
	}

	public static AiTeamLevelNew GetRootAsAiTeamLevelNew(ByteBuffer _bb, AiTeamLevelNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiTeamLevelNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PositionId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPositionIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPositionIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public float EliteRatio(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetEliteRatioBytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetEliteRatioArray()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public float RangeRatio(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRangeRatioBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetRangeRatioArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public float[] EliteRatio()
	{
		return GetEliteRatioArray();
	}

	public IEnumerable<float> EliteRatioIter()
	{
		int length = EliteRatioLength;
		for (int i = 0; i < length; i++)
		{
			yield return EliteRatio(i);
		}
	}

	public int[] PositionId()
	{
		return GetPositionIdArray();
	}

	public IEnumerable<int> PositionIdIter()
	{
		int length = PositionIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PositionId(i);
		}
	}

	public float[] RangeRatio()
	{
		return GetRangeRatioArray();
	}

	public IEnumerable<float> RangeRatioIter()
	{
		int length = RangeRatioLength;
		for (int i = 0; i < length; i++)
		{
			yield return RangeRatio(i);
		}
	}
}
