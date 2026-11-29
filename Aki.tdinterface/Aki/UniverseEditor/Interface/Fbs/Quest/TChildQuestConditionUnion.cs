using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TChildQuestConditionUnion
{
	public TChildQuestCondition Type { get; set; }

	public object Value { get; set; }

	public TChildQuestConditionUnion()
	{
		Type = TChildQuestCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAtomicProcessT AsIAtomicProcess()
	{
		return As<IAtomicProcessT>();
	}

	public static TChildQuestConditionUnion FromIAtomicProcess(IAtomicProcessT _iatomicprocess)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IAtomicProcess,
			Value = _iatomicprocess
		};
	}

	public IAwakeAndLoadEntityConditionT AsIAwakeAndLoadEntityCondition()
	{
		return As<IAwakeAndLoadEntityConditionT>();
	}

	public static TChildQuestConditionUnion FromIAwakeAndLoadEntityCondition(IAwakeAndLoadEntityConditionT _iawakeandloadentitycondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IAwakeAndLoadEntityCondition,
			Value = _iawakeandloadentitycondition
		};
	}

	public ICheckActivityStateConditionT AsICheckActivityStateCondition()
	{
		return As<ICheckActivityStateConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckActivityStateCondition(ICheckActivityStateConditionT _icheckactivitystatecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckActivityStateCondition,
			Value = _icheckactivitystatecondition
		};
	}

	public ICheckClientConditionGroupQuestConditionT AsICheckClientConditionGroupQuestCondition()
	{
		return As<ICheckClientConditionGroupQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckClientConditionGroupQuestCondition(ICheckClientConditionGroupQuestConditionT _icheckclientconditiongroupquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckClientConditionGroupQuestCondition,
			Value = _icheckclientconditiongroupquestcondition
		};
	}

	public ICheckConditionGroupQuestConditionT AsICheckConditionGroupQuestCondition()
	{
		return As<ICheckConditionGroupQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckConditionGroupQuestCondition(ICheckConditionGroupQuestConditionT _icheckconditiongroupquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckConditionGroupQuestCondition,
			Value = _icheckconditiongroupquestcondition
		};
	}

	public ICheckEntityStateQuestConditionT AsICheckEntityStateQuestCondition()
	{
		return As<ICheckEntityStateQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckEntityStateQuestCondition(ICheckEntityStateQuestConditionT _icheckentitystatequestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckEntityStateQuestCondition,
			Value = _icheckentitystatequestcondition
		};
	}

	public ICheckLevelPlayQuestConditionT AsICheckLevelPlayQuestCondition()
	{
		return As<ICheckLevelPlayQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckLevelPlayQuestCondition(ICheckLevelPlayQuestConditionT _ichecklevelplayquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckLevelPlayQuestCondition,
			Value = _ichecklevelplayquestcondition
		};
	}

	public ICheckPlayerInputConditionT AsICheckPlayerInputCondition()
	{
		return As<ICheckPlayerInputConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckPlayerInputCondition(ICheckPlayerInputConditionT _icheckplayerinputcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckPlayerInputCondition,
			Value = _icheckplayerinputcondition
		};
	}

	public ICheckSpringFestivalGameplayCompletedT AsICheckSpringFestivalGameplayCompleted()
	{
		return As<ICheckSpringFestivalGameplayCompletedT>();
	}

	public static TChildQuestConditionUnion FromICheckSpringFestivalGameplayCompleted(ICheckSpringFestivalGameplayCompletedT _icheckspringfestivalgameplaycompleted)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckSpringFestivalGameplayCompleted,
			Value = _icheckspringfestivalgameplaycompleted
		};
	}

	public ICheckTargetBattleAttributeConditionT AsICheckTargetBattleAttributeCondition()
	{
		return As<ICheckTargetBattleAttributeConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckTargetBattleAttributeCondition(ICheckTargetBattleAttributeConditionT _ichecktargetbattleattributecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckTargetBattleAttributeCondition,
			Value = _ichecktargetbattleattributecondition
		};
	}

	public ICheckTrapDefenseEventConditionT AsICheckTrapDefenseEventCondition()
	{
		return As<ICheckTrapDefenseEventConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckTrapDefenseEventCondition(ICheckTrapDefenseEventConditionT _ichecktrapdefenseeventcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckTrapDefenseEventCondition,
			Value = _ichecktrapdefenseeventcondition
		};
	}

	public ICheckUiGameQuestConditionT AsICheckUiGameQuestCondition()
	{
		return As<ICheckUiGameQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromICheckUiGameQuestCondition(ICheckUiGameQuestConditionT _icheckuigamequestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICheckUiGameQuestCondition,
			Value = _icheckuigamequestcondition
		};
	}

	public ICompareActorVarT AsICompareActorVar()
	{
		return As<ICompareActorVarT>();
	}

	public static TChildQuestConditionUnion FromICompareActorVar(ICompareActorVarT _icompareactorvar)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICompareActorVar,
			Value = _icompareactorvar
		};
	}

	public ICompareVarConditionInChildQuestT AsICompareVarConditionInChildQuest()
	{
		return As<ICompareVarConditionInChildQuestT>();
	}

	public static TChildQuestConditionUnion FromICompareVarConditionInChildQuest(ICompareVarConditionInChildQuestT _icomparevarconditioninchildquest)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICompareVarConditionInChildQuest,
			Value = _icomparevarconditioninchildquest
		};
	}

	public ICrossSceneSyncKillMonsterT AsICrossSceneSyncKillMonster()
	{
		return As<ICrossSceneSyncKillMonsterT>();
	}

	public static TChildQuestConditionUnion FromICrossSceneSyncKillMonster(ICrossSceneSyncKillMonsterT _icrossscenesynckillmonster)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ICrossSceneSyncKillMonster,
			Value = _icrossscenesynckillmonster
		};
	}

	public IDetectCombatState2ConditionT AsIDetectCombatState2Condition()
	{
		return As<IDetectCombatState2ConditionT>();
	}

	public static TChildQuestConditionUnion FromIDetectCombatState2Condition(IDetectCombatState2ConditionT _idetectcombatstate2condition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IDetectCombatState2Condition,
			Value = _idetectcombatstate2condition
		};
	}

	public IDetectCombatStateConditionT AsIDetectCombatStateCondition()
	{
		return As<IDetectCombatStateConditionT>();
	}

	public static TChildQuestConditionUnion FromIDetectCombatStateCondition(IDetectCombatStateConditionT _idetectcombatstatecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IDetectCombatStateCondition,
			Value = _idetectcombatstatecondition
		};
	}

	public IDoInteractQuestConditionT AsIDoInteractQuestCondition()
	{
		return As<IDoInteractQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIDoInteractQuestCondition(IDoInteractQuestConditionT _idointeractquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IDoInteractQuestCondition,
			Value = _idointeractquestcondition
		};
	}

	public IEnterDungeonConditionT AsIEnterDungeonCondition()
	{
		return As<IEnterDungeonConditionT>();
	}

	public static TChildQuestConditionUnion FromIEnterDungeonCondition(IEnterDungeonConditionT _ienterdungeoncondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IEnterDungeonCondition,
			Value = _ienterdungeoncondition
		};
	}

	public IFinishArcadeGameplayT AsIFinishArcadeGameplay()
	{
		return As<IFinishArcadeGameplayT>();
	}

	public static TChildQuestConditionUnion FromIFinishArcadeGameplay(IFinishArcadeGameplayT _ifinisharcadegameplay)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishArcadeGameplay,
			Value = _ifinisharcadegameplay
		};
	}

	public IFinishBvbChallengeT AsIFinishBvbChallenge()
	{
		return As<IFinishBvbChallengeT>();
	}

	public static TChildQuestConditionUnion FromIFinishBvbChallenge(IFinishBvbChallengeT _ifinishbvbchallenge)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishBvbChallenge,
			Value = _ifinishbvbchallenge
		};
	}

	public IFinishDungeonQuestConditionT AsIFinishDungeonQuestCondition()
	{
		return As<IFinishDungeonQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishDungeonQuestCondition(IFinishDungeonQuestConditionT _ifinishdungeonquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishDungeonQuestCondition,
			Value = _ifinishdungeonquestcondition
		};
	}

	public IFinishFlipperConditionT AsIFinishFlipperCondition()
	{
		return As<IFinishFlipperConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishFlipperCondition(IFinishFlipperConditionT _ifinishflippercondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishFlipperCondition,
			Value = _ifinishflippercondition
		};
	}

	public IFinishJellyfishReturnConditionT AsIFinishJellyfishReturnCondition()
	{
		return As<IFinishJellyfishReturnConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishJellyfishReturnCondition(IFinishJellyfishReturnConditionT _ifinishjellyfishreturncondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishJellyfishReturnCondition,
			Value = _ifinishjellyfishreturncondition
		};
	}

	public IFinishKuroSimpleCombatKillMonsterT AsIFinishKuroSimpleCombatKillMonster()
	{
		return As<IFinishKuroSimpleCombatKillMonsterT>();
	}

	public static TChildQuestConditionUnion FromIFinishKuroSimpleCombatKillMonster(IFinishKuroSimpleCombatKillMonsterT _ifinishkurosimplecombatkillmonster)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishKuroSimpleCombatKillMonster,
			Value = _ifinishkurosimplecombatkillmonster
		};
	}

	public IFinishKurotatoConditionT AsIFinishKurotatoCondition()
	{
		return As<IFinishKurotatoConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishKurotatoCondition(IFinishKurotatoConditionT _ifinishkurotatocondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishKurotatoCondition,
			Value = _ifinishkurotatocondition
		};
	}

	public IFinishRhythmSpaceshipConditionT AsIFinishRhythmSpaceshipCondition()
	{
		return As<IFinishRhythmSpaceshipConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishRhythmSpaceshipCondition(IFinishRhythmSpaceshipConditionT _ifinishrhythmspaceshipcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishRhythmSpaceshipCondition,
			Value = _ifinishrhythmspaceshipcondition
		};
	}

	public IFinishRoleTowerConditionT AsIFinishRoleTowerCondition()
	{
		return As<IFinishRoleTowerConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishRoleTowerCondition(IFinishRoleTowerConditionT _ifinishroletowercondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishRoleTowerCondition,
			Value = _ifinishroletowercondition
		};
	}

	public IFinishRollBlockT AsIFinishRollBlock()
	{
		return As<IFinishRollBlockT>();
	}

	public static TChildQuestConditionUnion FromIFinishRollBlock(IFinishRollBlockT _ifinishrollblock)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishRollBlock,
			Value = _ifinishrollblock
		};
	}

	public IFinishSurvivorsRougeConditionT AsIFinishSurvivorsRougeCondition()
	{
		return As<IFinishSurvivorsRougeConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishSurvivorsRougeCondition(IFinishSurvivorsRougeConditionT _ifinishsurvivorsrougecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishSurvivorsRougeCondition,
			Value = _ifinishsurvivorsrougecondition
		};
	}

	public IFinishTetrisT AsIFinishTetris()
	{
		return As<IFinishTetrisT>();
	}

	public static TChildQuestConditionUnion FromIFinishTetris(IFinishTetrisT _ifinishtetris)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishTetris,
			Value = _ifinishtetris
		};
	}

	public IFinishTrapDefenseConditionT AsIFinishTrapDefenseCondition()
	{
		return As<IFinishTrapDefenseConditionT>();
	}

	public static TChildQuestConditionUnion FromIFinishTrapDefenseCondition(IFinishTrapDefenseConditionT _ifinishtrapdefensecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IFinishTrapDefenseCondition,
			Value = _ifinishtrapdefensecondition
		};
	}

	public IGetItemQuestConditionT AsIGetItemQuestCondition()
	{
		return As<IGetItemQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIGetItemQuestCondition(IGetItemQuestConditionT _igetitemquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IGetItemQuestCondition,
			Value = _igetitemquestcondition
		};
	}

	public IGetSkillQuestConditionT AsIGetSkillQuestCondition()
	{
		return As<IGetSkillQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIGetSkillQuestCondition(IGetSkillQuestConditionT _igetskillquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IGetSkillQuestCondition,
			Value = _igetskillquestcondition
		};
	}

	public IGuideConditionT AsIGuideCondition()
	{
		return As<IGuideConditionT>();
	}

	public static TChildQuestConditionUnion FromIGuideCondition(IGuideConditionT _iguidecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IGuideCondition,
			Value = _iguidecondition
		};
	}

	public IHandInItemsConditionT AsIHandInItemsCondition()
	{
		return As<IHandInItemsConditionT>();
	}

	public static TChildQuestConditionUnion FromIHandInItemsCondition(IHandInItemsConditionT _ihandinitemscondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IHandInItemsCondition,
			Value = _ihandinitemscondition
		};
	}

	public IInformationViewCheckConditionT AsIInformationViewCheckCondition()
	{
		return As<IInformationViewCheckConditionT>();
	}

	public static TChildQuestConditionUnion FromIInformationViewCheckCondition(IInformationViewCheckConditionT _iinformationviewcheckcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IInformationViewCheckCondition,
			Value = _iinformationviewcheckcondition
		};
	}

	public IKillChildQuestConditionT AsIKillChildQuestCondition()
	{
		return As<IKillChildQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIKillChildQuestCondition(IKillChildQuestConditionT _ikillchildquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IKillChildQuestCondition,
			Value = _ikillchildquestcondition
		};
	}

	public ILeaveDungeonConditionT AsILeaveDungeonCondition()
	{
		return As<ILeaveDungeonConditionT>();
	}

	public static TChildQuestConditionUnion FromILeaveDungeonCondition(ILeaveDungeonConditionT _ileavedungeoncondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ILeaveDungeonCondition,
			Value = _ileavedungeoncondition
		};
	}

	public IListenToEventT AsIListenToEvent()
	{
		return As<IListenToEventT>();
	}

	public static TChildQuestConditionUnion FromIListenToEvent(IListenToEventT _ilistentoevent)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IListenToEvent,
			Value = _ilistentoevent
		};
	}

	public IMonsterCreatorQuestConditionT AsIMonsterCreatorQuestCondition()
	{
		return As<IMonsterCreatorQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIMonsterCreatorQuestCondition(IMonsterCreatorQuestConditionT _imonstercreatorquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IMonsterCreatorQuestCondition,
			Value = _imonstercreatorquestcondition
		};
	}

	public INewHandInItemsConditionT AsINewHandInItemsCondition()
	{
		return As<INewHandInItemsConditionT>();
	}

	public static TChildQuestConditionUnion FromINewHandInItemsCondition(INewHandInItemsConditionT _inewhandinitemscondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.INewHandInItemsCondition,
			Value = _inewhandinitemscondition
		};
	}

	public IParallaxAlignQuestConditionT AsIParallaxAlignQuestCondition()
	{
		return As<IParallaxAlignQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIParallaxAlignQuestCondition(IParallaxAlignQuestConditionT _iparallaxalignquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IParallaxAlignQuestCondition,
			Value = _iparallaxalignquestcondition
		};
	}

	public IParkourQuestConditionT AsIParkourQuestCondition()
	{
		return As<IParkourQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIParkourQuestCondition(IParkourQuestConditionT _iparkourquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IParkourQuestCondition,
			Value = _iparkourquestcondition
		};
	}

	public IPlaybackShowTimelineQuestConditionT AsIPlaybackShowTimelineQuestCondition()
	{
		return As<IPlaybackShowTimelineQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIPlaybackShowTimelineQuestCondition(IPlaybackShowTimelineQuestConditionT _iplaybackshowtimelinequestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IPlaybackShowTimelineQuestCondition,
			Value = _iplaybackshowtimelinequestcondition
		};
	}

	public IPlayFlowQuestConditionT AsIPlayFlowQuestCondition()
	{
		return As<IPlayFlowQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIPlayFlowQuestCondition(IPlayFlowQuestConditionT _iplayflowquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IPlayFlowQuestCondition,
			Value = _iplayflowquestcondition
		};
	}

	public IProgramSpecialProcessT AsIProgramSpecialProcess()
	{
		return As<IProgramSpecialProcessT>();
	}

	public static TChildQuestConditionUnion FromIProgramSpecialProcess(IProgramSpecialProcessT _iprogramspecialprocess)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IProgramSpecialProcess,
			Value = _iprogramspecialprocess
		};
	}

	public IReachAreaQuestConditionT AsIReachAreaQuestCondition()
	{
		return As<IReachAreaQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIReachAreaQuestCondition(IReachAreaQuestConditionT _ireachareaquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IReachAreaQuestCondition,
			Value = _ireachareaquestcondition
		};
	}

	public IReadMailConditionT AsIReadMailCondition()
	{
		return As<IReadMailConditionT>();
	}

	public static TChildQuestConditionUnion FromIReadMailCondition(IReadMailConditionT _ireadmailcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IReadMailCondition,
			Value = _ireadmailcondition
		};
	}

	public IReadPhoneMessageQuestConditionT AsIReadPhoneMessageQuestCondition()
	{
		return As<IReadPhoneMessageQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIReadPhoneMessageQuestCondition(IReadPhoneMessageQuestConditionT _ireadphonemessagequestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IReadPhoneMessageQuestCondition,
			Value = _ireadphonemessagequestcondition
		};
	}

	public IReceiveTelecomChildQuestConditionT AsIReceiveTelecomChildQuestCondition()
	{
		return As<IReceiveTelecomChildQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIReceiveTelecomChildQuestCondition(IReceiveTelecomChildQuestConditionT _ireceivetelecomchildquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IReceiveTelecomChildQuestCondition,
			Value = _ireceivetelecomchildquestcondition
		};
	}

	public IScheduleTimeConditionT AsIScheduleTimeCondition()
	{
		return As<IScheduleTimeConditionT>();
	}

	public static TChildQuestConditionUnion FromIScheduleTimeCondition(IScheduleTimeConditionT _ischeduletimecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IScheduleTimeCondition,
			Value = _ischeduletimecondition
		};
	}

	public IShowUiConditionT AsIShowUiCondition()
	{
		return As<IShowUiConditionT>();
	}

	public static TChildQuestConditionUnion FromIShowUiCondition(IShowUiConditionT _ishowuicondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IShowUiCondition,
			Value = _ishowuicondition
		};
	}

	public ITakePhoto2ConditionT AsITakePhoto2Condition()
	{
		return As<ITakePhoto2ConditionT>();
	}

	public static TChildQuestConditionUnion FromITakePhoto2Condition(ITakePhoto2ConditionT _itakephoto2condition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ITakePhoto2Condition,
			Value = _itakephoto2condition
		};
	}

	public ITakePhotoConditionT AsITakePhotoCondition()
	{
		return As<ITakePhotoConditionT>();
	}

	public static TChildQuestConditionUnion FromITakePhotoCondition(ITakePhotoConditionT _itakephotocondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ITakePhotoCondition,
			Value = _itakephotocondition
		};
	}

	public ITimerQuestConditionT AsITimerQuestCondition()
	{
		return As<ITimerQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromITimerQuestCondition(ITimerQuestConditionT _itimerquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ITimerQuestCondition,
			Value = _itimerquestcondition
		};
	}

	public ITimeScaledPhotographT AsITimeScaledPhotograph()
	{
		return As<ITimeScaledPhotographT>();
	}

	public static TChildQuestConditionUnion FromITimeScaledPhotograph(ITimeScaledPhotographT _itimescaledphotograph)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.ITimeScaledPhotograph,
			Value = _itimescaledphotograph
		};
	}

	public IUseItemConditionT AsIUseItemCondition()
	{
		return As<IUseItemConditionT>();
	}

	public static TChildQuestConditionUnion FromIUseItemCondition(IUseItemConditionT _iuseitemcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IUseItemCondition,
			Value = _iuseitemcondition
		};
	}

	public IUseSkillQuestConditionT AsIUseSkillQuestCondition()
	{
		return As<IUseSkillQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIUseSkillQuestCondition(IUseSkillQuestConditionT _iuseskillquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IUseSkillQuestCondition,
			Value = _iuseskillquestcondition
		};
	}

	public IUseWeatherSwitchConditionT AsIUseWeatherSwitchCondition()
	{
		return As<IUseWeatherSwitchConditionT>();
	}

	public static TChildQuestConditionUnion FromIUseWeatherSwitchCondition(IUseWeatherSwitchConditionT _iuseweatherswitchcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IUseWeatherSwitchCondition,
			Value = _iuseweatherswitchcondition
		};
	}

	public IVisionSystemQuestConditionT AsIVisionSystemQuestCondition()
	{
		return As<IVisionSystemQuestConditionT>();
	}

	public static TChildQuestConditionUnion FromIVisionSystemQuestCondition(IVisionSystemQuestConditionT _ivisionsystemquestcondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IVisionSystemQuestCondition,
			Value = _ivisionsystemquestcondition
		};
	}

	public IWaitBattleConditionT AsIWaitBattleCondition()
	{
		return As<IWaitBattleConditionT>();
	}

	public static TChildQuestConditionUnion FromIWaitBattleCondition(IWaitBattleConditionT _iwaitbattlecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IWaitBattleCondition,
			Value = _iwaitbattlecondition
		};
	}

	public IWaitTimeConditionT AsIWaitTimeCondition()
	{
		return As<IWaitTimeConditionT>();
	}

	public static TChildQuestConditionUnion FromIWaitTimeCondition(IWaitTimeConditionT _iwaittimecondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IWaitTimeCondition,
			Value = _iwaittimecondition
		};
	}

	public IWaitUntilLevelSequenceReachMarkT AsIWaitUntilLevelSequenceReachMark()
	{
		return As<IWaitUntilLevelSequenceReachMarkT>();
	}

	public static TChildQuestConditionUnion FromIWaitUntilLevelSequenceReachMark(IWaitUntilLevelSequenceReachMarkT _iwaituntillevelsequencereachmark)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IWaitUntilLevelSequenceReachMark,
			Value = _iwaituntillevelsequencereachmark
		};
	}

	public IWalkingPatternConditionT AsIWalkingPatternCondition()
	{
		return As<IWalkingPatternConditionT>();
	}

	public static TChildQuestConditionUnion FromIWalkingPatternCondition(IWalkingPatternConditionT _iwalkingpatterncondition)
	{
		return new TChildQuestConditionUnion
		{
			Type = TChildQuestCondition.IWalkingPatternCondition,
			Value = _iwalkingpatterncondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TChildQuestConditionUnion _o)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TChildQuestCondition.IAtomicProcess => IAtomicProcess.Pack(builder, _o.AsIAtomicProcess()).Value, 
			TChildQuestCondition.IAwakeAndLoadEntityCondition => IAwakeAndLoadEntityCondition.Pack(builder, _o.AsIAwakeAndLoadEntityCondition()).Value, 
			TChildQuestCondition.ICheckActivityStateCondition => ICheckActivityStateCondition.Pack(builder, _o.AsICheckActivityStateCondition()).Value, 
			TChildQuestCondition.ICheckClientConditionGroupQuestCondition => ICheckClientConditionGroupQuestCondition.Pack(builder, _o.AsICheckClientConditionGroupQuestCondition()).Value, 
			TChildQuestCondition.ICheckConditionGroupQuestCondition => ICheckConditionGroupQuestCondition.Pack(builder, _o.AsICheckConditionGroupQuestCondition()).Value, 
			TChildQuestCondition.ICheckEntityStateQuestCondition => ICheckEntityStateQuestCondition.Pack(builder, _o.AsICheckEntityStateQuestCondition()).Value, 
			TChildQuestCondition.ICheckLevelPlayQuestCondition => ICheckLevelPlayQuestCondition.Pack(builder, _o.AsICheckLevelPlayQuestCondition()).Value, 
			TChildQuestCondition.ICheckPlayerInputCondition => ICheckPlayerInputCondition.Pack(builder, _o.AsICheckPlayerInputCondition()).Value, 
			TChildQuestCondition.ICheckSpringFestivalGameplayCompleted => ICheckSpringFestivalGameplayCompleted.Pack(builder, _o.AsICheckSpringFestivalGameplayCompleted()).Value, 
			TChildQuestCondition.ICheckTargetBattleAttributeCondition => ICheckTargetBattleAttributeCondition.Pack(builder, _o.AsICheckTargetBattleAttributeCondition()).Value, 
			TChildQuestCondition.ICheckTrapDefenseEventCondition => ICheckTrapDefenseEventCondition.Pack(builder, _o.AsICheckTrapDefenseEventCondition()).Value, 
			TChildQuestCondition.ICheckUiGameQuestCondition => ICheckUiGameQuestCondition.Pack(builder, _o.AsICheckUiGameQuestCondition()).Value, 
			TChildQuestCondition.ICompareActorVar => ICompareActorVar.Pack(builder, _o.AsICompareActorVar()).Value, 
			TChildQuestCondition.ICompareVarConditionInChildQuest => ICompareVarConditionInChildQuest.Pack(builder, _o.AsICompareVarConditionInChildQuest()).Value, 
			TChildQuestCondition.ICrossSceneSyncKillMonster => ICrossSceneSyncKillMonster.Pack(builder, _o.AsICrossSceneSyncKillMonster()).Value, 
			TChildQuestCondition.IDetectCombatState2Condition => IDetectCombatState2Condition.Pack(builder, _o.AsIDetectCombatState2Condition()).Value, 
			TChildQuestCondition.IDetectCombatStateCondition => IDetectCombatStateCondition.Pack(builder, _o.AsIDetectCombatStateCondition()).Value, 
			TChildQuestCondition.IDoInteractQuestCondition => IDoInteractQuestCondition.Pack(builder, _o.AsIDoInteractQuestCondition()).Value, 
			TChildQuestCondition.IEnterDungeonCondition => IEnterDungeonCondition.Pack(builder, _o.AsIEnterDungeonCondition()).Value, 
			TChildQuestCondition.IFinishArcadeGameplay => IFinishArcadeGameplay.Pack(builder, _o.AsIFinishArcadeGameplay()).Value, 
			TChildQuestCondition.IFinishBvbChallenge => IFinishBvbChallenge.Pack(builder, _o.AsIFinishBvbChallenge()).Value, 
			TChildQuestCondition.IFinishDungeonQuestCondition => IFinishDungeonQuestCondition.Pack(builder, _o.AsIFinishDungeonQuestCondition()).Value, 
			TChildQuestCondition.IFinishFlipperCondition => IFinishFlipperCondition.Pack(builder, _o.AsIFinishFlipperCondition()).Value, 
			TChildQuestCondition.IFinishJellyfishReturnCondition => IFinishJellyfishReturnCondition.Pack(builder, _o.AsIFinishJellyfishReturnCondition()).Value, 
			TChildQuestCondition.IFinishKuroSimpleCombatKillMonster => IFinishKuroSimpleCombatKillMonster.Pack(builder, _o.AsIFinishKuroSimpleCombatKillMonster()).Value, 
			TChildQuestCondition.IFinishKurotatoCondition => IFinishKurotatoCondition.Pack(builder, _o.AsIFinishKurotatoCondition()).Value, 
			TChildQuestCondition.IFinishRhythmSpaceshipCondition => IFinishRhythmSpaceshipCondition.Pack(builder, _o.AsIFinishRhythmSpaceshipCondition()).Value, 
			TChildQuestCondition.IFinishRoleTowerCondition => IFinishRoleTowerCondition.Pack(builder, _o.AsIFinishRoleTowerCondition()).Value, 
			TChildQuestCondition.IFinishRollBlock => IFinishRollBlock.Pack(builder, _o.AsIFinishRollBlock()).Value, 
			TChildQuestCondition.IFinishSurvivorsRougeCondition => IFinishSurvivorsRougeCondition.Pack(builder, _o.AsIFinishSurvivorsRougeCondition()).Value, 
			TChildQuestCondition.IFinishTetris => IFinishTetris.Pack(builder, _o.AsIFinishTetris()).Value, 
			TChildQuestCondition.IFinishTrapDefenseCondition => IFinishTrapDefenseCondition.Pack(builder, _o.AsIFinishTrapDefenseCondition()).Value, 
			TChildQuestCondition.IGetItemQuestCondition => IGetItemQuestCondition.Pack(builder, _o.AsIGetItemQuestCondition()).Value, 
			TChildQuestCondition.IGetSkillQuestCondition => IGetSkillQuestCondition.Pack(builder, _o.AsIGetSkillQuestCondition()).Value, 
			TChildQuestCondition.IGuideCondition => IGuideCondition.Pack(builder, _o.AsIGuideCondition()).Value, 
			TChildQuestCondition.IHandInItemsCondition => IHandInItemsCondition.Pack(builder, _o.AsIHandInItemsCondition()).Value, 
			TChildQuestCondition.IInformationViewCheckCondition => IInformationViewCheckCondition.Pack(builder, _o.AsIInformationViewCheckCondition()).Value, 
			TChildQuestCondition.IKillChildQuestCondition => IKillChildQuestCondition.Pack(builder, _o.AsIKillChildQuestCondition()).Value, 
			TChildQuestCondition.ILeaveDungeonCondition => ILeaveDungeonCondition.Pack(builder, _o.AsILeaveDungeonCondition()).Value, 
			TChildQuestCondition.IListenToEvent => IListenToEvent.Pack(builder, _o.AsIListenToEvent()).Value, 
			TChildQuestCondition.IMonsterCreatorQuestCondition => IMonsterCreatorQuestCondition.Pack(builder, _o.AsIMonsterCreatorQuestCondition()).Value, 
			TChildQuestCondition.INewHandInItemsCondition => INewHandInItemsCondition.Pack(builder, _o.AsINewHandInItemsCondition()).Value, 
			TChildQuestCondition.IParallaxAlignQuestCondition => IParallaxAlignQuestCondition.Pack(builder, _o.AsIParallaxAlignQuestCondition()).Value, 
			TChildQuestCondition.IParkourQuestCondition => IParkourQuestCondition.Pack(builder, _o.AsIParkourQuestCondition()).Value, 
			TChildQuestCondition.IPlaybackShowTimelineQuestCondition => IPlaybackShowTimelineQuestCondition.Pack(builder, _o.AsIPlaybackShowTimelineQuestCondition()).Value, 
			TChildQuestCondition.IPlayFlowQuestCondition => IPlayFlowQuestCondition.Pack(builder, _o.AsIPlayFlowQuestCondition()).Value, 
			TChildQuestCondition.IProgramSpecialProcess => IProgramSpecialProcess.Pack(builder, _o.AsIProgramSpecialProcess()).Value, 
			TChildQuestCondition.IReachAreaQuestCondition => IReachAreaQuestCondition.Pack(builder, _o.AsIReachAreaQuestCondition()).Value, 
			TChildQuestCondition.IReadMailCondition => IReadMailCondition.Pack(builder, _o.AsIReadMailCondition()).Value, 
			TChildQuestCondition.IReadPhoneMessageQuestCondition => IReadPhoneMessageQuestCondition.Pack(builder, _o.AsIReadPhoneMessageQuestCondition()).Value, 
			TChildQuestCondition.IReceiveTelecomChildQuestCondition => IReceiveTelecomChildQuestCondition.Pack(builder, _o.AsIReceiveTelecomChildQuestCondition()).Value, 
			TChildQuestCondition.IScheduleTimeCondition => IScheduleTimeCondition.Pack(builder, _o.AsIScheduleTimeCondition()).Value, 
			TChildQuestCondition.IShowUiCondition => IShowUiCondition.Pack(builder, _o.AsIShowUiCondition()).Value, 
			TChildQuestCondition.ITakePhoto2Condition => ITakePhoto2Condition.Pack(builder, _o.AsITakePhoto2Condition()).Value, 
			TChildQuestCondition.ITakePhotoCondition => ITakePhotoCondition.Pack(builder, _o.AsITakePhotoCondition()).Value, 
			TChildQuestCondition.ITimerQuestCondition => ITimerQuestCondition.Pack(builder, _o.AsITimerQuestCondition()).Value, 
			TChildQuestCondition.ITimeScaledPhotograph => ITimeScaledPhotograph.Pack(builder, _o.AsITimeScaledPhotograph()).Value, 
			TChildQuestCondition.IUseItemCondition => IUseItemCondition.Pack(builder, _o.AsIUseItemCondition()).Value, 
			TChildQuestCondition.IUseSkillQuestCondition => IUseSkillQuestCondition.Pack(builder, _o.AsIUseSkillQuestCondition()).Value, 
			TChildQuestCondition.IUseWeatherSwitchCondition => IUseWeatherSwitchCondition.Pack(builder, _o.AsIUseWeatherSwitchCondition()).Value, 
			TChildQuestCondition.IVisionSystemQuestCondition => IVisionSystemQuestCondition.Pack(builder, _o.AsIVisionSystemQuestCondition()).Value, 
			TChildQuestCondition.IWaitBattleCondition => IWaitBattleCondition.Pack(builder, _o.AsIWaitBattleCondition()).Value, 
			TChildQuestCondition.IWaitTimeCondition => IWaitTimeCondition.Pack(builder, _o.AsIWaitTimeCondition()).Value, 
			TChildQuestCondition.IWaitUntilLevelSequenceReachMark => IWaitUntilLevelSequenceReachMark.Pack(builder, _o.AsIWaitUntilLevelSequenceReachMark()).Value, 
			TChildQuestCondition.IWalkingPatternCondition => IWalkingPatternCondition.Pack(builder, _o.AsIWalkingPatternCondition()).Value, 
			_ => 0, 
		};
	}
}
