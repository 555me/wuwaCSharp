using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PinballRoleConfig : IFlatbufferObject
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

	public int SubId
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

	public int ActivityId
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

	public int InitLevelId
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

	public int GradeUpGroup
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

	public int RoleId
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

	public int QualityId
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

	public string AttributesDescription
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

	public int WeaponType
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

	public int InitWeapon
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

	public int PersonWeaponType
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

	public int Bd
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PinballClassLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillDisplayListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsTrail
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string SpineAtlasPath
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineSkeletonDataPath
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

	public string SmallIcon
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

	public string MiddleIcon
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BigIcon
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CircleIcon
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SortId
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TemplateId
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SimpleCombatSubtypeId
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FailBubbleTxtsLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RoleSkillIcon
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleSkillReleaseIcon
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleSkillReleaseDesc
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int KscEntityId
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BornBuffLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LeaderBuffLength
	{
		get
		{
			int num = __p.__offset(66);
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

	public static PinballRoleConfig GetRootAsPinballRoleConfig(ByteBuffer _bb)
	{
		return GetRootAsPinballRoleConfig(_bb, default);
	}

	public static PinballRoleConfig GetRootAsPinballRoleConfig(ByteBuffer _bb, PinballRoleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PinballRoleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int PinballClass(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPinballClassBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetPinballClassArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int SkillDisplayList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillDisplayListBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetSkillDisplayListArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public Span<byte> GetSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataPathBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSpineSkeletonDataPathArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetSmallIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMiddleIconBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetMiddleIconArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigIconBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetBigIconArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCircleIconBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetCircleIconArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public string FailBubbleTxts(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetRoleSkillIconBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetRoleSkillIconArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkillReleaseIconBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetRoleSkillReleaseIconArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkillReleaseDescBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetRoleSkillReleaseDescArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public int BornBuff(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBornBuffBytes()
	{
		return __p.__vector_as_span<int>(64, 4);
	}

	public int[] GetBornBuffArray()
	{
		return __p.__vector_as_array<int>(64) ?? Array.Empty<int>();
	}

	public int LeaderBuff(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLeaderBuffBytes()
	{
		return __p.__vector_as_span<int>(66, 4);
	}

	public int[] GetLeaderBuffArray()
	{
		return __p.__vector_as_array<int>(66) ?? Array.Empty<int>();
	}

	public int[] BornBuff()
	{
		return GetBornBuffArray();
	}

	public IEnumerable<int> BornBuffIter()
	{
		int length = BornBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornBuff(i);
		}
	}

	public string[] FailBubbleTxts()
	{
		return FailBubbleTxtsIter().ToArray();
	}

	public IEnumerable<string> FailBubbleTxtsIter()
	{
		int length = FailBubbleTxtsLength;
		for (int i = 0; i < length; i++)
		{
			string text = FailBubbleTxts(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] LeaderBuff()
	{
		return GetLeaderBuffArray();
	}

	public IEnumerable<int> LeaderBuffIter()
	{
		int length = LeaderBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return LeaderBuff(i);
		}
	}

	public int[] PinballClass()
	{
		return GetPinballClassArray();
	}

	public IEnumerable<int> PinballClassIter()
	{
		int length = PinballClassLength;
		for (int i = 0; i < length; i++)
		{
			yield return PinballClass(i);
		}
	}

	public int[] SkillDisplayList()
	{
		return GetSkillDisplayListArray();
	}

	public IEnumerable<int> SkillDisplayListIter()
	{
		int length = SkillDisplayListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillDisplayList(i);
		}
	}
}
