using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleCard : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? InitAttackCache;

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

	public int ItemType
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

	public int DealDurabilityEmptyType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CopyLifeRound
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillDelay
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

	public int UnlockConsumeItemsLength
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

	public int UpOutLookConsumeItemsLength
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

	public string Name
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

	public int BattlePower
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

	public int Cost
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

	public int BackRecoverCost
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

	public int Element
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

	public int CardGroupNum
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SlotTendency
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CardAddTendencyLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillIdLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CountSkill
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

	public int CountConfig
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActiveSkillTag
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActiveSkillId
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DurableSkillId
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

	public int DurableSkillCd
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FieldConditionDesc
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FieldUnlockConditionDesc
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FieldConditionIcon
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

	public string FieldTriggerDesc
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

	public int CardFactorIdLength
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitAttackLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EntityConfigId
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AttrLevel
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BaseProId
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

	public string CardEffectDescription
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CardEffectDescriptionParamsLength
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DurableSkillDescription
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DurableSkillDescriptionParamsLength
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string CountSkillDescription
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CountSkillDescriptionParamsLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EntryIdListLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string CardFaceTexture
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DeckFaceTexture
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BvbIcon
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineAtlas
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineSkeleton
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int QualityId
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

	public string ConditionDesc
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

	public bool EnableBuy
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TypeDescription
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

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgDescription
	{
		get
		{
			int num = __p.__offset(104);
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
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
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

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Mesh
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

	public string ObtainedShowDescription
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

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SortIndex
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

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AtmosphereEffect
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SettingEffectLength
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string TaskBg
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

	public string FieldBg
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EffectId
	{
		get
		{
			int num = __p.__offset(132);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsNpcCard
	{
		get
		{
			int num = __p.__offset(134);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleCard GetRootAsPhantomBattleCard(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleCard(_bb, default);
	}

	public static PhantomBattleCard GetRootAsPhantomBattleCard(ByteBuffer _bb, PhantomBattleCard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleCard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public OneItemConfig? UnlockConsumeItems(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(OneItemConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public OneItemConfig? UpOutLookConsumeItems(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(OneItemConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public int CardAddTendency(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCardAddTendencyBytes()
	{
		return __p.__vector_as_span<int>(36, 4);
	}

	public int[] GetCardAddTendencyArray()
	{
		return __p.__vector_as_array<int>(36) ?? Array.Empty<int>();
	}

	public int PassiveSkillId(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPassiveSkillIdBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetPassiveSkillIdArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public Span<byte> GetFieldConditionDescBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetFieldConditionDescArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldUnlockConditionDescBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetFieldUnlockConditionDescArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldConditionIconBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetFieldConditionIconArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldTriggerDescBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetFieldTriggerDescArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public int CardFactorId(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCardFactorIdBytes()
	{
		return __p.__vector_as_span<int>(60, 4);
	}

	public int[] GetCardFactorIdArray()
	{
		return __p.__vector_as_array<int>(60) ?? Array.Empty<int>();
	}

	public DicIntInt? InitAttack(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetCardEffectDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetCardEffectDescriptionArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public string CardEffectDescriptionParams(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDurableSkillDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetDurableSkillDescriptionArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public string DurableSkillDescriptionParams(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetCountSkillDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetCountSkillDescriptionArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public string CountSkillDescriptionParams(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int EntryIdList(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntryIdListBytes()
	{
		return __p.__vector_as_span<int>(82, 4);
	}

	public int[] GetEntryIdListArray()
	{
		return __p.__vector_as_array<int>(82) ?? Array.Empty<int>();
	}

	public Span<byte> GetCardFaceTextureBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetCardFaceTextureArray()
	{
		return __p.__vector_as_array<byte>(84) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDeckFaceTextureBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetDeckFaceTextureArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbIconBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetBvbIconArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetSpineSkeletonArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetConditionDescBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetConditionDescArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(104, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(104) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(106) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(108) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(110) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(112) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(114) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(118);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(118, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(118) ?? Array.Empty<int>();
	}

	public Span<byte> GetAtmosphereEffectBytes()
	{
		return __p.__vector_as_span<byte>(124, 1);
	}

	public byte[] GetAtmosphereEffectArray()
	{
		return __p.__vector_as_array<byte>(124) ?? Array.Empty<byte>();
	}

	public string SettingEffect(int j)
	{
		int num = __p.__offset(126);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTaskBgBytes()
	{
		return __p.__vector_as_span<byte>(128, 1);
	}

	public byte[] GetTaskBgArray()
	{
		return __p.__vector_as_array<byte>(128) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldBgBytes()
	{
		return __p.__vector_as_span<byte>(130, 1);
	}

	public byte[] GetFieldBgArray()
	{
		return __p.__vector_as_array<byte>(130) ?? Array.Empty<byte>();
	}

	public int[] CardAddTendency()
	{
		return GetCardAddTendencyArray();
	}

	public IEnumerable<int> CardAddTendencyIter()
	{
		int length = CardAddTendencyLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardAddTendency(i);
		}
	}

	public string[] CardEffectDescriptionParams()
	{
		return CardEffectDescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> CardEffectDescriptionParamsIter()
	{
		int length = CardEffectDescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = CardEffectDescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] CardFactorId()
	{
		return GetCardFactorIdArray();
	}

	public IEnumerable<int> CardFactorIdIter()
	{
		int length = CardFactorIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardFactorId(i);
		}
	}

	public string[] CountSkillDescriptionParams()
	{
		return CountSkillDescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> CountSkillDescriptionParamsIter()
	{
		int length = CountSkillDescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = CountSkillDescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] DurableSkillDescriptionParams()
	{
		return DurableSkillDescriptionParamsIter().ToArray();
	}

	public IEnumerable<string> DurableSkillDescriptionParamsIter()
	{
		int length = DurableSkillDescriptionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DurableSkillDescriptionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] EntryIdList()
	{
		return GetEntryIdListArray();
	}

	public IEnumerable<int> EntryIdListIter()
	{
		int length = EntryIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return EntryIdList(i);
		}
	}

	public Dictionary<int, int> InitAttack()
	{
		return InitAttackIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> InitAttackIter()
	{
		int length = InitAttackLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = InitAttack(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
	}

	public int[] PassiveSkillId()
	{
		return GetPassiveSkillIdArray();
	}

	public IEnumerable<int> PassiveSkillIdIter()
	{
		int length = PassiveSkillIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PassiveSkillId(i);
		}
	}

	public string[] SettingEffect()
	{
		return SettingEffectIter().ToArray();
	}

	public IEnumerable<string> SettingEffectIter()
	{
		int length = SettingEffectLength;
		for (int i = 0; i < length; i++)
		{
			string text = SettingEffect(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public OneItemConfig[] UnlockConsumeItems()
	{
		return UnlockConsumeItemsIter().ToArray();
	}

	public IEnumerable<OneItemConfig> UnlockConsumeItemsIter()
	{
		int length = UnlockConsumeItemsLength;
		for (int i = 0; i < length; i++)
		{
			OneItemConfig? oneItemConfig = UnlockConsumeItems(i);
			if (oneItemConfig.HasValue)
			{
				yield return oneItemConfig.Value;
			}
		}
	}

	public OneItemConfig[] UpOutLookConsumeItems()
	{
		return UpOutLookConsumeItemsIter().ToArray();
	}

	public IEnumerable<OneItemConfig> UpOutLookConsumeItemsIter()
	{
		int length = UpOutLookConsumeItemsLength;
		for (int i = 0; i < length; i++)
		{
			OneItemConfig? oneItemConfig = UpOutLookConsumeItems(i);
			if (oneItemConfig.HasValue)
			{
				yield return oneItemConfig.Value;
			}
		}
	}

	public int? GetInitAttack(int key)
	{
		EnsureInitAttackCacheIfNeeded();
		if (!InitAttackCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInitAttackCacheIfNeeded()
	{
		if (InitAttackCache == null)
		{
			InitAttackCache = InitAttackIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetInitAttackFrozenDict()
	{
		EnsureInitAttackCacheIfNeeded();
		return InitAttackCache;
	}
}
