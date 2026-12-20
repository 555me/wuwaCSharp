using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleSkillInput : IFlatbufferObject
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

	public int SkillInputIdListLength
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillDescListLength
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

	public int DescListLength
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

	public int TeachingJumpType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleSkillInput GetRootAsRoleSkillInput(ByteBuffer _bb)
	{
		return GetRootAsRoleSkillInput(_bb, default);
	}

	public static RoleSkillInput GetRootAsRoleSkillInput(ByteBuffer _bb, RoleSkillInput obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleSkillInput __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SkillInputIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillInputIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetSkillInputIdListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public string SkillDescList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string DescList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] DescList()
	{
		return DescListIter().ToArray();
	}

	public IEnumerable<string> DescListIter()
	{
		int length = DescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillDescList()
	{
		return SkillDescListIter().ToArray();
	}

	public IEnumerable<string> SkillDescListIter()
	{
		int length = SkillDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SkillInputIdList()
	{
		return GetSkillInputIdListArray();
	}

	public IEnumerable<int> SkillInputIdListIter()
	{
		int length = SkillInputIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillInputIdList(i);
		}
	}
}
