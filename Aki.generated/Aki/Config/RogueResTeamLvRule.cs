using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueResTeamLvRule : IFlatbufferObject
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

	public int LevelRangeLength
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

	public int RoleLevel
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

	public int RangeEffectsLength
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

	public int TargetLevel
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

	public int TargetEffectsLength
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

	public static RogueResTeamLvRule GetRootAsRogueResTeamLvRule(ByteBuffer _bb)
	{
		return GetRootAsRogueResTeamLvRule(_bb, default);
	}

	public static RogueResTeamLvRule GetRootAsRogueResTeamLvRule(ByteBuffer _bb, RogueResTeamLvRule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueResTeamLvRule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelRange(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelRangeBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLevelRangeArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int RangeEffects(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEffectsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRangeEffectsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int TargetEffects(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetEffectsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetTargetEffectsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int[] LevelRange()
	{
		return GetLevelRangeArray();
	}

	public IEnumerable<int> LevelRangeIter()
	{
		int length = LevelRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelRange(i);
		}
	}

	public int[] RangeEffects()
	{
		return GetRangeEffectsArray();
	}

	public IEnumerable<int> RangeEffectsIter()
	{
		int length = RangeEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RangeEffects(i);
		}
	}

	public int[] TargetEffects()
	{
		return GetTargetEffectsArray();
	}

	public IEnumerable<int> TargetEffectsIter()
	{
		int length = TargetEffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetEffects(i);
		}
	}
}
