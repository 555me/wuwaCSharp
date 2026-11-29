using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleInfo : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ExchangeConsumeCache;

	private FrozenDictionary<int, int>? SpilloverItemCache;

	private FrozenDictionary<int, int>? SpiloverCompensateCache;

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

	public int QualityId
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

	public int RoleType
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

	public bool IsTrial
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

	public string Name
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

	public string NickName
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

	public string Introduction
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

	public int TagLength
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

	public int ParentId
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

	public int Priority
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

	public int PropertyId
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

	public int ShowPropertyLength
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

	public int ElementId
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

	public int SkinId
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

	public string RoleHeadIconCircle
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadIconLarge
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

	public string RoleHeadIconBig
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

	public string Card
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

	public string RoleHeadIcon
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

	public string FormationRoleCard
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

	public int CardOffsetOnMechaHudLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardScaleOnMechaHudLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RoleStand
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RolePortrait
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SpilloverItemLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MeshId
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UiMeshId
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RoleBody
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

	public int BreachModel
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SpecialEnergyBarId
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

	public string CameraConfig
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float CameraFloatHeight
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int EntityProperty
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxLevel
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LevelConsumeId
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BreachId
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillId
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillTreeGroupId
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ResonanceId
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ResonantChainGroupId
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillBranchIdsLength
	{
		get
		{
			int num = __p.__offset(84);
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
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsShow
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ExchangeConsumeLength
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitWeaponItemId
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeaponType
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillDAPath
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillLockDAPath
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UiScenePerformanceABP
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LockOnDefaultId
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LockOnLookOnId
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillEffectDA
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FootStepState
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PartyId
	{
		get
		{
			int num = __p.__offset(110);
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
			int num = __p.__offset(112);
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
			int num = __p.__offset(114);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ItemQualityId
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NumLimit
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int WeaponScaleLength
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool Intervene
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string CharacterVoice
	{
		get
		{
			int num = __p.__offset(128);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TrialRole
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsAim
	{
		get
		{
			int num = __p.__offset(132);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RoleGuide
	{
		get
		{
			int num = __p.__offset(134);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(136);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkinDamageLength
	{
		get
		{
			int num = __p.__offset(138);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool HideHuLu
	{
		get
		{
			int num = __p.__offset(140);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableOperateSelfBgm
	{
		get
		{
			int num = __p.__offset(142);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string FormationSpineSkeletonData
	{
		get
		{
			int num = __p.__offset(144);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FormationSpineAtlas
	{
		get
		{
			int num = __p.__offset(146);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SpiloverCompensateLength
	{
		get
		{
			int num = __p.__offset(148);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool InstantAttributeBlend
	{
		get
		{
			int num = __p.__offset(150);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultAiConfig
	{
		get
		{
			int num = __p.__offset(152);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleSubTypeLength
	{
		get
		{
			int num = __p.__offset(154);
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

	public static RoleInfo GetRootAsRoleInfo(ByteBuffer _bb)
	{
		return GetRootAsRoleInfo(_bb, default);
	}

	public static RoleInfo GetRootAsRoleInfo(ByteBuffer _bb, RoleInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNickNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNickNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIntroductionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetIntroductionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int Tag(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetTagArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int ShowProperty(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowPropertyBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetShowPropertyArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetRoleHeadIconCircleBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetRoleHeadIconCircleArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconLargeBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetRoleHeadIconLargeArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconBigBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetRoleHeadIconBigArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCardBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetCardArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetRoleHeadIconArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationRoleCardBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetFormationRoleCardArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public float CardOffsetOnMechaHud(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCardOffsetOnMechaHudBytes()
	{
		return __p.__vector_as_span<float>(44, 4);
	}

	public float[] GetCardOffsetOnMechaHudArray()
	{
		return __p.__vector_as_array<float>(44) ?? Array.Empty<float>();
	}

	public float CardScaleOnMechaHud(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCardScaleOnMechaHudBytes()
	{
		return __p.__vector_as_span<float>(46, 4);
	}

	public float[] GetCardScaleOnMechaHudArray()
	{
		return __p.__vector_as_array<float>(46) ?? Array.Empty<float>();
	}

	public Span<byte> GetRoleStandBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetRoleStandArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRolePortraitBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetRolePortraitArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public DicIntInt? SpilloverItem(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetRoleBodyBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetRoleBodyArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCameraConfigBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetCameraConfigArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public int SkillBranchIds(int j)
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillBranchIdsBytes()
	{
		return __p.__vector_as_span<int>(84, 4);
	}

	public int[] GetSkillBranchIdsArray()
	{
		return __p.__vector_as_array<int>(84) ?? Array.Empty<int>();
	}

	public DicIntInt? ExchangeConsume(int j)
	{
		int num = __p.__offset(90);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSkillDAPathBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetSkillDAPathArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillLockDAPathBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetSkillLockDAPathArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiScenePerformanceABPBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetUiScenePerformanceABPArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillEffectDABytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetSkillEffectDAArray()
	{
		return __p.__vector_as_array<byte>(106) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFootStepStateBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetFootStepStateArray()
	{
		return __p.__vector_as_array<byte>(108) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(112) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(114) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(118, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(118) ?? Array.Empty<byte>();
	}

	public float WeaponScale(int j)
	{
		int num = __p.__offset(124);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetWeaponScaleBytes()
	{
		return __p.__vector_as_span<float>(124, 4);
	}

	public float[] GetWeaponScaleArray()
	{
		return __p.__vector_as_array<float>(124) ?? Array.Empty<float>();
	}

	public Span<byte> GetCharacterVoiceBytes()
	{
		return __p.__vector_as_span<byte>(128, 1);
	}

	public byte[] GetCharacterVoiceArray()
	{
		return __p.__vector_as_array<byte>(128) ?? Array.Empty<byte>();
	}

	public string SkinDamage(int j)
	{
		int num = __p.__offset(138);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetFormationSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(144, 1);
	}

	public byte[] GetFormationSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(144) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(146, 1);
	}

	public byte[] GetFormationSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(146) ?? Array.Empty<byte>();
	}

	public DicIntInt? SpiloverCompensate(int j)
	{
		int num = __p.__offset(148);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RoleSubType(int j)
	{
		int num = __p.__offset(154);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleSubTypeBytes()
	{
		return __p.__vector_as_span<int>(154, 4);
	}

	public int[] GetRoleSubTypeArray()
	{
		return __p.__vector_as_array<int>(154) ?? Array.Empty<int>();
	}

	public float[] CardOffsetOnMechaHud()
	{
		return GetCardOffsetOnMechaHudArray();
	}

	public IEnumerable<float> CardOffsetOnMechaHudIter()
	{
		int length = CardOffsetOnMechaHudLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardOffsetOnMechaHud(i);
		}
	}

	public float[] CardScaleOnMechaHud()
	{
		return GetCardScaleOnMechaHudArray();
	}

	public IEnumerable<float> CardScaleOnMechaHudIter()
	{
		int length = CardScaleOnMechaHudLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardScaleOnMechaHud(i);
		}
	}

	public Dictionary<int, int> ExchangeConsume()
	{
		return ExchangeConsumeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ExchangeConsumeIter()
	{
		int length = ExchangeConsumeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ExchangeConsume(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RoleSubType()
	{
		return GetRoleSubTypeArray();
	}

	public IEnumerable<int> RoleSubTypeIter()
	{
		int length = RoleSubTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleSubType(i);
		}
	}

	public int[] ShowProperty()
	{
		return GetShowPropertyArray();
	}

	public IEnumerable<int> ShowPropertyIter()
	{
		int length = ShowPropertyLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowProperty(i);
		}
	}

	public int[] SkillBranchIds()
	{
		return GetSkillBranchIdsArray();
	}

	public IEnumerable<int> SkillBranchIdsIter()
	{
		int length = SkillBranchIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillBranchIds(i);
		}
	}

	public string[] SkinDamage()
	{
		return SkinDamageIter().ToArray();
	}

	public IEnumerable<string> SkinDamageIter()
	{
		int length = SkinDamageLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkinDamage(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> SpilloverItem()
	{
		return SpilloverItemIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpilloverItemIter()
	{
		int length = SpilloverItemLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpilloverItem(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> SpiloverCompensate()
	{
		return SpiloverCompensateIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SpiloverCompensateIter()
	{
		int length = SpiloverCompensateLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SpiloverCompensate(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] Tag()
	{
		return GetTagArray();
	}

	public IEnumerable<int> TagIter()
	{
		int length = TagLength;
		for (int i = 0; i < length; i++)
		{
			yield return Tag(i);
		}
	}

	public float[] WeaponScale()
	{
		return GetWeaponScaleArray();
	}

	public IEnumerable<float> WeaponScaleIter()
	{
		int length = WeaponScaleLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponScale(i);
		}
	}

	public int? GetExchangeConsume(int key)
	{
		EnsureExchangeConsumeCacheIfNeeded();
		if (!ExchangeConsumeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSpilloverItem(int key)
	{
		EnsureSpilloverItemCacheIfNeeded();
		if (!SpilloverItemCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSpiloverCompensate(int key)
	{
		EnsureSpiloverCompensateCacheIfNeeded();
		if (!SpiloverCompensateCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureExchangeConsumeCacheIfNeeded()
	{
		if (ExchangeConsumeCache == null)
		{
			ExchangeConsumeCache = ExchangeConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSpilloverItemCacheIfNeeded()
	{
		if (SpilloverItemCache == null)
		{
			SpilloverItemCache = SpilloverItemIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSpiloverCompensateCacheIfNeeded()
	{
		if (SpiloverCompensateCache == null)
		{
			SpiloverCompensateCache = SpiloverCompensateIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetExchangeConsumeFrozenDict()
	{
		EnsureExchangeConsumeCacheIfNeeded();
		return ExchangeConsumeCache;
	}

	public FrozenDictionary<int, int> GetSpilloverItemFrozenDict()
	{
		EnsureSpilloverItemCacheIfNeeded();
		return SpilloverItemCache;
	}

	public FrozenDictionary<int, int> GetSpiloverCompensateFrozenDict()
	{
		EnsureSpiloverCompensateCacheIfNeeded();
		return SpiloverCompensateCache;
	}
}
