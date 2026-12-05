using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestCondition_UnionUnion
{
	public IQuestCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IQuestCondition_UnionUnion()
	{
		Type = IQuestCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IQuestConditionT AsIQuestCondition()
	{
		return As<IQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIQuestCondition(IQuestConditionT _iquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IQuestCondition,
			Value = _iquestcondition
		};
	}

	public IInformationViewCheckConditionT AsIInformationViewCheckCondition()
	{
		return As<IInformationViewCheckConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIInformationViewCheckCondition(IInformationViewCheckConditionT _iinformationviewcheckcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IInformationViewCheckCondition,
			Value = _iinformationviewcheckcondition
		};
	}

	public IUseItemConditionT AsIUseItemCondition()
	{
		return As<IUseItemConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIUseItemCondition(IUseItemConditionT _iuseitemcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IUseItemCondition,
			Value = _iuseitemcondition
		};
	}

	public IGetItemQuestConditionT AsIGetItemQuestCondition()
	{
		return As<IGetItemQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIGetItemQuestCondition(IGetItemQuestConditionT _igetitemquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IGetItemQuestCondition,
			Value = _igetitemquestcondition
		};
	}

	public ICheckEntityStateQuestConditionT AsICheckEntityStateQuestCondition()
	{
		return As<ICheckEntityStateQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckEntityStateQuestCondition(ICheckEntityStateQuestConditionT _icheckentitystatequestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckEntityStateQuestCondition,
			Value = _icheckentitystatequestcondition
		};
	}

	public ICheckLevelPlayQuestConditionT AsICheckLevelPlayQuestCondition()
	{
		return As<ICheckLevelPlayQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckLevelPlayQuestCondition(ICheckLevelPlayQuestConditionT _ichecklevelplayquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckLevelPlayQuestCondition,
			Value = _ichecklevelplayquestcondition
		};
	}

	public ICheckUiGameQuestConditionT AsICheckUiGameQuestCondition()
	{
		return As<ICheckUiGameQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckUiGameQuestCondition(ICheckUiGameQuestConditionT _icheckuigamequestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckUiGameQuestCondition,
			Value = _icheckuigamequestcondition
		};
	}

	public IReadPhoneMessageQuestConditionT AsIReadPhoneMessageQuestCondition()
	{
		return As<IReadPhoneMessageQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIReadPhoneMessageQuestCondition(IReadPhoneMessageQuestConditionT _ireadphonemessagequestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IReadPhoneMessageQuestCondition,
			Value = _ireadphonemessagequestcondition
		};
	}

	public IUseSkillQuestConditionT AsIUseSkillQuestCondition()
	{
		return As<IUseSkillQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIUseSkillQuestCondition(IUseSkillQuestConditionT _iuseskillquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IUseSkillQuestCondition,
			Value = _iuseskillquestcondition
		};
	}

	public IGetSkillQuestConditionT AsIGetSkillQuestCondition()
	{
		return As<IGetSkillQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIGetSkillQuestCondition(IGetSkillQuestConditionT _igetskillquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IGetSkillQuestCondition,
			Value = _igetskillquestcondition
		};
	}

	public IPlayFlowQuestConditionT AsIPlayFlowQuestCondition()
	{
		return As<IPlayFlowQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIPlayFlowQuestCondition(IPlayFlowQuestConditionT _iplayflowquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IPlayFlowQuestCondition,
			Value = _iplayflowquestcondition
		};
	}

	public IDoInteractQuestConditionT AsIDoInteractQuestCondition()
	{
		return As<IDoInteractQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIDoInteractQuestCondition(IDoInteractQuestConditionT _idointeractquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IDoInteractQuestCondition,
			Value = _idointeractquestcondition
		};
	}

	public IReachAreaQuestConditionT AsIReachAreaQuestCondition()
	{
		return As<IReachAreaQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIReachAreaQuestCondition(IReachAreaQuestConditionT _ireachareaquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IReachAreaQuestCondition,
			Value = _ireachareaquestcondition
		};
	}

	public IKillChildQuestConditionT AsIKillChildQuestCondition()
	{
		return As<IKillChildQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIKillChildQuestCondition(IKillChildQuestConditionT _ikillchildquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IKillChildQuestCondition,
			Value = _ikillchildquestcondition
		};
	}

	public IDetectCombatStateConditionT AsIDetectCombatStateCondition()
	{
		return As<IDetectCombatStateConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIDetectCombatStateCondition(IDetectCombatStateConditionT _idetectcombatstatecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IDetectCombatStateCondition,
			Value = _idetectcombatstatecondition
		};
	}

	public IDetectCombatState2ConditionT AsIDetectCombatState2Condition()
	{
		return As<IDetectCombatState2ConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIDetectCombatState2Condition(IDetectCombatState2ConditionT _idetectcombatstate2condition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IDetectCombatState2Condition,
			Value = _idetectcombatstate2condition
		};
	}

	public IHandInItemsConditionT AsIHandInItemsCondition()
	{
		return As<IHandInItemsConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIHandInItemsCondition(IHandInItemsConditionT _ihandinitemscondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IHandInItemsCondition,
			Value = _ihandinitemscondition
		};
	}

	public INewHandInItemsConditionT AsINewHandInItemsCondition()
	{
		return As<INewHandInItemsConditionT>();
	}

	public static IQuestCondition_UnionUnion FromINewHandInItemsCondition(INewHandInItemsConditionT _inewhandinitemscondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.INewHandInItemsCondition,
			Value = _inewhandinitemscondition
		};
	}

	public IFinishDungeonQuestConditionT AsIFinishDungeonQuestCondition()
	{
		return As<IFinishDungeonQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishDungeonQuestCondition(IFinishDungeonQuestConditionT _ifinishdungeonquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishDungeonQuestCondition,
			Value = _ifinishdungeonquestcondition
		};
	}

	public IWaitTimeConditionT AsIWaitTimeCondition()
	{
		return As<IWaitTimeConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIWaitTimeCondition(IWaitTimeConditionT _iwaittimecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IWaitTimeCondition,
			Value = _iwaittimecondition
		};
	}

	public IScheduleTimeConditionT AsIScheduleTimeCondition()
	{
		return As<IScheduleTimeConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIScheduleTimeCondition(IScheduleTimeConditionT _ischeduletimecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IScheduleTimeCondition,
			Value = _ischeduletimecondition
		};
	}

	public IReadMailConditionT AsIReadMailCondition()
	{
		return As<IReadMailConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIReadMailCondition(IReadMailConditionT _ireadmailcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IReadMailCondition,
			Value = _ireadmailcondition
		};
	}

	public IGuideConditionT AsIGuideCondition()
	{
		return As<IGuideConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIGuideCondition(IGuideConditionT _iguidecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IGuideCondition,
			Value = _iguidecondition
		};
	}

	public IEnterDungeonConditionT AsIEnterDungeonCondition()
	{
		return As<IEnterDungeonConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIEnterDungeonCondition(IEnterDungeonConditionT _ienterdungeoncondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IEnterDungeonCondition,
			Value = _ienterdungeoncondition
		};
	}

	public ILeaveDungeonConditionT AsILeaveDungeonCondition()
	{
		return As<ILeaveDungeonConditionT>();
	}

	public static IQuestCondition_UnionUnion FromILeaveDungeonCondition(ILeaveDungeonConditionT _ileavedungeoncondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ILeaveDungeonCondition,
			Value = _ileavedungeoncondition
		};
	}

	public ICheckTargetBattleAttributeConditionT AsICheckTargetBattleAttributeCondition()
	{
		return As<ICheckTargetBattleAttributeConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckTargetBattleAttributeCondition(ICheckTargetBattleAttributeConditionT _ichecktargetbattleattributecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckTargetBattleAttributeCondition,
			Value = _ichecktargetbattleattributecondition
		};
	}

	public IWaitBattleConditionT AsIWaitBattleCondition()
	{
		return As<IWaitBattleConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIWaitBattleCondition(IWaitBattleConditionT _iwaitbattlecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IWaitBattleCondition,
			Value = _iwaitbattlecondition
		};
	}

	public ICompareVarConditionInChildQuestT AsICompareVarConditionInChildQuest()
	{
		return As<ICompareVarConditionInChildQuestT>();
	}

	public static IQuestCondition_UnionUnion FromICompareVarConditionInChildQuest(ICompareVarConditionInChildQuestT _icomparevarconditioninchildquest)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICompareVarConditionInChildQuest,
			Value = _icomparevarconditioninchildquest
		};
	}

	public ICompareActorVarT AsICompareActorVar()
	{
		return As<ICompareActorVarT>();
	}

	public static IQuestCondition_UnionUnion FromICompareActorVar(ICompareActorVarT _icompareactorvar)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICompareActorVar,
			Value = _icompareactorvar
		};
	}

	public IReceiveTelecomChildQuestConditionT AsIReceiveTelecomChildQuestCondition()
	{
		return As<IReceiveTelecomChildQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIReceiveTelecomChildQuestCondition(IReceiveTelecomChildQuestConditionT _ireceivetelecomchildquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IReceiveTelecomChildQuestCondition,
			Value = _ireceivetelecomchildquestcondition
		};
	}

	public IShowUiConditionT AsIShowUiCondition()
	{
		return As<IShowUiConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIShowUiCondition(IShowUiConditionT _ishowuicondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IShowUiCondition,
			Value = _ishowuicondition
		};
	}

	public ITakePhotoConditionT AsITakePhotoCondition()
	{
		return As<ITakePhotoConditionT>();
	}

	public static IQuestCondition_UnionUnion FromITakePhotoCondition(ITakePhotoConditionT _itakephotocondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ITakePhotoCondition,
			Value = _itakephotocondition
		};
	}

	public ITakePhoto2ConditionT AsITakePhoto2Condition()
	{
		return As<ITakePhoto2ConditionT>();
	}

	public static IQuestCondition_UnionUnion FromITakePhoto2Condition(ITakePhoto2ConditionT _itakephoto2condition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ITakePhoto2Condition,
			Value = _itakephoto2condition
		};
	}

	public IVisionSystemQuestConditionT AsIVisionSystemQuestCondition()
	{
		return As<IVisionSystemQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIVisionSystemQuestCondition(IVisionSystemQuestConditionT _ivisionsystemquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IVisionSystemQuestCondition,
			Value = _ivisionsystemquestcondition
		};
	}

	public IParallaxAlignQuestConditionT AsIParallaxAlignQuestCondition()
	{
		return As<IParallaxAlignQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIParallaxAlignQuestCondition(IParallaxAlignQuestConditionT _iparallaxalignquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IParallaxAlignQuestCondition,
			Value = _iparallaxalignquestcondition
		};
	}

	public ICheckConditionGroupQuestConditionT AsICheckConditionGroupQuestCondition()
	{
		return As<ICheckConditionGroupQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckConditionGroupQuestCondition(ICheckConditionGroupQuestConditionT _icheckconditiongroupquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckConditionGroupQuestCondition,
			Value = _icheckconditiongroupquestcondition
		};
	}

	public ICheckClientConditionGroupQuestConditionT AsICheckClientConditionGroupQuestCondition()
	{
		return As<ICheckClientConditionGroupQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckClientConditionGroupQuestCondition(ICheckClientConditionGroupQuestConditionT _icheckclientconditiongroupquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckClientConditionGroupQuestCondition,
			Value = _icheckclientconditiongroupquestcondition
		};
	}

	public ICheckActivityStateConditionT AsICheckActivityStateCondition()
	{
		return As<ICheckActivityStateConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckActivityStateCondition(ICheckActivityStateConditionT _icheckactivitystatecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckActivityStateCondition,
			Value = _icheckactivitystatecondition
		};
	}

	public ICheckPlayerInputConditionT AsICheckPlayerInputCondition()
	{
		return As<ICheckPlayerInputConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckPlayerInputCondition(ICheckPlayerInputConditionT _icheckplayerinputcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckPlayerInputCondition,
			Value = _icheckplayerinputcondition
		};
	}

	public IAwakeAndLoadEntityConditionT AsIAwakeAndLoadEntityCondition()
	{
		return As<IAwakeAndLoadEntityConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIAwakeAndLoadEntityCondition(IAwakeAndLoadEntityConditionT _iawakeandloadentitycondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IAwakeAndLoadEntityCondition,
			Value = _iawakeandloadentitycondition
		};
	}

	public IWalkingPatternConditionT AsIWalkingPatternCondition()
	{
		return As<IWalkingPatternConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIWalkingPatternCondition(IWalkingPatternConditionT _iwalkingpatterncondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IWalkingPatternCondition,
			Value = _iwalkingpatterncondition
		};
	}

	public IFinishBvbChallengeT AsIFinishBvbChallenge()
	{
		return As<IFinishBvbChallengeT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishBvbChallenge(IFinishBvbChallengeT _ifinishbvbchallenge)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishBvbChallenge,
			Value = _ifinishbvbchallenge
		};
	}

	public IProgramSpecialProcessT AsIProgramSpecialProcess()
	{
		return As<IProgramSpecialProcessT>();
	}

	public static IQuestCondition_UnionUnion FromIProgramSpecialProcess(IProgramSpecialProcessT _iprogramspecialprocess)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IProgramSpecialProcess,
			Value = _iprogramspecialprocess
		};
	}

	public IPlaybackShowTimelineQuestConditionT AsIPlaybackShowTimelineQuestCondition()
	{
		return As<IPlaybackShowTimelineQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIPlaybackShowTimelineQuestCondition(IPlaybackShowTimelineQuestConditionT _iplaybackshowtimelinequestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IPlaybackShowTimelineQuestCondition,
			Value = _iplaybackshowtimelinequestcondition
		};
	}

	public IWaitUntilLevelSequenceReachMarkT AsIWaitUntilLevelSequenceReachMark()
	{
		return As<IWaitUntilLevelSequenceReachMarkT>();
	}

	public static IQuestCondition_UnionUnion FromIWaitUntilLevelSequenceReachMark(IWaitUntilLevelSequenceReachMarkT _iwaituntillevelsequencereachmark)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IWaitUntilLevelSequenceReachMark,
			Value = _iwaituntillevelsequencereachmark
		};
	}

	public IFinishTrapDefenseConditionT AsIFinishTrapDefenseCondition()
	{
		return As<IFinishTrapDefenseConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishTrapDefenseCondition(IFinishTrapDefenseConditionT _ifinishtrapdefensecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishTrapDefenseCondition,
			Value = _ifinishtrapdefensecondition
		};
	}

	public ICheckTrapDefenseEventConditionT AsICheckTrapDefenseEventCondition()
	{
		return As<ICheckTrapDefenseEventConditionT>();
	}

	public static IQuestCondition_UnionUnion FromICheckTrapDefenseEventCondition(ICheckTrapDefenseEventConditionT _ichecktrapdefenseeventcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckTrapDefenseEventCondition,
			Value = _ichecktrapdefenseeventcondition
		};
	}

	public IFinishSurvivorsRougeConditionT AsIFinishSurvivorsRougeCondition()
	{
		return As<IFinishSurvivorsRougeConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishSurvivorsRougeCondition(IFinishSurvivorsRougeConditionT _ifinishsurvivorsrougecondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishSurvivorsRougeCondition,
			Value = _ifinishsurvivorsrougecondition
		};
	}

	public IFinishKurotatoConditionT AsIFinishKurotatoCondition()
	{
		return As<IFinishKurotatoConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishKurotatoCondition(IFinishKurotatoConditionT _ifinishkurotatocondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishKurotatoCondition,
			Value = _ifinishkurotatocondition
		};
	}

	public IFinishRoleTowerConditionT AsIFinishRoleTowerCondition()
	{
		return As<IFinishRoleTowerConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishRoleTowerCondition(IFinishRoleTowerConditionT _ifinishroletowercondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishRoleTowerCondition,
			Value = _ifinishroletowercondition
		};
	}

	public IFinishRhythmSpaceshipConditionT AsIFinishRhythmSpaceshipCondition()
	{
		return As<IFinishRhythmSpaceshipConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishRhythmSpaceshipCondition(IFinishRhythmSpaceshipConditionT _ifinishrhythmspaceshipcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishRhythmSpaceshipCondition,
			Value = _ifinishrhythmspaceshipcondition
		};
	}

	public IFinishFlipperConditionT AsIFinishFlipperCondition()
	{
		return As<IFinishFlipperConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishFlipperCondition(IFinishFlipperConditionT _ifinishflippercondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishFlipperCondition,
			Value = _ifinishflippercondition
		};
	}

	public ITimeScaledPhotographT AsITimeScaledPhotograph()
	{
		return As<ITimeScaledPhotographT>();
	}

	public static IQuestCondition_UnionUnion FromITimeScaledPhotograph(ITimeScaledPhotographT _itimescaledphotograph)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ITimeScaledPhotograph,
			Value = _itimescaledphotograph
		};
	}

	public IFinishRollBlockT AsIFinishRollBlock()
	{
		return As<IFinishRollBlockT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishRollBlock(IFinishRollBlockT _ifinishrollblock)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishRollBlock,
			Value = _ifinishrollblock
		};
	}

	public IAtomicProcessT AsIAtomicProcess()
	{
		return As<IAtomicProcessT>();
	}

	public static IQuestCondition_UnionUnion FromIAtomicProcess(IAtomicProcessT _iatomicprocess)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IAtomicProcess,
			Value = _iatomicprocess
		};
	}

	public IUseWeatherSwitchConditionT AsIUseWeatherSwitchCondition()
	{
		return As<IUseWeatherSwitchConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIUseWeatherSwitchCondition(IUseWeatherSwitchConditionT _iuseweatherswitchcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IUseWeatherSwitchCondition,
			Value = _iuseweatherswitchcondition
		};
	}

	public ICheckSpringFestivalGameplayCompletedT AsICheckSpringFestivalGameplayCompleted()
	{
		return As<ICheckSpringFestivalGameplayCompletedT>();
	}

	public static IQuestCondition_UnionUnion FromICheckSpringFestivalGameplayCompleted(ICheckSpringFestivalGameplayCompletedT _icheckspringfestivalgameplaycompleted)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICheckSpringFestivalGameplayCompleted,
			Value = _icheckspringfestivalgameplaycompleted
		};
	}

	public IListenToEventT AsIListenToEvent()
	{
		return As<IListenToEventT>();
	}

	public static IQuestCondition_UnionUnion FromIListenToEvent(IListenToEventT _ilistentoevent)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IListenToEvent,
			Value = _ilistentoevent
		};
	}

	public IParkourQuestConditionT AsIParkourQuestCondition()
	{
		return As<IParkourQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIParkourQuestCondition(IParkourQuestConditionT _iparkourquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IParkourQuestCondition,
			Value = _iparkourquestcondition
		};
	}

	public ITimerQuestConditionT AsITimerQuestCondition()
	{
		return As<ITimerQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromITimerQuestCondition(ITimerQuestConditionT _itimerquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ITimerQuestCondition,
			Value = _itimerquestcondition
		};
	}

	public IMonsterCreatorQuestConditionT AsIMonsterCreatorQuestCondition()
	{
		return As<IMonsterCreatorQuestConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIMonsterCreatorQuestCondition(IMonsterCreatorQuestConditionT _imonstercreatorquestcondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IMonsterCreatorQuestCondition,
			Value = _imonstercreatorquestcondition
		};
	}

	public IFinishTetrisT AsIFinishTetris()
	{
		return As<IFinishTetrisT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishTetris(IFinishTetrisT _ifinishtetris)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishTetris,
			Value = _ifinishtetris
		};
	}

	public IFinishArcadeGameplayT AsIFinishArcadeGameplay()
	{
		return As<IFinishArcadeGameplayT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishArcadeGameplay(IFinishArcadeGameplayT _ifinisharcadegameplay)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishArcadeGameplay,
			Value = _ifinisharcadegameplay
		};
	}

	public IFinishKuroSimpleCombatKillMonsterT AsIFinishKuroSimpleCombatKillMonster()
	{
		return As<IFinishKuroSimpleCombatKillMonsterT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishKuroSimpleCombatKillMonster(IFinishKuroSimpleCombatKillMonsterT _ifinishkurosimplecombatkillmonster)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishKuroSimpleCombatKillMonster,
			Value = _ifinishkurosimplecombatkillmonster
		};
	}

	public ICrossSceneSyncKillMonsterT AsICrossSceneSyncKillMonster()
	{
		return As<ICrossSceneSyncKillMonsterT>();
	}

	public static IQuestCondition_UnionUnion FromICrossSceneSyncKillMonster(ICrossSceneSyncKillMonsterT _icrossscenesynckillmonster)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.ICrossSceneSyncKillMonster,
			Value = _icrossscenesynckillmonster
		};
	}

	public IFinishJellyfishReturnConditionT AsIFinishJellyfishReturnCondition()
	{
		return As<IFinishJellyfishReturnConditionT>();
	}

	public static IQuestCondition_UnionUnion FromIFinishJellyfishReturnCondition(IFinishJellyfishReturnConditionT _ifinishjellyfishreturncondition)
	{
		return new IQuestCondition_UnionUnion
		{
			Type = IQuestCondition_Union.IFinishJellyfishReturnCondition,
			Value = _ifinishjellyfishreturncondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IQuestCondition_UnionUnion _o)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IQuestCondition_Union.IQuestCondition => IQuestCondition.Pack(builder, _o.AsIQuestCondition()).Value, 
			IQuestCondition_Union.IInformationViewCheckCondition => IInformationViewCheckCondition.Pack(builder, _o.AsIInformationViewCheckCondition()).Value, 
			IQuestCondition_Union.IUseItemCondition => IUseItemCondition.Pack(builder, _o.AsIUseItemCondition()).Value, 
			IQuestCondition_Union.IGetItemQuestCondition => IGetItemQuestCondition.Pack(builder, _o.AsIGetItemQuestCondition()).Value, 
			IQuestCondition_Union.ICheckEntityStateQuestCondition => ICheckEntityStateQuestCondition.Pack(builder, _o.AsICheckEntityStateQuestCondition()).Value, 
			IQuestCondition_Union.ICheckLevelPlayQuestCondition => ICheckLevelPlayQuestCondition.Pack(builder, _o.AsICheckLevelPlayQuestCondition()).Value, 
			IQuestCondition_Union.ICheckUiGameQuestCondition => ICheckUiGameQuestCondition.Pack(builder, _o.AsICheckUiGameQuestCondition()).Value, 
			IQuestCondition_Union.IReadPhoneMessageQuestCondition => IReadPhoneMessageQuestCondition.Pack(builder, _o.AsIReadPhoneMessageQuestCondition()).Value, 
			IQuestCondition_Union.IUseSkillQuestCondition => IUseSkillQuestCondition.Pack(builder, _o.AsIUseSkillQuestCondition()).Value, 
			IQuestCondition_Union.IGetSkillQuestCondition => IGetSkillQuestCondition.Pack(builder, _o.AsIGetSkillQuestCondition()).Value, 
			IQuestCondition_Union.IPlayFlowQuestCondition => IPlayFlowQuestCondition.Pack(builder, _o.AsIPlayFlowQuestCondition()).Value, 
			IQuestCondition_Union.IDoInteractQuestCondition => IDoInteractQuestCondition.Pack(builder, _o.AsIDoInteractQuestCondition()).Value, 
			IQuestCondition_Union.IReachAreaQuestCondition => IReachAreaQuestCondition.Pack(builder, _o.AsIReachAreaQuestCondition()).Value, 
			IQuestCondition_Union.IKillChildQuestCondition => IKillChildQuestCondition.Pack(builder, _o.AsIKillChildQuestCondition()).Value, 
			IQuestCondition_Union.IDetectCombatStateCondition => IDetectCombatStateCondition.Pack(builder, _o.AsIDetectCombatStateCondition()).Value, 
			IQuestCondition_Union.IDetectCombatState2Condition => IDetectCombatState2Condition.Pack(builder, _o.AsIDetectCombatState2Condition()).Value, 
			IQuestCondition_Union.IHandInItemsCondition => IHandInItemsCondition.Pack(builder, _o.AsIHandInItemsCondition()).Value, 
			IQuestCondition_Union.INewHandInItemsCondition => INewHandInItemsCondition.Pack(builder, _o.AsINewHandInItemsCondition()).Value, 
			IQuestCondition_Union.IFinishDungeonQuestCondition => IFinishDungeonQuestCondition.Pack(builder, _o.AsIFinishDungeonQuestCondition()).Value, 
			IQuestCondition_Union.IWaitTimeCondition => IWaitTimeCondition.Pack(builder, _o.AsIWaitTimeCondition()).Value, 
			IQuestCondition_Union.IScheduleTimeCondition => IScheduleTimeCondition.Pack(builder, _o.AsIScheduleTimeCondition()).Value, 
			IQuestCondition_Union.IReadMailCondition => IReadMailCondition.Pack(builder, _o.AsIReadMailCondition()).Value, 
			IQuestCondition_Union.IGuideCondition => IGuideCondition.Pack(builder, _o.AsIGuideCondition()).Value, 
			IQuestCondition_Union.IEnterDungeonCondition => IEnterDungeonCondition.Pack(builder, _o.AsIEnterDungeonCondition()).Value, 
			IQuestCondition_Union.ILeaveDungeonCondition => ILeaveDungeonCondition.Pack(builder, _o.AsILeaveDungeonCondition()).Value, 
			IQuestCondition_Union.ICheckTargetBattleAttributeCondition => ICheckTargetBattleAttributeCondition.Pack(builder, _o.AsICheckTargetBattleAttributeCondition()).Value, 
			IQuestCondition_Union.IWaitBattleCondition => IWaitBattleCondition.Pack(builder, _o.AsIWaitBattleCondition()).Value, 
			IQuestCondition_Union.ICompareVarConditionInChildQuest => ICompareVarConditionInChildQuest.Pack(builder, _o.AsICompareVarConditionInChildQuest()).Value, 
			IQuestCondition_Union.ICompareActorVar => ICompareActorVar.Pack(builder, _o.AsICompareActorVar()).Value, 
			IQuestCondition_Union.IReceiveTelecomChildQuestCondition => IReceiveTelecomChildQuestCondition.Pack(builder, _o.AsIReceiveTelecomChildQuestCondition()).Value, 
			IQuestCondition_Union.IShowUiCondition => IShowUiCondition.Pack(builder, _o.AsIShowUiCondition()).Value, 
			IQuestCondition_Union.ITakePhotoCondition => ITakePhotoCondition.Pack(builder, _o.AsITakePhotoCondition()).Value, 
			IQuestCondition_Union.ITakePhoto2Condition => ITakePhoto2Condition.Pack(builder, _o.AsITakePhoto2Condition()).Value, 
			IQuestCondition_Union.IVisionSystemQuestCondition => IVisionSystemQuestCondition.Pack(builder, _o.AsIVisionSystemQuestCondition()).Value, 
			IQuestCondition_Union.IParallaxAlignQuestCondition => IParallaxAlignQuestCondition.Pack(builder, _o.AsIParallaxAlignQuestCondition()).Value, 
			IQuestCondition_Union.ICheckConditionGroupQuestCondition => ICheckConditionGroupQuestCondition.Pack(builder, _o.AsICheckConditionGroupQuestCondition()).Value, 
			IQuestCondition_Union.ICheckClientConditionGroupQuestCondition => ICheckClientConditionGroupQuestCondition.Pack(builder, _o.AsICheckClientConditionGroupQuestCondition()).Value, 
			IQuestCondition_Union.ICheckActivityStateCondition => ICheckActivityStateCondition.Pack(builder, _o.AsICheckActivityStateCondition()).Value, 
			IQuestCondition_Union.ICheckPlayerInputCondition => ICheckPlayerInputCondition.Pack(builder, _o.AsICheckPlayerInputCondition()).Value, 
			IQuestCondition_Union.IAwakeAndLoadEntityCondition => IAwakeAndLoadEntityCondition.Pack(builder, _o.AsIAwakeAndLoadEntityCondition()).Value, 
			IQuestCondition_Union.IWalkingPatternCondition => IWalkingPatternCondition.Pack(builder, _o.AsIWalkingPatternCondition()).Value, 
			IQuestCondition_Union.IFinishBvbChallenge => IFinishBvbChallenge.Pack(builder, _o.AsIFinishBvbChallenge()).Value, 
			IQuestCondition_Union.IProgramSpecialProcess => IProgramSpecialProcess.Pack(builder, _o.AsIProgramSpecialProcess()).Value, 
			IQuestCondition_Union.IPlaybackShowTimelineQuestCondition => IPlaybackShowTimelineQuestCondition.Pack(builder, _o.AsIPlaybackShowTimelineQuestCondition()).Value, 
			IQuestCondition_Union.IWaitUntilLevelSequenceReachMark => IWaitUntilLevelSequenceReachMark.Pack(builder, _o.AsIWaitUntilLevelSequenceReachMark()).Value, 
			IQuestCondition_Union.IFinishTrapDefenseCondition => IFinishTrapDefenseCondition.Pack(builder, _o.AsIFinishTrapDefenseCondition()).Value, 
			IQuestCondition_Union.ICheckTrapDefenseEventCondition => ICheckTrapDefenseEventCondition.Pack(builder, _o.AsICheckTrapDefenseEventCondition()).Value, 
			IQuestCondition_Union.IFinishSurvivorsRougeCondition => IFinishSurvivorsRougeCondition.Pack(builder, _o.AsIFinishSurvivorsRougeCondition()).Value, 
			IQuestCondition_Union.IFinishKurotatoCondition => IFinishKurotatoCondition.Pack(builder, _o.AsIFinishKurotatoCondition()).Value, 
			IQuestCondition_Union.IFinishRoleTowerCondition => IFinishRoleTowerCondition.Pack(builder, _o.AsIFinishRoleTowerCondition()).Value, 
			IQuestCondition_Union.IFinishRhythmSpaceshipCondition => IFinishRhythmSpaceshipCondition.Pack(builder, _o.AsIFinishRhythmSpaceshipCondition()).Value, 
			IQuestCondition_Union.IFinishFlipperCondition => IFinishFlipperCondition.Pack(builder, _o.AsIFinishFlipperCondition()).Value, 
			IQuestCondition_Union.ITimeScaledPhotograph => ITimeScaledPhotograph.Pack(builder, _o.AsITimeScaledPhotograph()).Value, 
			IQuestCondition_Union.IFinishRollBlock => IFinishRollBlock.Pack(builder, _o.AsIFinishRollBlock()).Value, 
			IQuestCondition_Union.IAtomicProcess => IAtomicProcess.Pack(builder, _o.AsIAtomicProcess()).Value, 
			IQuestCondition_Union.IUseWeatherSwitchCondition => IUseWeatherSwitchCondition.Pack(builder, _o.AsIUseWeatherSwitchCondition()).Value, 
			IQuestCondition_Union.ICheckSpringFestivalGameplayCompleted => ICheckSpringFestivalGameplayCompleted.Pack(builder, _o.AsICheckSpringFestivalGameplayCompleted()).Value, 
			IQuestCondition_Union.IListenToEvent => IListenToEvent.Pack(builder, _o.AsIListenToEvent()).Value, 
			IQuestCondition_Union.IParkourQuestCondition => IParkourQuestCondition.Pack(builder, _o.AsIParkourQuestCondition()).Value, 
			IQuestCondition_Union.ITimerQuestCondition => ITimerQuestCondition.Pack(builder, _o.AsITimerQuestCondition()).Value, 
			IQuestCondition_Union.IMonsterCreatorQuestCondition => IMonsterCreatorQuestCondition.Pack(builder, _o.AsIMonsterCreatorQuestCondition()).Value, 
			IQuestCondition_Union.IFinishTetris => IFinishTetris.Pack(builder, _o.AsIFinishTetris()).Value, 
			IQuestCondition_Union.IFinishArcadeGameplay => IFinishArcadeGameplay.Pack(builder, _o.AsIFinishArcadeGameplay()).Value, 
			IQuestCondition_Union.IFinishKuroSimpleCombatKillMonster => IFinishKuroSimpleCombatKillMonster.Pack(builder, _o.AsIFinishKuroSimpleCombatKillMonster()).Value, 
			IQuestCondition_Union.ICrossSceneSyncKillMonster => ICrossSceneSyncKillMonster.Pack(builder, _o.AsICrossSceneSyncKillMonster()).Value, 
			IQuestCondition_Union.IFinishJellyfishReturnCondition => IFinishJellyfishReturnCondition.Pack(builder, _o.AsIFinishJellyfishReturnCondition()).Value, 
			_ => 0, 
		};
	}
}
