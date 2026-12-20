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
}
