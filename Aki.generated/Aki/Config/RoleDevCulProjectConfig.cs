using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleDevCulProjectConfig : IFlatbufferObject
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

	public int RoleLvUpLength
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

	public int WeaponLvUpLength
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

	public int SkillLvUpLength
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

	public int UnknownItemId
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

	public string UnknownItemIcon
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int OverflowExperience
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

	public int WeaponQualityThreshold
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

	public int PhantomNumThreshold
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

	public int PhantomQualityThreshold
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

	public int PhantomLevelThreshold
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhantomSpecialGroupListLength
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

	public int PopTipsTime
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

	public static RoleDevCulProjectConfig GetRootAsRoleDevCulProjectConfig(ByteBuffer _bb)
	{
		return GetRootAsRoleDevCulProjectConfig(_bb, default);
	}

	public static RoleDevCulProjectConfig GetRootAsRoleDevCulProjectConfig(ByteBuffer _bb, RoleDevCulProjectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleDevCulProjectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RoleLvUp(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleLvUpBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRoleLvUpArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int WeaponLvUp(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeaponLvUpBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetWeaponLvUpArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int SkillLvUp(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillLvUpBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetSkillLvUpArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetUnknownItemIconBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetUnknownItemIconArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int PhantomSpecialGroupList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomSpecialGroupListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetPhantomSpecialGroupListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int[] PhantomSpecialGroupList()
	{
		return GetPhantomSpecialGroupListArray();
	}

	public IEnumerable<int> PhantomSpecialGroupListIter()
	{
		int length = PhantomSpecialGroupListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomSpecialGroupList(i);
		}
	}

	public int[] RoleLvUp()
	{
		return GetRoleLvUpArray();
	}

	public IEnumerable<int> RoleLvUpIter()
	{
		int length = RoleLvUpLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleLvUp(i);
		}
	}

	public int[] SkillLvUp()
	{
		return GetSkillLvUpArray();
	}

	public IEnumerable<int> SkillLvUpIter()
	{
		int length = SkillLvUpLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillLvUp(i);
		}
	}

	public int[] WeaponLvUp()
	{
		return GetWeaponLvUpArray();
	}

	public IEnumerable<int> WeaponLvUpIter()
	{
		int length = WeaponLvUpLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponLvUp(i);
		}
	}
}
