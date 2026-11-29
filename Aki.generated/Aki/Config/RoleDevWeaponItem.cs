using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleDevWeaponItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int WeaponType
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

	public int WeaponItemGroup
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

	public int WeaponTypeExperienceLength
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

	public string WeaponTypeIcon
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string WeaponTypeDescribe
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleDevWeaponItem GetRootAsRoleDevWeaponItem(ByteBuffer _bb)
	{
		return GetRootAsRoleDevWeaponItem(_bb, default);
	}

	public static RoleDevWeaponItem GetRootAsRoleDevWeaponItem(ByteBuffer _bb, RoleDevWeaponItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleDevWeaponItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WeaponTypeExperience(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeaponTypeExperienceBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetWeaponTypeExperienceArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetWeaponTypeIconBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetWeaponTypeIconArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWeaponTypeDescribeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetWeaponTypeDescribeArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public int[] WeaponTypeExperience()
	{
		return GetWeaponTypeExperienceArray();
	}

	public IEnumerable<int> WeaponTypeExperienceIter()
	{
		int length = WeaponTypeExperienceLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponTypeExperience(i);
		}
	}
}
