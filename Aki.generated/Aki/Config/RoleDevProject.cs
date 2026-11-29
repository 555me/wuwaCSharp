using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleDevProject : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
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

	public int ProjectGroupLength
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

	public int WeaponType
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

	public int RecommandWeaponLength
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

	public int SkillItemJumpTypeLength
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

	public int KeyProperty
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

	public int PropertyValueLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleDevProject GetRootAsRoleDevProject(ByteBuffer _bb)
	{
		return GetRootAsRoleDevProject(_bb, default);
	}

	public static RoleDevProject GetRootAsRoleDevProject(ByteBuffer _bb, RoleDevProject obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleDevProject __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ProjectGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetProjectGroupBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetProjectGroupArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int RecommandWeapon(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommandWeaponBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRecommandWeaponArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public IntArray? SkillItemJumpType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PropertyValue(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPropertyValueBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetPropertyValueArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] ProjectGroup()
	{
		return GetProjectGroupArray();
	}

	public IEnumerable<int> ProjectGroupIter()
	{
		int length = ProjectGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return ProjectGroup(i);
		}
	}

	public int[] PropertyValue()
	{
		return GetPropertyValueArray();
	}

	public IEnumerable<int> PropertyValueIter()
	{
		int length = PropertyValueLength;
		for (int i = 0; i < length; i++)
		{
			yield return PropertyValue(i);
		}
	}

	public int[] RecommandWeapon()
	{
		return GetRecommandWeaponArray();
	}

	public IEnumerable<int> RecommandWeaponIter()
	{
		int length = RecommandWeaponLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommandWeapon(i);
		}
	}

	public IntArray[] SkillItemJumpType()
	{
		return SkillItemJumpTypeIter().ToArray();
	}

	public IEnumerable<IntArray> SkillItemJumpTypeIter()
	{
		int length = SkillItemJumpTypeLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = SkillItemJumpType(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}
}
