using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleDevCultivateProject : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ProjectProjectId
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

	public int RoleBreachLevel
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

	public int WeaponBreachLevel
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

	public int WeaponLevel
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

	public int NormalSkillLevelLength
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

	public int PrefectSkillLevelLength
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

	public int SkillTreeConfigArrayLength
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

	public static RoleDevCultivateProject GetRootAsRoleDevCultivateProject(ByteBuffer _bb)
	{
		return GetRootAsRoleDevCultivateProject(_bb, default);
	}

	public static RoleDevCultivateProject GetRootAsRoleDevCultivateProject(ByteBuffer _bb, RoleDevCultivateProject obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleDevCultivateProject __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int NormalSkillLevel(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNormalSkillLevelBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetNormalSkillLevelArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int PrefectSkillLevel(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPrefectSkillLevelBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetPrefectSkillLevelArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int SkillTreeConfigArray(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillTreeConfigArrayBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetSkillTreeConfigArrayArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] NormalSkillLevel()
	{
		return GetNormalSkillLevelArray();
	}

	public IEnumerable<int> NormalSkillLevelIter()
	{
		int length = NormalSkillLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return NormalSkillLevel(i);
		}
	}

	public int[] PrefectSkillLevel()
	{
		return GetPrefectSkillLevelArray();
	}

	public IEnumerable<int> PrefectSkillLevelIter()
	{
		int length = PrefectSkillLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return PrefectSkillLevel(i);
		}
	}

	public int[] SkillTreeConfigArray()
	{
		return GetSkillTreeConfigArrayArray();
	}

	public IEnumerable<int> SkillTreeConfigArrayIter()
	{
		int length = SkillTreeConfigArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillTreeConfigArray(i);
		}
	}
}
