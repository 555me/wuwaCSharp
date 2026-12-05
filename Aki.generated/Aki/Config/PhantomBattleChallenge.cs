using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleChallenge : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DialogMapCache;

	private FrozenDictionary<int, int>? PassDropIdCache;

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

	public int GymId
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

	public int MarkId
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

	public int MapId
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

	public bool IsRecord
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

	public bool EnableSkip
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

	public int QuestId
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

	public int InstId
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

	public int DialogMapLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OpenConditionGroupId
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

	public int ShowConditionGroupId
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

	public int UncoverConditionGroupId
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

	public int FirstPassDropId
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

	public int PassDropIdLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardRoleId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CardGroupId
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsReChallenge
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableCheckReChallengeFunc
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Difficult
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

	public int NpcGroupId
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

	public int MaxRoundNum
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

	public int RecoverCostPoint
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

	public int NpcChallengeSkillIdLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NpcSkillIconListLength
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

	public int NpcSkillNameListLength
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

	public int NpcSkillDescListLength
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NpcSkillDescParamsListLength
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ChallengeName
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

	public string NpcName
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ElementsLength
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

	public string NpcTitle
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NpcLevel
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

	public string NpcChallengeIcon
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

	public string NpcLevelIcon
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NpcLevelBgIcon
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

	public string NpcDesc
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NpcIcon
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

	public string NpcHead
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string NpcNumber
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TeleporterId
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PassConditionDesc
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

	public bool DeckCoreCardLocked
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

	public string BvbBattleLoadingBg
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

	public string BvbLoadingBg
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

	public string BvbLoadingTriangleBg
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BvbLoadingLeftHand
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

	public string BvbLoadingRightHand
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

	public string BvbLoadingHandShadow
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

	public string FieldInfoDesc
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

	public int RecommendCardGroupId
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

	public bool IsShowEntrance
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ReChallengeQuestId
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string NpcMapHead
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

	public int PreGuideQuestLength
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsWorldMapShowMark
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleChallenge GetRootAsPhantomBattleChallenge(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleChallenge(_bb, default);
	}

	public static PhantomBattleChallenge GetRootAsPhantomBattleChallenge(ByteBuffer _bb, PhantomBattleChallenge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleChallenge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? DialogMap(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? PassDropId(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int NpcChallengeSkillId(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNpcChallengeSkillIdBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetNpcChallengeSkillIdArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public string NpcSkillIconList(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string NpcSkillNameList(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string NpcSkillDescList(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public StringArray? NpcSkillDescParamsList(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetChallengeNameBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetChallengeNameArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcNameBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetNpcNameArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public int Elements(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetElementsBytes()
	{
		return __p.__vector_as_span<int>(64, 4);
	}

	public int[] GetElementsArray()
	{
		return __p.__vector_as_array<int>(64) ?? Array.Empty<int>();
	}

	public Span<byte> GetNpcTitleBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetNpcTitleArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcChallengeIconBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetNpcChallengeIconArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcLevelIconBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetNpcLevelIconArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcLevelBgIconBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetNpcLevelBgIconArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcDescBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetNpcDescArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcIconBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetNpcIconArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcHeadBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetNpcHeadArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcNumberBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetNpcNumberArray()
	{
		return __p.__vector_as_array<byte>(82) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPassConditionDescBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetPassConditionDescArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbBattleLoadingBgBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetBvbBattleLoadingBgArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbLoadingBgBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetBvbLoadingBgArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbLoadingTriangleBgBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetBvbLoadingTriangleBgArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbLoadingLeftHandBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetBvbLoadingLeftHandArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbLoadingRightHandBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetBvbLoadingRightHandArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBvbLoadingHandShadowBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetBvbLoadingHandShadowArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFieldInfoDescBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetFieldInfoDescArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcMapHeadBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] GetNpcMapHeadArray()
	{
		return __p.__vector_as_array<byte>(110) ?? Array.Empty<byte>();
	}

	public int PreGuideQuest(int j)
	{
		int num = __p.__offset(112);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreGuideQuestBytes()
	{
		return __p.__vector_as_span<int>(112, 4);
	}

	public int[] GetPreGuideQuestArray()
	{
		return __p.__vector_as_array<int>(112) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> DialogMap()
	{
		return DialogMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DialogMapIter()
	{
		int length = DialogMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DialogMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] Elements()
	{
		return GetElementsArray();
	}

	public IEnumerable<int> ElementsIter()
	{
		int length = ElementsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Elements(i);
		}
	}

	public int[] NpcChallengeSkillId()
	{
		return GetNpcChallengeSkillIdArray();
	}

	public IEnumerable<int> NpcChallengeSkillIdIter()
	{
		int length = NpcChallengeSkillIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return NpcChallengeSkillId(i);
		}
	}

	public string[] NpcSkillDescList()
	{
		return NpcSkillDescListIter().ToArray();
	}

	public IEnumerable<string> NpcSkillDescListIter()
	{
		int length = NpcSkillDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = NpcSkillDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public StringArray[] NpcSkillDescParamsList()
	{
		return NpcSkillDescParamsListIter().ToArray();
	}

	public IEnumerable<StringArray> NpcSkillDescParamsListIter()
	{
		int length = NpcSkillDescParamsListLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = NpcSkillDescParamsList(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public string[] NpcSkillIconList()
	{
		return NpcSkillIconListIter().ToArray();
	}

	public IEnumerable<string> NpcSkillIconListIter()
	{
		int length = NpcSkillIconListLength;
		for (int i = 0; i < length; i++)
		{
			string text = NpcSkillIconList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] NpcSkillNameList()
	{
		return NpcSkillNameListIter().ToArray();
	}

	public IEnumerable<string> NpcSkillNameListIter()
	{
		int length = NpcSkillNameListLength;
		for (int i = 0; i < length; i++)
		{
			string text = NpcSkillNameList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> PassDropId()
	{
		return PassDropIdIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> PassDropIdIter()
	{
		int length = PassDropIdLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = PassDropId(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PreGuideQuest()
	{
		return GetPreGuideQuestArray();
	}

	public IEnumerable<int> PreGuideQuestIter()
	{
		int length = PreGuideQuestLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreGuideQuest(i);
		}
	}

	public int? GetDialogMap(int key)
	{
		EnsureDialogMapCacheIfNeeded();
		if (!DialogMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetPassDropId(int key)
	{
		EnsurePassDropIdCacheIfNeeded();
		if (!PassDropIdCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDialogMapCacheIfNeeded()
	{
		if (DialogMapCache == null)
		{
			DialogMapCache = DialogMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsurePassDropIdCacheIfNeeded()
	{
		if (PassDropIdCache == null)
		{
			PassDropIdCache = PassDropIdIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDialogMapFrozenDict()
	{
		EnsureDialogMapCacheIfNeeded();
		return DialogMapCache;
	}

	public FrozenDictionary<int, int> GetPassDropIdFrozenDict()
	{
		EnsurePassDropIdCacheIfNeeded();
		return PassDropIdCache;
	}
}
