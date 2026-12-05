using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ObjType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ChildrenLength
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

	public int ReferenceLength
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

	public int WeakReferenceLength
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

	public EQuest Type
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EQuest.None;
			}
			return (EQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EQuestSubType SubType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EQuestSubType.None;
			}
			return (EQuestSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public int DungeonId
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

	public int BindSystemsLength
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

	public string TidName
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

	public string Key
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

	public string TidDesc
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

	public EQuestOnlineType OnlineType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return EQuestOnlineType.SingleHangUpOnline;
			}
			return (EQuestOnlineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAutoTrack
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsAutoCoverCurTrack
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

	public int RewardId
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

	public EQuestRegion RegionId
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return EQuestRegion.None;
			}
			return (EQuestRegion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ChapterId
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TagId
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

	public int FunctionId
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

	public string RoleId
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

	public EDistrubuteType DistributeType
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return EDistrubuteType.Interact;
			}
			return (EDistrubuteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDistributeParams? DistributeParams
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IDistributeParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsHideAcceptMarkOnNpc
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsHideInTaskList
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IAccessQuestCondition? ProvideType
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IAccessQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAccessQuestCondition? AutoTrackConditions
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return default(IAccessQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RecommendPreQuestLength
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

	public int RecommendationPriority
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

	public IQuestUnlockDelayTime? UnlockDelayTime
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestUnlockDelayTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPreShowInfo? PreShowInfo
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return default(IPreShowInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAddInteractOption? AddInteractOption
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return default(IAddInteractOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActiveActionsLength
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AcceptActionsLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FinishActionsLength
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

	public int TerminateActionsLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TerminateActions2Length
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

	public int ReferenceAllEntityLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ActivityId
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

	public IFocusModeSetting? FocusModeSetting
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return default(IFocusModeSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHardBattleModeSetting? HardBattleModeSetting
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return default(IHardBattleModeSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DelayDestroy
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IBehaviorTree? Tree
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return default(IBehaviorTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestRecallConfig? RecallConfig
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestRecallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityRefSearchProp? _EntityRefSearch
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityRefSearchProp).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int _HighlightDataPathsLength
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FocusDataPath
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

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuest GetRootAsIQuest(ByteBuffer _bb)
	{
		return GetRootAsIQuest(_bb, default);
	}

	public static IQuest GetRootAsIQuest(ByteBuffer _bb, IQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetObjTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetObjTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public string Children(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Reference(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string WeakReference(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public ESystemModuleName BindSystems(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return ESystemModuleName.Common;
		}
		return (ESystemModuleName)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ESystemModuleName> GetBindSystemsBytes()
	{
		return __p.__vector_as_span<ESystemModuleName>(20, 1);
	}

	public ESystemModuleName[] GetBindSystemsArray()
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ESystemModuleName[] array = new ESystemModuleName[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ESystemModuleName)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public Span<byte> GetTidNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTidNameArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public Span<byte> GetTidDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTidDescArray()
	{
		return __p.__vector_as_array<byte>(26);
	}

	public Span<byte> GetRoleIdBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetRoleIdArray()
	{
		return __p.__vector_as_array<byte>(44);
	}

	public int RecommendPreQuest(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendPreQuestBytes()
	{
		return __p.__vector_as_span<int>(58, 4);
	}

	public int[] GetRecommendPreQuestArray()
	{
		return __p.__vector_as_array<int>(58);
	}

	public IActionInfo? ActiveActions(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? AcceptActions(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? FinishActions(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? TerminateActions(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? TerminateActions2(int j)
	{
		int num = __p.__offset(76);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ReferenceAllEntity(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReferenceAllEntityBytes()
	{
		return __p.__vector_as_span<int>(78, 4);
	}

	public int[] GetReferenceAllEntityArray()
	{
		return __p.__vector_as_array<int>(78);
	}

	public string _HighlightDataPaths(int j)
	{
		int num = __p.__offset(94);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> Get_FocusDataPathBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] Get_FocusDataPathArray()
	{
		return __p.__vector_as_array<byte>(96);
	}

	public static Offset<IQuest> CreateIQuest(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), EQuest Type = EQuest.None, EQuestSubType SubType = EQuestSubType.None, int Id = 0, int DungeonId = 0, VectorOffset BindSystemsOffset = default(VectorOffset), StringOffset TidNameOffset = default(StringOffset), StringOffset KeyOffset = default(StringOffset), StringOffset TidDescOffset = default(StringOffset), EQuestOnlineType OnlineType = EQuestOnlineType.SingleHangUpOnline, bool IsAutoTrack = false, bool IsAutoCoverCurTrack = false, int RewardId = 0, EQuestRegion RegionId = EQuestRegion.None, int ChapterId = 0, int TagId = 0, int FunctionId = 0, StringOffset RoleIdOffset = default(StringOffset), EDistrubuteType DistributeType = EDistrubuteType.Interact, Offset<IDistributeParams> DistributeParamsOffset = default(Offset<IDistributeParams>), bool IsHideAcceptMarkOnNpc = false, bool IsHideInTaskList = false, Offset<IAccessQuestCondition> ProvideTypeOffset = default(Offset<IAccessQuestCondition>), Offset<IAccessQuestCondition> AutoTrackConditionsOffset = default(Offset<IAccessQuestCondition>), VectorOffset RecommendPreQuestOffset = default(VectorOffset), int RecommendationPriority = 0, Offset<IQuestUnlockDelayTime> UnlockDelayTimeOffset = default(Offset<IQuestUnlockDelayTime>), Offset<IPreShowInfo> PreShowInfoOffset = default(Offset<IPreShowInfo>), Offset<IAddInteractOption> AddInteractOptionOffset = default(Offset<IAddInteractOption>), VectorOffset ActiveActionsOffset = default(VectorOffset), VectorOffset AcceptActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), VectorOffset TerminateActionsOffset = default(VectorOffset), VectorOffset TerminateActions2Offset = default(VectorOffset), VectorOffset ReferenceAllEntityOffset = default(VectorOffset), int ActivityId = 0, Offset<IFocusModeSetting> FocusModeSettingOffset = default(Offset<IFocusModeSetting>), Offset<IHardBattleModeSetting> HardBattleModeSettingOffset = default(Offset<IHardBattleModeSetting>), bool DelayDestroy = false, Offset<IBehaviorTree> TreeOffset = default(Offset<IBehaviorTree>), Offset<IQuestRecallConfig> RecallConfigOffset = default(Offset<IQuestRecallConfig>), Offset<IEntityRefSearchProp> _entityRefSearchOffset = default(Offset<IEntityRefSearchProp>), VectorOffset _highlightDataPathsOffset = default(VectorOffset), StringOffset _focusDataPathOffset = default(StringOffset), uint NullMask = 0u)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(48);
		AddNullMask(builder, NullMask);
		Add_FocusDataPath(builder, _focusDataPathOffset);
		Add_HighlightDataPaths(builder, _highlightDataPathsOffset);
		Add_EntityRefSearch(builder, _entityRefSearchOffset);
		AddRecallConfig(builder, RecallConfigOffset);
		AddTree(builder, TreeOffset);
		AddHardBattleModeSetting(builder, HardBattleModeSettingOffset);
		AddFocusModeSetting(builder, FocusModeSettingOffset);
		AddActivityId(builder, ActivityId);
		AddReferenceAllEntity(builder, ReferenceAllEntityOffset);
		AddTerminateActions2(builder, TerminateActions2Offset);
		AddTerminateActions(builder, TerminateActionsOffset);
		AddFinishActions(builder, FinishActionsOffset);
		AddAcceptActions(builder, AcceptActionsOffset);
		AddActiveActions(builder, ActiveActionsOffset);
		AddAddInteractOption(builder, AddInteractOptionOffset);
		AddPreShowInfo(builder, PreShowInfoOffset);
		AddUnlockDelayTime(builder, UnlockDelayTimeOffset);
		AddRecommendationPriority(builder, RecommendationPriority);
		AddRecommendPreQuest(builder, RecommendPreQuestOffset);
		AddAutoTrackConditions(builder, AutoTrackConditionsOffset);
		AddProvideType(builder, ProvideTypeOffset);
		AddDistributeParams(builder, DistributeParamsOffset);
		AddRoleId(builder, RoleIdOffset);
		AddFunctionId(builder, FunctionId);
		AddTagId(builder, TagId);
		AddChapterId(builder, ChapterId);
		AddRewardId(builder, RewardId);
		AddTidDesc(builder, TidDescOffset);
		AddKey(builder, KeyOffset);
		AddTidName(builder, TidNameOffset);
		AddBindSystems(builder, BindSystemsOffset);
		AddDungeonId(builder, DungeonId);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddDelayDestroy(builder, DelayDestroy);
		AddIsHideInTaskList(builder, IsHideInTaskList);
		AddIsHideAcceptMarkOnNpc(builder, IsHideAcceptMarkOnNpc);
		AddDistributeType(builder, DistributeType);
		AddRegionId(builder, RegionId);
		AddIsAutoCoverCurTrack(builder, IsAutoCoverCurTrack);
		AddIsAutoTrack(builder, IsAutoTrack);
		AddOnlineType(builder, OnlineType);
		AddSubType(builder, SubType);
		AddType(builder, Type);
		return EndIQuest(builder);
	}

	public static void StartIQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(48);
	}

	public static void AddObjType(FlatBufferBuilder builder, StringOffset objTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, objTypeOffset.Value, 0);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReference(FlatBufferBuilder builder, VectorOffset referenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, referenceOffset.Value, 0);
	}

	public static VectorOffset CreateReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWeakReference(FlatBufferBuilder builder, VectorOffset weakReferenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, weakReferenceOffset.Value, 0);
	}

	public static VectorOffset CreateWeakReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWeakReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddType(FlatBufferBuilder builder, EQuest type)
	{
		builder.AddByte(4, (byte)type, (byte)0);
	}

	public static void AddSubType(FlatBufferBuilder builder, EQuestSubType subType)
	{
		builder.AddByte(5, (byte)subType, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(6, id, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(7, dungeonId, 0);
	}

	public static void AddBindSystems(FlatBufferBuilder builder, VectorOffset bindSystemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, bindSystemsOffset.Value, 0);
	}

	public static VectorOffset CreateBindSystemsVector(FlatBufferBuilder builder, ESystemModuleName[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, ESystemModuleName[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ESystemModuleName>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, ArraySegment<ESystemModuleName> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ESystemModuleName>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ESystemModuleName>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBindSystemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTidName(FlatBufferBuilder builder, StringOffset tidNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, tidNameOffset.Value, 0);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, keyOffset.Value, 0);
	}

	public static void AddTidDesc(FlatBufferBuilder builder, StringOffset tidDescOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, tidDescOffset.Value, 0);
	}

	public static void AddOnlineType(FlatBufferBuilder builder, EQuestOnlineType onlineType)
	{
		builder.AddByte(12, (byte)onlineType, (byte)0);
	}

	public static void AddIsAutoTrack(FlatBufferBuilder builder, bool isAutoTrack)
	{
		builder.AddBool(13, isAutoTrack, false);
	}

	public static void AddIsAutoCoverCurTrack(FlatBufferBuilder builder, bool isAutoCoverCurTrack)
	{
		builder.AddBool(14, isAutoCoverCurTrack, false);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(15, rewardId, 0);
	}

	public static void AddRegionId(FlatBufferBuilder builder, EQuestRegion regionId)
	{
		builder.AddByte(16, (byte)regionId, (byte)0);
	}

	public static void AddChapterId(FlatBufferBuilder builder, int chapterId)
	{
		builder.AddInt(17, chapterId, 0);
	}

	public static void AddTagId(FlatBufferBuilder builder, int tagId)
	{
		builder.AddInt(18, tagId, 0);
	}

	public static void AddFunctionId(FlatBufferBuilder builder, int functionId)
	{
		builder.AddInt(19, functionId, 0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, StringOffset roleIdOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, roleIdOffset.Value, 0);
	}

	public static void AddDistributeType(FlatBufferBuilder builder, EDistrubuteType distributeType)
	{
		builder.AddByte(21, (byte)distributeType, (byte)0);
	}

	public static void AddDistributeParams(FlatBufferBuilder builder, Offset<IDistributeParams> distributeParamsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, distributeParamsOffset.Value, 0);
	}

	public static void AddIsHideAcceptMarkOnNpc(FlatBufferBuilder builder, bool isHideAcceptMarkOnNpc)
	{
		builder.AddBool(23, isHideAcceptMarkOnNpc, false);
	}

	public static void AddIsHideInTaskList(FlatBufferBuilder builder, bool isHideInTaskList)
	{
		builder.AddBool(24, isHideInTaskList, false);
	}

	public static void AddProvideType(FlatBufferBuilder builder, Offset<IAccessQuestCondition> provideTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, provideTypeOffset.Value, 0);
	}

	public static void AddAutoTrackConditions(FlatBufferBuilder builder, Offset<IAccessQuestCondition> autoTrackConditionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, autoTrackConditionsOffset.Value, 0);
	}

	public static void AddRecommendPreQuest(FlatBufferBuilder builder, VectorOffset recommendPreQuestOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, recommendPreQuestOffset.Value, 0);
	}

	public static VectorOffset CreateRecommendPreQuestVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRecommendPreQuestVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecommendPreQuestVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRecommendPreQuestVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRecommendPreQuestVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRecommendationPriority(FlatBufferBuilder builder, int recommendationPriority)
	{
		builder.AddInt(28, recommendationPriority, 0);
	}

	public static void AddUnlockDelayTime(FlatBufferBuilder builder, Offset<IQuestUnlockDelayTime> unlockDelayTimeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, unlockDelayTimeOffset.Value, 0);
	}

	public static void AddPreShowInfo(FlatBufferBuilder builder, Offset<IPreShowInfo> preShowInfoOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, preShowInfoOffset.Value, 0);
	}

	public static void AddAddInteractOption(FlatBufferBuilder builder, Offset<IAddInteractOption> addInteractOptionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, addInteractOptionOffset.Value, 0);
	}

	public static void AddActiveActions(FlatBufferBuilder builder, VectorOffset activeActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, activeActionsOffset.Value, 0);
	}

	public static VectorOffset CreateActiveActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActiveActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActiveActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAcceptActions(FlatBufferBuilder builder, VectorOffset acceptActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, acceptActionsOffset.Value, 0);
	}

	public static VectorOffset CreateAcceptActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAcceptActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishActions(FlatBufferBuilder builder, VectorOffset finishActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(34, finishActionsOffset.Value, 0);
	}

	public static VectorOffset CreateFinishActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinishActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTerminateActions(FlatBufferBuilder builder, VectorOffset terminateActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(35, terminateActionsOffset.Value, 0);
	}

	public static VectorOffset CreateTerminateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTerminateActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTerminateActions2(FlatBufferBuilder builder, VectorOffset terminateActions2Offset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(36, terminateActions2Offset.Value, 0);
	}

	public static VectorOffset CreateTerminateActions2Vector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActions2VectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActions2VectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTerminateActions2VectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTerminateActions2Vector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReferenceAllEntity(FlatBufferBuilder builder, VectorOffset referenceAllEntityOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(37, referenceAllEntityOffset.Value, 0);
	}

	public static VectorOffset CreateReferenceAllEntityVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReferenceAllEntityVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(38, activityId, 0);
	}

	public static void AddFocusModeSetting(FlatBufferBuilder builder, Offset<IFocusModeSetting> focusModeSettingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, focusModeSettingOffset.Value, 0);
	}

	public static void AddHardBattleModeSetting(FlatBufferBuilder builder, Offset<IHardBattleModeSetting> hardBattleModeSettingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(40, hardBattleModeSettingOffset.Value, 0);
	}

	public static void AddDelayDestroy(FlatBufferBuilder builder, bool delayDestroy)
	{
		builder.AddBool(41, delayDestroy, false);
	}

	public static void AddTree(FlatBufferBuilder builder, Offset<IBehaviorTree> treeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(42, treeOffset.Value, 0);
	}

	public static void AddRecallConfig(FlatBufferBuilder builder, Offset<IQuestRecallConfig> recallConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(43, recallConfigOffset.Value, 0);
	}

	public static void Add_EntityRefSearch(FlatBufferBuilder builder, Offset<IEntityRefSearchProp> _EntityRefSearchOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(44, _EntityRefSearchOffset.Value, 0);
	}

	public static void Add_HighlightDataPaths(FlatBufferBuilder builder, VectorOffset _HighlightDataPathsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(45, _HighlightDataPathsOffset.Value, 0);
	}

	public static VectorOffset Create_HighlightDataPathsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_HighlightDataPathsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FocusDataPath(FlatBufferBuilder builder, StringOffset _FocusDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(46, _FocusDataPathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(47, nullMask, 0u);
	}

	public static Offset<IQuest> EndIQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuest>(builder.EndTable());
	}

	public IQuestT UnPack()
	{
		IQuestT questT = new IQuestT();
		UnPackTo(questT);
		return questT;
	}

	public void UnPackTo(IQuestT _o)
	{
		_o.ObjType = ObjType;
		_o.Children = new List<string>();
		for (int i = 0; i < ChildrenLength; i++)
		{
			_o.Children.Add(Children(i));
		}
		_o.Reference = new List<string>();
		for (int j = 0; j < ReferenceLength; j++)
		{
			_o.Reference.Add(Reference(j));
		}
		_o.WeakReference = new List<string>();
		for (int k = 0; k < WeakReferenceLength; k++)
		{
			_o.WeakReference.Add(WeakReference(k));
		}
		_o.Type = Type;
		_o.SubType = SubType;
		_o.Id = Id;
		_o.DungeonId = DungeonId;
		_o.BindSystems = new List<ESystemModuleName>();
		for (int l = 0; l < BindSystemsLength; l++)
		{
			_o.BindSystems.Add(BindSystems(l));
		}
		_o.TidName = TidName;
		_o.Key = Key;
		_o.TidDesc = TidDesc;
		_o.OnlineType = OnlineType;
		_o.IsAutoTrack = IsAutoTrack;
		_o.IsAutoCoverCurTrack = IsAutoCoverCurTrack;
		_o.RewardId = RewardId;
		_o.RegionId = RegionId;
		_o.ChapterId = ChapterId;
		_o.TagId = TagId;
		_o.FunctionId = FunctionId;
		_o.RoleId = RoleId;
		_o.DistributeType = DistributeType;
		_o.DistributeParams = (DistributeParams.HasValue ? DistributeParams.Value.UnPack() : null);
		_o.IsHideAcceptMarkOnNpc = IsHideAcceptMarkOnNpc;
		_o.IsHideInTaskList = IsHideInTaskList;
		_o.ProvideType = (ProvideType.HasValue ? ProvideType.Value.UnPack() : null);
		_o.AutoTrackConditions = (AutoTrackConditions.HasValue ? AutoTrackConditions.Value.UnPack() : null);
		_o.RecommendPreQuest = new List<int>();
		for (int m = 0; m < RecommendPreQuestLength; m++)
		{
			_o.RecommendPreQuest.Add(RecommendPreQuest(m));
		}
		_o.RecommendationPriority = RecommendationPriority;
		_o.UnlockDelayTime = (UnlockDelayTime.HasValue ? UnlockDelayTime.Value.UnPack() : null);
		_o.PreShowInfo = (PreShowInfo.HasValue ? PreShowInfo.Value.UnPack() : null);
		_o.AddInteractOption = (AddInteractOption.HasValue ? AddInteractOption.Value.UnPack() : null);
		_o.ActiveActions = new List<IActionInfoT>();
		for (int n = 0; n < ActiveActionsLength; n++)
		{
			_o.ActiveActions.Add(ActiveActions(n).HasValue ? ActiveActions(n).Value.UnPack() : null);
		}
		_o.AcceptActions = new List<IActionInfoT>();
		for (int num = 0; num < AcceptActionsLength; num++)
		{
			_o.AcceptActions.Add(AcceptActions(num).HasValue ? AcceptActions(num).Value.UnPack() : null);
		}
		_o.FinishActions = new List<IActionInfoT>();
		for (int num2 = 0; num2 < FinishActionsLength; num2++)
		{
			_o.FinishActions.Add(FinishActions(num2).HasValue ? FinishActions(num2).Value.UnPack() : null);
		}
		_o.TerminateActions = new List<IActionInfoT>();
		for (int num3 = 0; num3 < TerminateActionsLength; num3++)
		{
			_o.TerminateActions.Add(TerminateActions(num3).HasValue ? TerminateActions(num3).Value.UnPack() : null);
		}
		_o.TerminateActions2 = new List<IActionInfoT>();
		for (int num4 = 0; num4 < TerminateActions2Length; num4++)
		{
			_o.TerminateActions2.Add(TerminateActions2(num4).HasValue ? TerminateActions2(num4).Value.UnPack() : null);
		}
		_o.ReferenceAllEntity = new List<int>();
		for (int num5 = 0; num5 < ReferenceAllEntityLength; num5++)
		{
			_o.ReferenceAllEntity.Add(ReferenceAllEntity(num5));
		}
		_o.ActivityId = ActivityId;
		_o.FocusModeSetting = (FocusModeSetting.HasValue ? FocusModeSetting.Value.UnPack() : null);
		_o.HardBattleModeSetting = (HardBattleModeSetting.HasValue ? HardBattleModeSetting.Value.UnPack() : null);
		_o.DelayDestroy = DelayDestroy;
		_o.Tree = (Tree.HasValue ? Tree.Value.UnPack() : null);
		_o.RecallConfig = (RecallConfig.HasValue ? RecallConfig.Value.UnPack() : null);
		_o._EntityRefSearch = (_EntityRefSearch.HasValue ? _EntityRefSearch.Value.UnPack() : null);
		_o._HighlightDataPaths = new List<string>();
		for (int num6 = 0; num6 < _HighlightDataPathsLength; num6++)
		{
			_o._HighlightDataPaths.Add(_HighlightDataPaths(num6));
		}
		_o._FocusDataPath = _FocusDataPath;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuest> Pack(FlatBufferBuilder builder, IQuestT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset objTypeOffset = ((_o.ObjType == null) ? default(StringOffset) : builder.CreateString(_o.ObjType));
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			StringOffset[] array = new StringOffset[_o.Children.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Children[i]);
			}
			childrenOffset = CreateChildrenVector(builder, array);
		}
		VectorOffset referenceOffset = default;
		if (_o.Reference != null)
		{
			StringOffset[] array2 = new StringOffset[_o.Reference.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.Reference[j]);
			}
			referenceOffset = CreateReferenceVector(builder, array2);
		}
		VectorOffset weakReferenceOffset = default;
		if (_o.WeakReference != null)
		{
			StringOffset[] array3 = new StringOffset[_o.WeakReference.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.WeakReference[k]);
			}
			weakReferenceOffset = CreateWeakReferenceVector(builder, array3);
		}
		VectorOffset bindSystemsOffset = default;
		if (_o.BindSystems != null)
		{
			ESystemModuleName[] data = _o.BindSystems.ToArray();
			bindSystemsOffset = CreateBindSystemsVector(builder, data);
		}
		StringOffset tidNameOffset = ((_o.TidName == null) ? default(StringOffset) : builder.CreateString(_o.TidName));
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		StringOffset tidDescOffset = ((_o.TidDesc == null) ? default(StringOffset) : builder.CreateString(_o.TidDesc));
		StringOffset roleIdOffset = ((_o.RoleId == null) ? default(StringOffset) : builder.CreateString(_o.RoleId));
		Offset<IDistributeParams> distributeParamsOffset = ((_o.DistributeParams == null) ? default(Offset<IDistributeParams>) : IDistributeParams.Pack(builder, _o.DistributeParams));
		Offset<IAccessQuestCondition> provideTypeOffset = ((_o.ProvideType == null) ? default(Offset<IAccessQuestCondition>) : IAccessQuestCondition.Pack(builder, _o.ProvideType));
		Offset<IAccessQuestCondition> autoTrackConditionsOffset = ((_o.AutoTrackConditions == null) ? default(Offset<IAccessQuestCondition>) : IAccessQuestCondition.Pack(builder, _o.AutoTrackConditions));
		VectorOffset recommendPreQuestOffset = default;
		if (_o.RecommendPreQuest != null)
		{
			int[] data2 = _o.RecommendPreQuest.ToArray();
			recommendPreQuestOffset = CreateRecommendPreQuestVector(builder, data2);
		}
		Offset<IQuestUnlockDelayTime> unlockDelayTimeOffset = ((_o.UnlockDelayTime == null) ? default(Offset<IQuestUnlockDelayTime>) : IQuestUnlockDelayTime.Pack(builder, _o.UnlockDelayTime));
		Offset<IPreShowInfo> preShowInfoOffset = ((_o.PreShowInfo == null) ? default(Offset<IPreShowInfo>) : IPreShowInfo.Pack(builder, _o.PreShowInfo));
		Offset<IAddInteractOption> addInteractOptionOffset = ((_o.AddInteractOption == null) ? default(Offset<IAddInteractOption>) : IAddInteractOption.Pack(builder, _o.AddInteractOption));
		VectorOffset activeActionsOffset = default;
		if (_o.ActiveActions != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.ActiveActions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.ActiveActions[l]);
			}
			activeActionsOffset = CreateActiveActionsVector(builder, array4);
		}
		VectorOffset acceptActionsOffset = default;
		if (_o.AcceptActions != null)
		{
			Offset<IActionInfo>[] array5 = new Offset<IActionInfo>[_o.AcceptActions.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IActionInfo.Pack(builder, _o.AcceptActions[m]);
			}
			acceptActionsOffset = CreateAcceptActionsVector(builder, array5);
		}
		VectorOffset finishActionsOffset = default;
		if (_o.FinishActions != null)
		{
			Offset<IActionInfo>[] array6 = new Offset<IActionInfo>[_o.FinishActions.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = IActionInfo.Pack(builder, _o.FinishActions[n]);
			}
			finishActionsOffset = CreateFinishActionsVector(builder, array6);
		}
		VectorOffset terminateActionsOffset = default;
		if (_o.TerminateActions != null)
		{
			Offset<IActionInfo>[] array7 = new Offset<IActionInfo>[_o.TerminateActions.Count];
			for (int num = 0; num < array7.Length; num++)
			{
				array7[num] = IActionInfo.Pack(builder, _o.TerminateActions[num]);
			}
			terminateActionsOffset = CreateTerminateActionsVector(builder, array7);
		}
		VectorOffset terminateActions2Offset = default;
		if (_o.TerminateActions2 != null)
		{
			Offset<IActionInfo>[] array8 = new Offset<IActionInfo>[_o.TerminateActions2.Count];
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				array8[num2] = IActionInfo.Pack(builder, _o.TerminateActions2[num2]);
			}
			terminateActions2Offset = CreateTerminateActions2Vector(builder, array8);
		}
		VectorOffset referenceAllEntityOffset = default;
		if (_o.ReferenceAllEntity != null)
		{
			int[] data3 = _o.ReferenceAllEntity.ToArray();
			referenceAllEntityOffset = CreateReferenceAllEntityVector(builder, data3);
		}
		Offset<IFocusModeSetting> focusModeSettingOffset = ((_o.FocusModeSetting == null) ? default(Offset<IFocusModeSetting>) : IFocusModeSetting.Pack(builder, _o.FocusModeSetting));
		Offset<IHardBattleModeSetting> hardBattleModeSettingOffset = ((_o.HardBattleModeSetting == null) ? default(Offset<IHardBattleModeSetting>) : IHardBattleModeSetting.Pack(builder, _o.HardBattleModeSetting));
		Offset<IBehaviorTree> treeOffset = ((_o.Tree == null) ? default(Offset<IBehaviorTree>) : IBehaviorTree.Pack(builder, _o.Tree));
		Offset<IQuestRecallConfig> recallConfigOffset = ((_o.RecallConfig == null) ? default(Offset<IQuestRecallConfig>) : IQuestRecallConfig.Pack(builder, _o.RecallConfig));
		Offset<IEntityRefSearchProp> entityRefSearchOffset = ((_o._EntityRefSearch == null) ? default(Offset<IEntityRefSearchProp>) : IEntityRefSearchProp.Pack(builder, _o._EntityRefSearch));
		VectorOffset highlightDataPathsOffset = default;
		if (_o._HighlightDataPaths != null)
		{
			StringOffset[] array9 = new StringOffset[_o._HighlightDataPaths.Count];
			for (int num3 = 0; num3 < array9.Length; num3++)
			{
				array9[num3] = builder.CreateString(_o._HighlightDataPaths[num3]);
			}
			highlightDataPathsOffset = Create_HighlightDataPathsVector(builder, array9);
		}
		StringOffset focusDataPathOffset = ((_o._FocusDataPath == null) ? default(StringOffset) : builder.CreateString(_o._FocusDataPath));
		return CreateIQuest(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Type, _o.SubType, _o.Id, _o.DungeonId, bindSystemsOffset, tidNameOffset, keyOffset, tidDescOffset, _o.OnlineType, _o.IsAutoTrack, _o.IsAutoCoverCurTrack, _o.RewardId, _o.RegionId, _o.ChapterId, _o.TagId, _o.FunctionId, roleIdOffset, _o.DistributeType, distributeParamsOffset, _o.IsHideAcceptMarkOnNpc, _o.IsHideInTaskList, provideTypeOffset, autoTrackConditionsOffset, recommendPreQuestOffset, _o.RecommendationPriority, unlockDelayTimeOffset, preShowInfoOffset, addInteractOptionOffset, activeActionsOffset, acceptActionsOffset, finishActionsOffset, terminateActionsOffset, terminateActions2Offset, referenceAllEntityOffset, _o.ActivityId, focusModeSettingOffset, hardBattleModeSettingOffset, _o.DelayDestroy, treeOffset, recallConfigOffset, entityRefSearchOffset, highlightDataPathsOffset, focusDataPathOffset, _o.NullMask);
	}
}
