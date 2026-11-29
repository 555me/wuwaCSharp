using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RhythmRole : IFlatbufferObject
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

	public int ActivityId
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

	public int UnlockCondition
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

	public bool DefaultRole
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EffectLength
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

	public string RoleNameText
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

	public string RoleHeadTexture
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadTexture2
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillEffectListLength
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

	public string SkillIcon
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleDesText
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LockTips
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleSkillText
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleSkillMusic
	{
		get
		{
			int num = __p.__offset(30);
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

	public static RhythmRole GetRootAsRhythmRole(ByteBuffer _bb)
	{
		return GetRootAsRhythmRole(_bb, default);
	}

	public static RhythmRole GetRootAsRhythmRole(ByteBuffer _bb, RhythmRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RhythmRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Effect(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetEffectArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetRoleNameTextBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRoleNameTextArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadTextureBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRoleHeadTextureArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadTexture2Bytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetRoleHeadTexture2Array()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int SkillEffectList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillEffectListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetSkillEffectListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSkillIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleDesTextBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetRoleDesTextArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockTipsBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLockTipsArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkillTextBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetRoleSkillTextArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkillMusicBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetRoleSkillMusicArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int[] Effect()
	{
		return GetEffectArray();
	}

	public IEnumerable<int> EffectIter()
	{
		int length = EffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return Effect(i);
		}
	}

	public int[] SkillEffectList()
	{
		return GetSkillEffectListArray();
	}

	public IEnumerable<int> SkillEffectListIter()
	{
		int length = SkillEffectListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillEffectList(i);
		}
	}
}
