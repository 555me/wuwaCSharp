using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrialRoleInfo : IFlatbufferObject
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

	public int GroupId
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

	public int Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WorldLevel
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Gender
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool OnlyTrial
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HideTrialLabel
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ParentId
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

	public int Level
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

	public int ResonanceLevel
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

	public int UnlockSkillLevel
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockSkillNodeListLength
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

	public int DefaultSkillBranchId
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

	public int RoleSkin
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TrailWeapon
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhantomEquipListLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string SpinePrefabResource
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ContentTexturePath
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NeedSavePos
	{
		get
		{
			int num = __p.__offset(40);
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

	public static TrialRoleInfo GetRootAsTrialRoleInfo(ByteBuffer _bb)
	{
		return GetRootAsTrialRoleInfo(_bb, default);
	}

	public static TrialRoleInfo GetRootAsTrialRoleInfo(ByteBuffer _bb, TrialRoleInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrialRoleInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int UnlockSkillNodeList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockSkillNodeListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetUnlockSkillNodeListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public IntPair? PhantomEquipList(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSpinePrefabResourceBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSpinePrefabResourceArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetContentTexturePathArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public IntPair[] PhantomEquipList()
	{
		return PhantomEquipListIter().ToArray();
	}

	public IEnumerable<IntPair> PhantomEquipListIter()
	{
		int length = PhantomEquipListLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = PhantomEquipList(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
		}
	}

	public int[] UnlockSkillNodeList()
	{
		return GetUnlockSkillNodeListArray();
	}

	public IEnumerable<int> UnlockSkillNodeListIter()
	{
		int length = UnlockSkillNodeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockSkillNodeList(i);
		}
	}
}
