using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IChildQuestBtNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBtNode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBtNode.Start;
			}
			return (EBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public string Desc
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

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool _FoldedForTree
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Disabled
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

	public int RewardId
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

	public EItemGetUiType RewardGetUiType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EItemGetUiType.None;
			}
			return (EItemGetUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IItemGetUiConfigSpecialQuest? RewardGetUiConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IItemGetUiConfigSpecialQuest).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool HideTip
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidTip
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

	public bool ShowTipBeforeEnterActions
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowNavigation
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ENavigationStyle NavigationStyle
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return ENavigationStyle.Default;
			}
			return (ENavigationStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AlwaysShowNavigation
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

	public int EnterActionsLength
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

	public int FinishActionsLength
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

	public ITrackTarget? TrackTarget
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TChildQuestCondition ConditionType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return TChildQuestCondition.NONE;
			}
			return (TChildQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool HideUi
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool HideUiExceptTaskList
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TSaveConfig SaveConfigType
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return TSaveConfig.NONE;
			}
			return (TSaveConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CustomIcon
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

	public int CustomTrackUiPrefabId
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

	public int StuckCheckLength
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

	public ITrackAreaText? ModifyTrackAreaText
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackAreaText).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackCustomBoard? TrackCustomBoard
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackCustomBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildQuestBtNode GetRootAsIChildQuestBtNode(ByteBuffer _bb)
	{
		return GetRootAsIChildQuestBtNode(_bb, default);
	}

	public static IChildQuestBtNode GetRootAsIChildQuestBtNode(ByteBuffer _bb, IChildQuestBtNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildQuestBtNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidTipBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTidTipArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public IActionInfo? EnterActions(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? FinishActions(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? Condition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAtomicProcess ConditionAsIAtomicProcess()
	{
		return this.Condition<IAtomicProcess>().Value;
	}

	public IAwakeAndLoadEntityCondition ConditionAsIAwakeAndLoadEntityCondition()
	{
		return this.Condition<IAwakeAndLoadEntityCondition>().Value;
	}

	public ICheckActivityStateCondition ConditionAsICheckActivityStateCondition()
	{
		return this.Condition<ICheckActivityStateCondition>().Value;
	}

	public ICheckClientConditionGroupQuestCondition ConditionAsICheckClientConditionGroupQuestCondition()
	{
		return this.Condition<ICheckClientConditionGroupQuestCondition>().Value;
	}

	public ICheckConditionGroupQuestCondition ConditionAsICheckConditionGroupQuestCondition()
	{
		return this.Condition<ICheckConditionGroupQuestCondition>().Value;
	}

	public ICheckEntityStateQuestCondition ConditionAsICheckEntityStateQuestCondition()
	{
		return this.Condition<ICheckEntityStateQuestCondition>().Value;
	}

	public ICheckLevelPlayQuestCondition ConditionAsICheckLevelPlayQuestCondition()
	{
		return this.Condition<ICheckLevelPlayQuestCondition>().Value;
	}

	public ICheckPlayerInputCondition ConditionAsICheckPlayerInputCondition()
	{
		return this.Condition<ICheckPlayerInputCondition>().Value;
	}

	public ICheckSpringFestivalGameplayCompleted ConditionAsICheckSpringFestivalGameplayCompleted()
	{
		return this.Condition<ICheckSpringFestivalGameplayCompleted>().Value;
	}

	public ICheckTargetBattleAttributeCondition ConditionAsICheckTargetBattleAttributeCondition()
	{
		return this.Condition<ICheckTargetBattleAttributeCondition>().Value;
	}

	public ICheckTrapDefenseEventCondition ConditionAsICheckTrapDefenseEventCondition()
	{
		return this.Condition<ICheckTrapDefenseEventCondition>().Value;
	}

	public ICheckUiGameQuestCondition ConditionAsICheckUiGameQuestCondition()
	{
		return this.Condition<ICheckUiGameQuestCondition>().Value;
	}

	public ICompareActorVar ConditionAsICompareActorVar()
	{
		return this.Condition<ICompareActorVar>().Value;
	}

	public ICompareVarConditionInChildQuest ConditionAsICompareVarConditionInChildQuest()
	{
		return this.Condition<ICompareVarConditionInChildQuest>().Value;
	}

	public ICrossSceneSyncKillMonster ConditionAsICrossSceneSyncKillMonster()
	{
		return this.Condition<ICrossSceneSyncKillMonster>().Value;
	}

	public IDetectCombatState2Condition ConditionAsIDetectCombatState2Condition()
	{
		return this.Condition<IDetectCombatState2Condition>().Value;
	}

	public IDetectCombatStateCondition ConditionAsIDetectCombatStateCondition()
	{
		return this.Condition<IDetectCombatStateCondition>().Value;
	}

	public IDoInteractQuestCondition ConditionAsIDoInteractQuestCondition()
	{
		return this.Condition<IDoInteractQuestCondition>().Value;
	}

	public IEnterDungeonCondition ConditionAsIEnterDungeonCondition()
	{
		return this.Condition<IEnterDungeonCondition>().Value;
	}

	public IFinishArcadeGameplay ConditionAsIFinishArcadeGameplay()
	{
		return this.Condition<IFinishArcadeGameplay>().Value;
	}

	public IFinishBvbChallenge ConditionAsIFinishBvbChallenge()
	{
		return this.Condition<IFinishBvbChallenge>().Value;
	}

	public IFinishDungeonQuestCondition ConditionAsIFinishDungeonQuestCondition()
	{
		return this.Condition<IFinishDungeonQuestCondition>().Value;
	}

	public IFinishFlipperCondition ConditionAsIFinishFlipperCondition()
	{
		return this.Condition<IFinishFlipperCondition>().Value;
	}

	public IFinishJellyfishReturnCondition ConditionAsIFinishJellyfishReturnCondition()
	{
		return this.Condition<IFinishJellyfishReturnCondition>().Value;
	}

	public IFinishKuroSimpleCombatKillMonster ConditionAsIFinishKuroSimpleCombatKillMonster()
	{
		return this.Condition<IFinishKuroSimpleCombatKillMonster>().Value;
	}

	public IFinishKurotatoCondition ConditionAsIFinishKurotatoCondition()
	{
		return this.Condition<IFinishKurotatoCondition>().Value;
	}

	public IFinishRhythmSpaceshipCondition ConditionAsIFinishRhythmSpaceshipCondition()
	{
		return this.Condition<IFinishRhythmSpaceshipCondition>().Value;
	}

	public IFinishRoleTowerCondition ConditionAsIFinishRoleTowerCondition()
	{
		return this.Condition<IFinishRoleTowerCondition>().Value;
	}

	public IFinishRollBlock ConditionAsIFinishRollBlock()
	{
		return this.Condition<IFinishRollBlock>().Value;
	}

	public IFinishSurvivorsRougeCondition ConditionAsIFinishSurvivorsRougeCondition()
	{
		return this.Condition<IFinishSurvivorsRougeCondition>().Value;
	}

	public IFinishTetris ConditionAsIFinishTetris()
	{
		return this.Condition<IFinishTetris>().Value;
	}

	public IFinishTrapDefenseCondition ConditionAsIFinishTrapDefenseCondition()
	{
		return this.Condition<IFinishTrapDefenseCondition>().Value;
	}

	public IGetItemQuestCondition ConditionAsIGetItemQuestCondition()
	{
		return this.Condition<IGetItemQuestCondition>().Value;
	}

	public IGetSkillQuestCondition ConditionAsIGetSkillQuestCondition()
	{
		return this.Condition<IGetSkillQuestCondition>().Value;
	}

	public IGuideCondition ConditionAsIGuideCondition()
	{
		return this.Condition<IGuideCondition>().Value;
	}

	public IHandInItemsCondition ConditionAsIHandInItemsCondition()
	{
		return this.Condition<IHandInItemsCondition>().Value;
	}

	public IInformationViewCheckCondition ConditionAsIInformationViewCheckCondition()
	{
		return this.Condition<IInformationViewCheckCondition>().Value;
	}

	public IKillChildQuestCondition ConditionAsIKillChildQuestCondition()
	{
		return this.Condition<IKillChildQuestCondition>().Value;
	}

	public ILeaveDungeonCondition ConditionAsILeaveDungeonCondition()
	{
		return this.Condition<ILeaveDungeonCondition>().Value;
	}

	public IListenToEvent ConditionAsIListenToEvent()
	{
		return this.Condition<IListenToEvent>().Value;
	}

	public IMonsterCreatorQuestCondition ConditionAsIMonsterCreatorQuestCondition()
	{
		return this.Condition<IMonsterCreatorQuestCondition>().Value;
	}

	public INewHandInItemsCondition ConditionAsINewHandInItemsCondition()
	{
		return this.Condition<INewHandInItemsCondition>().Value;
	}

	public IParallaxAlignQuestCondition ConditionAsIParallaxAlignQuestCondition()
	{
		return this.Condition<IParallaxAlignQuestCondition>().Value;
	}

	public IParkourQuestCondition ConditionAsIParkourQuestCondition()
	{
		return this.Condition<IParkourQuestCondition>().Value;
	}

	public IPlaybackShowTimelineQuestCondition ConditionAsIPlaybackShowTimelineQuestCondition()
	{
		return this.Condition<IPlaybackShowTimelineQuestCondition>().Value;
	}

	public IPlayFlowQuestCondition ConditionAsIPlayFlowQuestCondition()
	{
		return this.Condition<IPlayFlowQuestCondition>().Value;
	}

	public IProgramSpecialProcess ConditionAsIProgramSpecialProcess()
	{
		return this.Condition<IProgramSpecialProcess>().Value;
	}

	public IReachAreaQuestCondition ConditionAsIReachAreaQuestCondition()
	{
		return this.Condition<IReachAreaQuestCondition>().Value;
	}

	public IReadMailCondition ConditionAsIReadMailCondition()
	{
		return this.Condition<IReadMailCondition>().Value;
	}

	public IReadPhoneMessageQuestCondition ConditionAsIReadPhoneMessageQuestCondition()
	{
		return this.Condition<IReadPhoneMessageQuestCondition>().Value;
	}

	public IReceiveTelecomChildQuestCondition ConditionAsIReceiveTelecomChildQuestCondition()
	{
		return this.Condition<IReceiveTelecomChildQuestCondition>().Value;
	}

	public IScheduleTimeCondition ConditionAsIScheduleTimeCondition()
	{
		return this.Condition<IScheduleTimeCondition>().Value;
	}

	public IShowUiCondition ConditionAsIShowUiCondition()
	{
		return this.Condition<IShowUiCondition>().Value;
	}

	public ITakePhoto2Condition ConditionAsITakePhoto2Condition()
	{
		return this.Condition<ITakePhoto2Condition>().Value;
	}

	public ITakePhotoCondition ConditionAsITakePhotoCondition()
	{
		return this.Condition<ITakePhotoCondition>().Value;
	}

	public ITimerQuestCondition ConditionAsITimerQuestCondition()
	{
		return this.Condition<ITimerQuestCondition>().Value;
	}

	public ITimeScaledPhotograph ConditionAsITimeScaledPhotograph()
	{
		return this.Condition<ITimeScaledPhotograph>().Value;
	}

	public IUseItemCondition ConditionAsIUseItemCondition()
	{
		return this.Condition<IUseItemCondition>().Value;
	}

	public IUseSkillQuestCondition ConditionAsIUseSkillQuestCondition()
	{
		return this.Condition<IUseSkillQuestCondition>().Value;
	}

	public IUseWeatherSwitchCondition ConditionAsIUseWeatherSwitchCondition()
	{
		return this.Condition<IUseWeatherSwitchCondition>().Value;
	}

	public IVisionSystemQuestCondition ConditionAsIVisionSystemQuestCondition()
	{
		return this.Condition<IVisionSystemQuestCondition>().Value;
	}

	public IWaitBattleCondition ConditionAsIWaitBattleCondition()
	{
		return this.Condition<IWaitBattleCondition>().Value;
	}

	public IWaitTimeCondition ConditionAsIWaitTimeCondition()
	{
		return this.Condition<IWaitTimeCondition>().Value;
	}

	public IWaitUntilLevelSequenceReachMark ConditionAsIWaitUntilLevelSequenceReachMark()
	{
		return this.Condition<IWaitUntilLevelSequenceReachMark>().Value;
	}

	public IWalkingPatternCondition ConditionAsIWalkingPatternCondition()
	{
		return this.Condition<IWalkingPatternCondition>().Value;
	}

	public TTable? SaveConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISaveNew SaveConfigAsISaveNew()
	{
		return this.SaveConfig<ISaveNew>().Value;
	}

	public ISavePoint SaveConfigAsISavePoint()
	{
		return this.SaveConfig<ISavePoint>().Value;
	}

	public IStuckCheckCondition? StuckCheck(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return null;
		}
		return default(IStuckCheckCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IChildQuestBtNode> CreateIChildQuestBtNode(FlatBufferBuilder builder, EBtNode Type = EBtNode.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), Offset<IFixProcessor> FixProcessorOffset = default(Offset<IFixProcessor>), bool _foldedForTree = false, bool Disabled = false, int RewardId = 0, EItemGetUiType RewardGetUiType = EItemGetUiType.None, Offset<IItemGetUiConfigSpecialQuest> RewardGetUiConfigOffset = default(Offset<IItemGetUiConfigSpecialQuest>), bool HideTip = false, StringOffset TidTipOffset = default(StringOffset), bool ShowTipBeforeEnterActions = false, bool ShowNavigation = false, ENavigationStyle NavigationStyle = ENavigationStyle.Default, bool AlwaysShowNavigation = false, VectorOffset EnterActionsOffset = default(VectorOffset), VectorOffset FinishActionsOffset = default(VectorOffset), Offset<ITrackTarget> TrackTargetOffset = default(Offset<ITrackTarget>), TChildQuestCondition Condition_type = TChildQuestCondition.NONE, int ConditionOffset = 0, bool HideUi = false, bool HideUiExceptTaskList = false, TSaveConfig SaveConfig_type = TSaveConfig.NONE, int SaveConfigOffset = 0, int CustomIcon = 0, int CustomTrackUiPrefabId = 0, VectorOffset StuckCheckOffset = default(VectorOffset), Offset<ITrackAreaText> ModifyTrackAreaTextOffset = default(Offset<ITrackAreaText>), Offset<ITrackCustomBoard> TrackCustomBoardOffset = default(Offset<ITrackCustomBoard>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(30);
		AddTrackCustomBoard(builder, TrackCustomBoardOffset);
		AddModifyTrackAreaText(builder, ModifyTrackAreaTextOffset);
		AddStuckCheck(builder, StuckCheckOffset);
		AddCustomTrackUiPrefabId(builder, CustomTrackUiPrefabId);
		AddCustomIcon(builder, CustomIcon);
		AddSaveConfig(builder, SaveConfigOffset);
		AddCondition(builder, ConditionOffset);
		AddTrackTarget(builder, TrackTargetOffset);
		AddFinishActions(builder, FinishActionsOffset);
		AddEnterActions(builder, EnterActionsOffset);
		AddTidTip(builder, TidTipOffset);
		AddRewardGetUiConfig(builder, RewardGetUiConfigOffset);
		AddRewardId(builder, RewardId);
		AddFixProcessor(builder, FixProcessorOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddSaveConfigType(builder, SaveConfig_type);
		AddHideUiExceptTaskList(builder, HideUiExceptTaskList);
		AddHideUi(builder, HideUi);
		AddConditionType(builder, Condition_type);
		AddAlwaysShowNavigation(builder, AlwaysShowNavigation);
		AddNavigationStyle(builder, NavigationStyle);
		AddShowNavigation(builder, ShowNavigation);
		AddShowTipBeforeEnterActions(builder, ShowTipBeforeEnterActions);
		AddHideTip(builder, HideTip);
		AddRewardGetUiType(builder, RewardGetUiType);
		AddDisabled(builder, Disabled);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndIChildQuestBtNode(builder);
	}

	public static void StartIChildQuestBtNode(FlatBufferBuilder builder)
	{
		builder.StartTable(30);
	}

	public static void AddType(FlatBufferBuilder builder, EBtNode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descOffset.Value, 0);
	}

	public static void AddFixProcessor(FlatBufferBuilder builder, Offset<IFixProcessor> fixProcessorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fixProcessorOffset.Value, 0);
	}

	public static void Add_FoldedForTree(FlatBufferBuilder builder, bool _FoldedForTree)
	{
		builder.AddBool(4, _FoldedForTree, false);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(5, disabled, false);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(6, rewardId, 0);
	}

	public static void AddRewardGetUiType(FlatBufferBuilder builder, EItemGetUiType rewardGetUiType)
	{
		builder.AddByte(7, (byte)rewardGetUiType, (byte)0);
	}

	public static void AddRewardGetUiConfig(FlatBufferBuilder builder, Offset<IItemGetUiConfigSpecialQuest> rewardGetUiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, rewardGetUiConfigOffset.Value, 0);
	}

	public static void AddHideTip(FlatBufferBuilder builder, bool hideTip)
	{
		builder.AddBool(9, hideTip, false);
	}

	public static void AddTidTip(FlatBufferBuilder builder, StringOffset tidTipOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, tidTipOffset.Value, 0);
	}

	public static void AddShowTipBeforeEnterActions(FlatBufferBuilder builder, bool showTipBeforeEnterActions)
	{
		builder.AddBool(11, showTipBeforeEnterActions, false);
	}

	public static void AddShowNavigation(FlatBufferBuilder builder, bool showNavigation)
	{
		builder.AddBool(12, showNavigation, false);
	}

	public static void AddNavigationStyle(FlatBufferBuilder builder, ENavigationStyle navigationStyle)
	{
		builder.AddByte(13, (byte)navigationStyle, (byte)0);
	}

	public static void AddAlwaysShowNavigation(FlatBufferBuilder builder, bool alwaysShowNavigation)
	{
		builder.AddBool(14, alwaysShowNavigation, false);
	}

	public static void AddEnterActions(FlatBufferBuilder builder, VectorOffset enterActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, enterActionsOffset.Value, 0);
	}

	public static VectorOffset CreateEnterActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishActions(FlatBufferBuilder builder, VectorOffset finishActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, finishActionsOffset.Value, 0);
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

	public static void AddTrackTarget(FlatBufferBuilder builder, Offset<ITrackTarget> trackTargetOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, trackTargetOffset.Value, 0);
	}

	public static void AddConditionType(FlatBufferBuilder builder, TChildQuestCondition conditionType)
	{
		builder.AddByte(18, (byte)conditionType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, int conditionOffset)
	{
		builder.AddOffset(19, conditionOffset, 0);
	}

	public static void AddHideUi(FlatBufferBuilder builder, bool hideUi)
	{
		builder.AddBool(20, hideUi, false);
	}

	public static void AddHideUiExceptTaskList(FlatBufferBuilder builder, bool hideUiExceptTaskList)
	{
		builder.AddBool(21, hideUiExceptTaskList, false);
	}

	public static void AddSaveConfigType(FlatBufferBuilder builder, TSaveConfig saveConfigType)
	{
		builder.AddByte(22, (byte)saveConfigType, (byte)0);
	}

	public static void AddSaveConfig(FlatBufferBuilder builder, int saveConfigOffset)
	{
		builder.AddOffset(23, saveConfigOffset, 0);
	}

	public static void AddCustomIcon(FlatBufferBuilder builder, int customIcon)
	{
		builder.AddInt(24, customIcon, 0);
	}

	public static void AddCustomTrackUiPrefabId(FlatBufferBuilder builder, int customTrackUiPrefabId)
	{
		builder.AddInt(25, customTrackUiPrefabId, 0);
	}

	public static void AddStuckCheck(FlatBufferBuilder builder, VectorOffset stuckCheckOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, stuckCheckOffset.Value, 0);
	}

	public static VectorOffset CreateStuckCheckVector(FlatBufferBuilder builder, Offset<IStuckCheckCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStuckCheckVectorBlock(FlatBufferBuilder builder, Offset<IStuckCheckCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStuckCheckCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStuckCheckVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStuckCheckCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStuckCheckCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStuckCheckVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStuckCheckCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStuckCheckVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddModifyTrackAreaText(FlatBufferBuilder builder, Offset<ITrackAreaText> modifyTrackAreaTextOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, modifyTrackAreaTextOffset.Value, 0);
	}

	public static void AddTrackCustomBoard(FlatBufferBuilder builder, Offset<ITrackCustomBoard> trackCustomBoardOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(28, trackCustomBoardOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(29, nullMask, (ushort)0);
	}

	public static Offset<IChildQuestBtNode> EndIChildQuestBtNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildQuestBtNode>(builder.EndTable());
	}

	public IChildQuestBtNodeT UnPack()
	{
		IChildQuestBtNodeT childQuestBtNodeT = new IChildQuestBtNodeT();
		UnPackTo(childQuestBtNodeT);
		return childQuestBtNodeT;
	}

	public void UnPackTo(IChildQuestBtNodeT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Desc = Desc;
		_o.FixProcessor = (FixProcessor.HasValue ? FixProcessor.Value.UnPack() : null);
		_o._FoldedForTree = _FoldedForTree;
		_o.Disabled = Disabled;
		_o.RewardId = RewardId;
		_o.RewardGetUiType = RewardGetUiType;
		_o.RewardGetUiConfig = (RewardGetUiConfig.HasValue ? RewardGetUiConfig.Value.UnPack() : null);
		_o.HideTip = HideTip;
		_o.TidTip = TidTip;
		_o.ShowTipBeforeEnterActions = ShowTipBeforeEnterActions;
		_o.ShowNavigation = ShowNavigation;
		_o.NavigationStyle = NavigationStyle;
		_o.AlwaysShowNavigation = AlwaysShowNavigation;
		_o.EnterActions = new List<IActionInfoT>();
		for (int i = 0; i < EnterActionsLength; i++)
		{
			_o.EnterActions.Add(EnterActions(i).HasValue ? EnterActions(i).Value.UnPack() : null);
		}
		_o.FinishActions = new List<IActionInfoT>();
		for (int j = 0; j < FinishActionsLength; j++)
		{
			_o.FinishActions.Add(FinishActions(j).HasValue ? FinishActions(j).Value.UnPack() : null);
		}
		_o.TrackTarget = (TrackTarget.HasValue ? TrackTarget.Value.UnPack() : null);
		_o.Condition = new TChildQuestConditionUnion();
		_o.Condition.Type = ConditionType;
		switch (ConditionType)
		{
		case TChildQuestCondition.IAtomicProcess:
			_o.Condition.Value = (this.Condition<IAtomicProcess>().HasValue ? this.Condition<IAtomicProcess>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IAwakeAndLoadEntityCondition:
			_o.Condition.Value = (this.Condition<IAwakeAndLoadEntityCondition>().HasValue ? this.Condition<IAwakeAndLoadEntityCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckActivityStateCondition:
			_o.Condition.Value = (this.Condition<ICheckActivityStateCondition>().HasValue ? this.Condition<ICheckActivityStateCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckClientConditionGroupQuestCondition:
			_o.Condition.Value = (this.Condition<ICheckClientConditionGroupQuestCondition>().HasValue ? this.Condition<ICheckClientConditionGroupQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckConditionGroupQuestCondition:
			_o.Condition.Value = (this.Condition<ICheckConditionGroupQuestCondition>().HasValue ? this.Condition<ICheckConditionGroupQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckEntityStateQuestCondition:
			_o.Condition.Value = (this.Condition<ICheckEntityStateQuestCondition>().HasValue ? this.Condition<ICheckEntityStateQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckLevelPlayQuestCondition:
			_o.Condition.Value = (this.Condition<ICheckLevelPlayQuestCondition>().HasValue ? this.Condition<ICheckLevelPlayQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckPlayerInputCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerInputCondition>().HasValue ? this.Condition<ICheckPlayerInputCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckSpringFestivalGameplayCompleted:
			_o.Condition.Value = (this.Condition<ICheckSpringFestivalGameplayCompleted>().HasValue ? this.Condition<ICheckSpringFestivalGameplayCompleted>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckTargetBattleAttributeCondition:
			_o.Condition.Value = (this.Condition<ICheckTargetBattleAttributeCondition>().HasValue ? this.Condition<ICheckTargetBattleAttributeCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckTrapDefenseEventCondition:
			_o.Condition.Value = (this.Condition<ICheckTrapDefenseEventCondition>().HasValue ? this.Condition<ICheckTrapDefenseEventCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICheckUiGameQuestCondition:
			_o.Condition.Value = (this.Condition<ICheckUiGameQuestCondition>().HasValue ? this.Condition<ICheckUiGameQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICompareActorVar:
			_o.Condition.Value = (this.Condition<ICompareActorVar>().HasValue ? this.Condition<ICompareActorVar>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICompareVarConditionInChildQuest:
			_o.Condition.Value = (this.Condition<ICompareVarConditionInChildQuest>().HasValue ? this.Condition<ICompareVarConditionInChildQuest>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ICrossSceneSyncKillMonster:
			_o.Condition.Value = (this.Condition<ICrossSceneSyncKillMonster>().HasValue ? this.Condition<ICrossSceneSyncKillMonster>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IDetectCombatState2Condition:
			_o.Condition.Value = (this.Condition<IDetectCombatState2Condition>().HasValue ? this.Condition<IDetectCombatState2Condition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IDetectCombatStateCondition:
			_o.Condition.Value = (this.Condition<IDetectCombatStateCondition>().HasValue ? this.Condition<IDetectCombatStateCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IDoInteractQuestCondition:
			_o.Condition.Value = (this.Condition<IDoInteractQuestCondition>().HasValue ? this.Condition<IDoInteractQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IEnterDungeonCondition:
			_o.Condition.Value = (this.Condition<IEnterDungeonCondition>().HasValue ? this.Condition<IEnterDungeonCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishArcadeGameplay:
			_o.Condition.Value = (this.Condition<IFinishArcadeGameplay>().HasValue ? this.Condition<IFinishArcadeGameplay>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishBvbChallenge:
			_o.Condition.Value = (this.Condition<IFinishBvbChallenge>().HasValue ? this.Condition<IFinishBvbChallenge>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishDungeonQuestCondition:
			_o.Condition.Value = (this.Condition<IFinishDungeonQuestCondition>().HasValue ? this.Condition<IFinishDungeonQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishFlipperCondition:
			_o.Condition.Value = (this.Condition<IFinishFlipperCondition>().HasValue ? this.Condition<IFinishFlipperCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishJellyfishReturnCondition:
			_o.Condition.Value = (this.Condition<IFinishJellyfishReturnCondition>().HasValue ? this.Condition<IFinishJellyfishReturnCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishKuroSimpleCombatKillMonster:
			_o.Condition.Value = (this.Condition<IFinishKuroSimpleCombatKillMonster>().HasValue ? this.Condition<IFinishKuroSimpleCombatKillMonster>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishKurotatoCondition:
			_o.Condition.Value = (this.Condition<IFinishKurotatoCondition>().HasValue ? this.Condition<IFinishKurotatoCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishRhythmSpaceshipCondition:
			_o.Condition.Value = (this.Condition<IFinishRhythmSpaceshipCondition>().HasValue ? this.Condition<IFinishRhythmSpaceshipCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishRoleTowerCondition:
			_o.Condition.Value = (this.Condition<IFinishRoleTowerCondition>().HasValue ? this.Condition<IFinishRoleTowerCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishRollBlock:
			_o.Condition.Value = (this.Condition<IFinishRollBlock>().HasValue ? this.Condition<IFinishRollBlock>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishSurvivorsRougeCondition:
			_o.Condition.Value = (this.Condition<IFinishSurvivorsRougeCondition>().HasValue ? this.Condition<IFinishSurvivorsRougeCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishTetris:
			_o.Condition.Value = (this.Condition<IFinishTetris>().HasValue ? this.Condition<IFinishTetris>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IFinishTrapDefenseCondition:
			_o.Condition.Value = (this.Condition<IFinishTrapDefenseCondition>().HasValue ? this.Condition<IFinishTrapDefenseCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IGetItemQuestCondition:
			_o.Condition.Value = (this.Condition<IGetItemQuestCondition>().HasValue ? this.Condition<IGetItemQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IGetSkillQuestCondition:
			_o.Condition.Value = (this.Condition<IGetSkillQuestCondition>().HasValue ? this.Condition<IGetSkillQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IGuideCondition:
			_o.Condition.Value = (this.Condition<IGuideCondition>().HasValue ? this.Condition<IGuideCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IHandInItemsCondition:
			_o.Condition.Value = (this.Condition<IHandInItemsCondition>().HasValue ? this.Condition<IHandInItemsCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IInformationViewCheckCondition:
			_o.Condition.Value = (this.Condition<IInformationViewCheckCondition>().HasValue ? this.Condition<IInformationViewCheckCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IKillChildQuestCondition:
			_o.Condition.Value = (this.Condition<IKillChildQuestCondition>().HasValue ? this.Condition<IKillChildQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ILeaveDungeonCondition:
			_o.Condition.Value = (this.Condition<ILeaveDungeonCondition>().HasValue ? this.Condition<ILeaveDungeonCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IListenToEvent:
			_o.Condition.Value = (this.Condition<IListenToEvent>().HasValue ? this.Condition<IListenToEvent>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IMonsterCreatorQuestCondition:
			_o.Condition.Value = (this.Condition<IMonsterCreatorQuestCondition>().HasValue ? this.Condition<IMonsterCreatorQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.INewHandInItemsCondition:
			_o.Condition.Value = (this.Condition<INewHandInItemsCondition>().HasValue ? this.Condition<INewHandInItemsCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IParallaxAlignQuestCondition:
			_o.Condition.Value = (this.Condition<IParallaxAlignQuestCondition>().HasValue ? this.Condition<IParallaxAlignQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IParkourQuestCondition:
			_o.Condition.Value = (this.Condition<IParkourQuestCondition>().HasValue ? this.Condition<IParkourQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IPlaybackShowTimelineQuestCondition:
			_o.Condition.Value = (this.Condition<IPlaybackShowTimelineQuestCondition>().HasValue ? this.Condition<IPlaybackShowTimelineQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IPlayFlowQuestCondition:
			_o.Condition.Value = (this.Condition<IPlayFlowQuestCondition>().HasValue ? this.Condition<IPlayFlowQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IProgramSpecialProcess:
			_o.Condition.Value = (this.Condition<IProgramSpecialProcess>().HasValue ? this.Condition<IProgramSpecialProcess>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IReachAreaQuestCondition:
			_o.Condition.Value = (this.Condition<IReachAreaQuestCondition>().HasValue ? this.Condition<IReachAreaQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IReadMailCondition:
			_o.Condition.Value = (this.Condition<IReadMailCondition>().HasValue ? this.Condition<IReadMailCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IReadPhoneMessageQuestCondition:
			_o.Condition.Value = (this.Condition<IReadPhoneMessageQuestCondition>().HasValue ? this.Condition<IReadPhoneMessageQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IReceiveTelecomChildQuestCondition:
			_o.Condition.Value = (this.Condition<IReceiveTelecomChildQuestCondition>().HasValue ? this.Condition<IReceiveTelecomChildQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IScheduleTimeCondition:
			_o.Condition.Value = (this.Condition<IScheduleTimeCondition>().HasValue ? this.Condition<IScheduleTimeCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IShowUiCondition:
			_o.Condition.Value = (this.Condition<IShowUiCondition>().HasValue ? this.Condition<IShowUiCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ITakePhoto2Condition:
			_o.Condition.Value = (this.Condition<ITakePhoto2Condition>().HasValue ? this.Condition<ITakePhoto2Condition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ITakePhotoCondition:
			_o.Condition.Value = (this.Condition<ITakePhotoCondition>().HasValue ? this.Condition<ITakePhotoCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ITimerQuestCondition:
			_o.Condition.Value = (this.Condition<ITimerQuestCondition>().HasValue ? this.Condition<ITimerQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.ITimeScaledPhotograph:
			_o.Condition.Value = (this.Condition<ITimeScaledPhotograph>().HasValue ? this.Condition<ITimeScaledPhotograph>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IUseItemCondition:
			_o.Condition.Value = (this.Condition<IUseItemCondition>().HasValue ? this.Condition<IUseItemCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IUseSkillQuestCondition:
			_o.Condition.Value = (this.Condition<IUseSkillQuestCondition>().HasValue ? this.Condition<IUseSkillQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IUseWeatherSwitchCondition:
			_o.Condition.Value = (this.Condition<IUseWeatherSwitchCondition>().HasValue ? this.Condition<IUseWeatherSwitchCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IVisionSystemQuestCondition:
			_o.Condition.Value = (this.Condition<IVisionSystemQuestCondition>().HasValue ? this.Condition<IVisionSystemQuestCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IWaitBattleCondition:
			_o.Condition.Value = (this.Condition<IWaitBattleCondition>().HasValue ? this.Condition<IWaitBattleCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IWaitTimeCondition:
			_o.Condition.Value = (this.Condition<IWaitTimeCondition>().HasValue ? this.Condition<IWaitTimeCondition>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IWaitUntilLevelSequenceReachMark:
			_o.Condition.Value = (this.Condition<IWaitUntilLevelSequenceReachMark>().HasValue ? this.Condition<IWaitUntilLevelSequenceReachMark>().Value.UnPack() : null);
			break;
		case TChildQuestCondition.IWalkingPatternCondition:
			_o.Condition.Value = (this.Condition<IWalkingPatternCondition>().HasValue ? this.Condition<IWalkingPatternCondition>().Value.UnPack() : null);
			break;
		}
		_o.HideUi = HideUi;
		_o.HideUiExceptTaskList = HideUiExceptTaskList;
		_o.SaveConfig = new TSaveConfigUnion();
		_o.SaveConfig.Type = SaveConfigType;
		switch (SaveConfigType)
		{
		case TSaveConfig.ISaveNew:
			_o.SaveConfig.Value = (this.SaveConfig<ISaveNew>().HasValue ? this.SaveConfig<ISaveNew>().Value.UnPack() : null);
			break;
		case TSaveConfig.ISavePoint:
			_o.SaveConfig.Value = (this.SaveConfig<ISavePoint>().HasValue ? this.SaveConfig<ISavePoint>().Value.UnPack() : null);
			break;
		}
		_o.CustomIcon = CustomIcon;
		_o.CustomTrackUiPrefabId = CustomTrackUiPrefabId;
		_o.StuckCheck = new List<IStuckCheckConditionT>();
		for (int k = 0; k < StuckCheckLength; k++)
		{
			_o.StuckCheck.Add(StuckCheck(k).HasValue ? StuckCheck(k).Value.UnPack() : null);
		}
		_o.ModifyTrackAreaText = (ModifyTrackAreaText.HasValue ? ModifyTrackAreaText.Value.UnPack() : null);
		_o.TrackCustomBoard = (TrackCustomBoard.HasValue ? TrackCustomBoard.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IChildQuestBtNode> Pack(FlatBufferBuilder builder, IChildQuestBtNodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		Offset<IFixProcessor> fixProcessorOffset = ((_o.FixProcessor == null) ? default(Offset<IFixProcessor>) : IFixProcessor.Pack(builder, _o.FixProcessor));
		Offset<IItemGetUiConfigSpecialQuest> rewardGetUiConfigOffset = ((_o.RewardGetUiConfig == null) ? default(Offset<IItemGetUiConfigSpecialQuest>) : IItemGetUiConfigSpecialQuest.Pack(builder, _o.RewardGetUiConfig));
		StringOffset tidTipOffset = ((_o.TidTip == null) ? default(StringOffset) : builder.CreateString(_o.TidTip));
		VectorOffset enterActionsOffset = default;
		if (_o.EnterActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.EnterActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.EnterActions[i]);
			}
			enterActionsOffset = CreateEnterActionsVector(builder, array);
		}
		VectorOffset finishActionsOffset = default;
		if (_o.FinishActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.FinishActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.FinishActions[j]);
			}
			finishActionsOffset = CreateFinishActionsVector(builder, array2);
		}
		Offset<ITrackTarget> trackTargetOffset = ((_o.TrackTarget == null) ? default(Offset<ITrackTarget>) : ITrackTarget.Pack(builder, _o.TrackTarget));
		TChildQuestCondition condition_type = ((_o.Condition != null) ? _o.Condition.Type : TChildQuestCondition.NONE);
		int conditionOffset = ((_o.Condition != null) ? TChildQuestConditionUnion.Pack(builder, _o.Condition) : 0);
		TSaveConfig saveConfig_type = ((_o.SaveConfig != null) ? _o.SaveConfig.Type : TSaveConfig.NONE);
		int saveConfigOffset = ((_o.SaveConfig != null) ? TSaveConfigUnion.Pack(builder, _o.SaveConfig) : 0);
		VectorOffset stuckCheckOffset = default;
		if (_o.StuckCheck != null)
		{
			Offset<IStuckCheckCondition>[] array3 = new Offset<IStuckCheckCondition>[_o.StuckCheck.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IStuckCheckCondition.Pack(builder, _o.StuckCheck[k]);
			}
			stuckCheckOffset = CreateStuckCheckVector(builder, array3);
		}
		Offset<ITrackAreaText> modifyTrackAreaTextOffset = ((_o.ModifyTrackAreaText == null) ? default(Offset<ITrackAreaText>) : ITrackAreaText.Pack(builder, _o.ModifyTrackAreaText));
		Offset<ITrackCustomBoard> trackCustomBoardOffset = ((_o.TrackCustomBoard == null) ? default(Offset<ITrackCustomBoard>) : ITrackCustomBoard.Pack(builder, _o.TrackCustomBoard));
		return CreateIChildQuestBtNode(builder, _o.Type, _o.Id, descOffset, fixProcessorOffset, _o._FoldedForTree, _o.Disabled, _o.RewardId, _o.RewardGetUiType, rewardGetUiConfigOffset, _o.HideTip, tidTipOffset, _o.ShowTipBeforeEnterActions, _o.ShowNavigation, _o.NavigationStyle, _o.AlwaysShowNavigation, enterActionsOffset, finishActionsOffset, trackTargetOffset, condition_type, conditionOffset, _o.HideUi, _o.HideUiExceptTaskList, saveConfig_type, saveConfigOffset, _o.CustomIcon, _o.CustomTrackUiPrefabId, stuckCheckOffset, modifyTrackAreaTextOffset, trackCustomBoardOffset, _o.NullMask);
	}
}
