using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionParams_Union_0Union
{
	public IActionParams_Union_0 Type { get; set; }

	public object Value { get; set; }

	public IActionParams_Union_0Union()
	{
		Type = IActionParams_Union_0.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActionParamsT AsIActionParams()
	{
		return As<IActionParamsT>();
	}

	public static IActionParams_Union_0Union FromIActionParams(IActionParamsT _iactionparams)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IActionParams,
			Value = _iactionparams
		};
	}

	public IInvokeT AsIInvoke()
	{
		return As<IInvokeT>();
	}

	public static IActionParams_Union_0Union FromIInvoke(IInvokeT _iinvoke)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IInvoke,
			Value = _iinvoke
		};
	}

	public IInteractT AsIInteract()
	{
		return As<IInteractT>();
	}

	public static IActionParams_Union_0Union FromIInteract(IInteractT _iinteract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IInteract,
			Value = _iinteract
		};
	}

	public IFinishConditionT AsIFinishCondition()
	{
		return As<IFinishConditionT>();
	}

	public static IActionParams_Union_0Union FromIFinishCondition(IFinishConditionT _ifinishcondition)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFinishCondition,
			Value = _ifinishcondition
		};
	}

	public IGetRewardByInteractT AsIGetRewardByInteract()
	{
		return As<IGetRewardByInteractT>();
	}

	public static IActionParams_Union_0Union FromIGetRewardByInteract(IGetRewardByInteractT _igetrewardbyinteract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IGetRewardByInteract,
			Value = _igetrewardbyinteract
		};
	}

	public IWaitUntilLevelSequenceReachMarkT AsIWaitUntilLevelSequenceReachMark()
	{
		return As<IWaitUntilLevelSequenceReachMarkT>();
	}

	public static IActionParams_Union_0Union FromIWaitUntilLevelSequenceReachMark(IWaitUntilLevelSequenceReachMarkT _iwaituntillevelsequencereachmark)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IWaitUntilLevelSequenceReachMark,
			Value = _iwaituntillevelsequencereachmark
		};
	}

	public IClearEntityVisibleTagT AsIClearEntityVisibleTag()
	{
		return As<IClearEntityVisibleTagT>();
	}

	public static IActionParams_Union_0Union FromIClearEntityVisibleTag(IClearEntityVisibleTagT _iclearentityvisibletag)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClearEntityVisibleTag,
			Value = _iclearentityvisibletag
		};
	}

	public ISetEntityPosT AsISetEntityPos()
	{
		return As<ISetEntityPosT>();
	}

	public static IActionParams_Union_0Union FromISetEntityPos(ISetEntityPosT _isetentitypos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetEntityPos,
			Value = _isetentitypos
		};
	}

	public IResetEntityPosT AsIResetEntityPos()
	{
		return As<IResetEntityPosT>();
	}

	public static IActionParams_Union_0Union FromIResetEntityPos(IResetEntityPosT _iresetentitypos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IResetEntityPos,
			Value = _iresetentitypos
		};
	}

	public IServerSetPlayerPosT AsIServerSetPlayerPos()
	{
		return As<IServerSetPlayerPosT>();
	}

	public static IActionParams_Union_0Union FromIServerSetPlayerPos(IServerSetPlayerPosT _iserversetplayerpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IServerSetPlayerPos,
			Value = _iserversetplayerpos
		};
	}

	public IFixTeleControllerPosT AsIFixTeleControllerPos()
	{
		return As<IFixTeleControllerPosT>();
	}

	public static IActionParams_Union_0Union FromIFixTeleControllerPos(IFixTeleControllerPosT _ifixtelecontrollerpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFixTeleControllerPos,
			Value = _ifixtelecontrollerpos
		};
	}

	public IFixTeleControllerResetPosT AsIFixTeleControllerResetPos()
	{
		return As<IFixTeleControllerResetPosT>();
	}

	public static IActionParams_Union_0Union FromIFixTeleControllerResetPos(IFixTeleControllerResetPosT _ifixtelecontrollerresetpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFixTeleControllerResetPos,
			Value = _ifixtelecontrollerresetpos
		};
	}

	public IFixFoundationRelationT AsIFixFoundationRelation()
	{
		return As<IFixFoundationRelationT>();
	}

	public static IActionParams_Union_0Union FromIFixFoundationRelation(IFixFoundationRelationT _ifixfoundationrelation)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFixFoundationRelation,
			Value = _ifixfoundationrelation
		};
	}

	public ITraceCurrentQuestT AsITraceCurrentQuest()
	{
		return As<ITraceCurrentQuestT>();
	}

	public static IActionParams_Union_0Union FromITraceCurrentQuest(ITraceCurrentQuestT _itracecurrentquest)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITraceCurrentQuest,
			Value = _itracecurrentquest
		};
	}

	public IFixShowTargetRangeT AsIFixShowTargetRange()
	{
		return As<IFixShowTargetRangeT>();
	}

	public static IActionParams_Union_0Union FromIFixShowTargetRange(IFixShowTargetRangeT _ifixshowtargetrange)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFixShowTargetRange,
			Value = _ifixshowtargetrange
		};
	}

	public IFixGetItemT AsIFixGetItem()
	{
		return As<IFixGetItemT>();
	}

	public static IActionParams_Union_0Union FromIFixGetItem(IFixGetItemT _ifixgetitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFixGetItem,
			Value = _ifixgetitem
		};
	}

	public ILogT AsILog()
	{
		return As<ILogT>();
	}

	public static IActionParams_Union_0Union FromILog(ILogT _ilog)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ILog,
			Value = _ilog
		};
	}

	public IShowMessageT AsIShowMessage()
	{
		return As<IShowMessageT>();
	}

	public static IActionParams_Union_0Union FromIShowMessage(IShowMessageT _ishowmessage)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowMessage,
			Value = _ishowmessage
		};
	}

	public IPromptT AsIPrompt()
	{
		return As<IPromptT>();
	}

	public static IActionParams_Union_0Union FromIPrompt(IPromptT _iprompt)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPrompt,
			Value = _iprompt
		};
	}

	public ISendNpcMailT AsISendNpcMail()
	{
		return As<ISendNpcMailT>();
	}

	public static IActionParams_Union_0Union FromISendNpcMail(ISendNpcMailT _isendnpcmail)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISendNpcMail,
			Value = _isendnpcmail
		};
	}

	public IAdjustTodTimeT AsIAdjustTodTime()
	{
		return As<IAdjustTodTimeT>();
	}

	public static IActionParams_Union_0Union FromIAdjustTodTime(IAdjustTodTimeT _iadjusttodtime)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAdjustTodTime,
			Value = _iadjusttodtime
		};
	}

	public ISetAreaTimeStateT AsISetAreaTimeState()
	{
		return As<ISetAreaTimeStateT>();
	}

	public static IActionParams_Union_0Union FromISetAreaTimeState(ISetAreaTimeStateT _isetareatimestate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetAreaTimeState,
			Value = _isetareatimestate
		};
	}

	public ISetTimeScaleT AsISetTimeScale()
	{
		return As<ISetTimeScaleT>();
	}

	public static IActionParams_Union_0Union FromISetTimeScale(ISetTimeScaleT _isettimescale)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetTimeScale,
			Value = _isettimescale
		};
	}

	public IJumpTalkT AsIJumpTalk()
	{
		return As<IJumpTalkT>();
	}

	public static IActionParams_Union_0Union FromIJumpTalk(IJumpTalkT _ijumptalk)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IJumpTalk,
			Value = _ijumptalk
		};
	}

	public ISetHeadIconVisibleT AsISetHeadIconVisible()
	{
		return As<ISetHeadIconVisibleT>();
	}

	public static IActionParams_Union_0Union FromISetHeadIconVisible(ISetHeadIconVisibleT _isetheadiconvisible)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetHeadIconVisible,
			Value = _isetheadiconvisible
		};
	}

	public IPlayMontageT AsIPlayMontage()
	{
		return As<IPlayMontageT>();
	}

	public static IActionParams_Union_0Union FromIPlayMontage(IPlayMontageT _iplaymontage)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayMontage,
			Value = _iplaymontage
		};
	}

	public IAvgPlayRoleActionT AsIAvgPlayRoleAction()
	{
		return As<IAvgPlayRoleActionT>();
	}

	public static IActionParams_Union_0Union FromIAvgPlayRoleAction(IAvgPlayRoleActionT _iavgplayroleaction)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAvgPlayRoleAction,
			Value = _iavgplayroleaction
		};
	}

	public IAvgMoveRoleT AsIAvgMoveRole()
	{
		return As<IAvgMoveRoleT>();
	}

	public static IActionParams_Union_0Union FromIAvgMoveRole(IAvgMoveRoleT _iavgmoverole)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAvgMoveRole,
			Value = _iavgmoverole
		};
	}

	public IAvgFocusRoleT AsIAvgFocusRole()
	{
		return As<IAvgFocusRoleT>();
	}

	public static IActionParams_Union_0Union FromIAvgFocusRole(IAvgFocusRoleT _iavgfocusrole)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAvgFocusRole,
			Value = _iavgfocusrole
		};
	}

	public IAvgShakeUiT AsIAvgShakeUi()
	{
		return As<IAvgShakeUiT>();
	}

	public static IActionParams_Union_0Union FromIAvgShakeUi(IAvgShakeUiT _iavgshakeui)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAvgShakeUi,
			Value = _iavgshakeui
		};
	}

	public IDestroyDynamicEntitiesT AsIDestroyDynamicEntities()
	{
		return As<IDestroyDynamicEntitiesT>();
	}

	public static IActionParams_Union_0Union FromIDestroyDynamicEntities(IDestroyDynamicEntitiesT _idestroydynamicentities)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyDynamicEntities,
			Value = _idestroydynamicentities
		};
	}

	public IActorLookAtT AsIActorLookAt()
	{
		return As<IActorLookAtT>();
	}

	public static IActionParams_Union_0Union FromIActorLookAt(IActorLookAtT _iactorlookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IActorLookAt,
			Value = _iactorlookat
		};
	}

	public IActorTurnToT AsIActorTurnTo()
	{
		return As<IActorTurnToT>();
	}

	public static IActionParams_Union_0Union FromIActorTurnTo(IActorTurnToT _iactorturnto)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IActorTurnTo,
			Value = _iactorturnto
		};
	}

	public IShowTalkT AsIShowTalk()
	{
		return As<IShowTalkT>();
	}

	public static IActionParams_Union_0Union FromIShowTalk(IShowTalkT _ishowtalk)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowTalk,
			Value = _ishowtalk
		};
	}

	public IFinishTalkT AsIFinishTalk()
	{
		return As<IFinishTalkT>();
	}

	public static IActionParams_Union_0Union FromIFinishTalk(IFinishTalkT _ifinishtalk)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFinishTalk,
			Value = _ifinishtalk
		};
	}

	public IShowCenterTextT AsIShowCenterText()
	{
		return As<IShowCenterTextT>();
	}

	public static IActionParams_Union_0Union FromIShowCenterText(IShowCenterTextT _ishowcentertext)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowCenterText,
			Value = _ishowcentertext
		};
	}

	public IFinishStateT AsIFinishState()
	{
		return As<IFinishStateT>();
	}

	public static IActionParams_Union_0Union FromIFinishState(IFinishStateT _ifinishstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFinishState,
			Value = _ifinishstate
		};
	}

	public IChangeStateT AsIChangeState()
	{
		return As<IChangeStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeState(IChangeStateT _ichangestate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeState,
			Value = _ichangestate
		};
	}

	public IChangeBehaviorStateT AsIChangeBehaviorState()
	{
		return As<IChangeBehaviorStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeBehaviorState(IChangeBehaviorStateT _ichangebehaviorstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeBehaviorState,
			Value = _ichangebehaviorstate
		};
	}

	public ISetBehaviorIsPausedT AsISetBehaviorIsPaused()
	{
		return As<ISetBehaviorIsPausedT>();
	}

	public static IActionParams_Union_0Union FromISetBehaviorIsPaused(ISetBehaviorIsPausedT _isetbehaviorispaused)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetBehaviorIsPaused,
			Value = _isetbehaviorispaused
		};
	}

	public IChangeRandomStateT AsIChangeRandomState()
	{
		return As<IChangeRandomStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeRandomState(IChangeRandomStateT _ichangerandomstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeRandomState,
			Value = _ichangerandomstate
		};
	}

	public IChangeActorStateT AsIChangeActorState()
	{
		return As<IChangeActorStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeActorState(IChangeActorStateT _ichangeactorstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeActorState,
			Value = _ichangeactorstate
		};
	}

	public IChangeOtherStateT AsIChangeOtherState()
	{
		return As<IChangeOtherStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeOtherState(IChangeOtherStateT _ichangeotherstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeOtherState,
			Value = _ichangeotherstate
		};
	}

	public ISetCameraModeT AsISetCameraMode()
	{
		return As<ISetCameraModeT>();
	}

	public static IActionParams_Union_0Union FromISetCameraMode(ISetCameraModeT _isetcameramode)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetCameraMode,
			Value = _isetcameramode
		};
	}

	public IModifySceneUiSubtitleT AsIModifySceneUiSubtitle()
	{
		return As<IModifySceneUiSubtitleT>();
	}

	public static IActionParams_Union_0Union FromIModifySceneUiSubtitle(IModifySceneUiSubtitleT _imodifysceneuisubtitle)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IModifySceneUiSubtitle,
			Value = _imodifysceneuisubtitle
		};
	}

	public ISetPlotModeT AsISetPlotMode()
	{
		return As<ISetPlotModeT>();
	}

	public static IActionParams_Union_0Union FromISetPlotMode(ISetPlotModeT _isetplotmode)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetPlotMode,
			Value = _isetplotmode
		};
	}

	public IPlaySequenceDataT AsIPlaySequenceData()
	{
		return As<IPlaySequenceDataT>();
	}

	public static IActionParams_Union_0Union FromIPlaySequenceData(IPlaySequenceDataT _iplaysequencedata)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlaySequenceData,
			Value = _iplaysequencedata
		};
	}

	public IPlayCustomSequenceT AsIPlayCustomSequence()
	{
		return As<IPlayCustomSequenceT>();
	}

	public static IActionParams_Union_0Union FromIPlayCustomSequence(IPlayCustomSequenceT _iplaycustomsequence)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayCustomSequence,
			Value = _iplaycustomsequence
		};
	}

	public IPlayMovieT AsIPlayMovie()
	{
		return As<IPlayMovieT>();
	}

	public static IActionParams_Union_0Union FromIPlayMovie(IPlayMovieT _iplaymovie)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayMovie,
			Value = _iplaymovie
		};
	}

	public IPlayEffectT AsIPlayEffect()
	{
		return As<IPlayEffectT>();
	}

	public static IActionParams_Union_0Union FromIPlayEffect(IPlayEffectT _iplayeffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayEffect,
			Value = _iplayeffect
		};
	}

	public IPlayEffect2T AsIPlayEffect2()
	{
		return As<IPlayEffect2T>();
	}

	public static IActionParams_Union_0Union FromIPlayEffect2(IPlayEffect2T _iplayeffect2)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayEffect2,
			Value = _iplayeffect2
		};
	}

	public IPlayCommonEffectT AsIPlayCommonEffect()
	{
		return As<IPlayCommonEffectT>();
	}

	public static IActionParams_Union_0Union FromIPlayCommonEffect(IPlayCommonEffectT _iplaycommoneffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayCommonEffect,
			Value = _iplaycommoneffect
		};
	}

	public IPlayScreenEffectT AsIPlayScreenEffect()
	{
		return As<IPlayScreenEffectT>();
	}

	public static IActionParams_Union_0Union FromIPlayScreenEffect(IPlayScreenEffectT _iplayscreeneffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayScreenEffect,
			Value = _iplayscreeneffect
		};
	}

	public ISwitchEffectStateT AsISwitchEffectState()
	{
		return As<ISwitchEffectStateT>();
	}

	public static IActionParams_Union_0Union FromISwitchEffectState(ISwitchEffectStateT _iswitcheffectstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISwitchEffectState,
			Value = _iswitcheffectstate
		};
	}

	public IPlayDissolveEffectT AsIPlayDissolveEffect()
	{
		return As<IPlayDissolveEffectT>();
	}

	public static IActionParams_Union_0Union FromIPlayDissolveEffect(IPlayDissolveEffectT _iplaydissolveeffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayDissolveEffect,
			Value = _iplaydissolveeffect
		};
	}

	public IPlayMpcEffectT AsIPlayMpcEffect()
	{
		return As<IPlayMpcEffectT>();
	}

	public static IActionParams_Union_0Union FromIPlayMpcEffect(IPlayMpcEffectT _iplaympceffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayMpcEffect,
			Value = _iplaympceffect
		};
	}

	public IRemoveEffectT AsIRemoveEffect()
	{
		return As<IRemoveEffectT>();
	}

	public static IActionParams_Union_0Union FromIRemoveEffect(IRemoveEffectT _iremoveeffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveEffect,
			Value = _iremoveeffect
		};
	}

	public IWaitT AsIWait()
	{
		return As<IWaitT>();
	}

	public static IActionParams_Union_0Union FromIWait(IWaitT _iwait)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IWait,
			Value = _iwait
		};
	}

	public IMoveToPosAT AsIMoveToPosA()
	{
		return As<IMoveToPosAT>();
	}

	public static IActionParams_Union_0Union FromIMoveToPosA(IMoveToPosAT _imovetoposa)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IMoveToPosA,
			Value = _imovetoposa
		};
	}

	public ISetMoveSpeedT AsISetMoveSpeed()
	{
		return As<ISetMoveSpeedT>();
	}

	public static IActionParams_Union_0Union FromISetMoveSpeed(ISetMoveSpeedT _isetmovespeed)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetMoveSpeed,
			Value = _isetmovespeed
		};
	}

	public ISetPosAT AsISetPosA()
	{
		return As<ISetPosAT>();
	}

	public static IActionParams_Union_0Union FromISetPosA(ISetPosAT _isetposa)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetPosA,
			Value = _isetposa
		};
	}

	public IFaceToPosT AsIFaceToPos()
	{
		return As<IFaceToPosT>();
	}

	public static IActionParams_Union_0Union FromIFaceToPos(IFaceToPosT _ifacetopos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFaceToPos,
			Value = _ifacetopos
		};
	}

	public ISpawnChildT AsISpawnChild()
	{
		return As<ISpawnChildT>();
	}

	public static IActionParams_Union_0Union FromISpawnChild(ISpawnChildT _ispawnchild)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISpawnChild,
			Value = _ispawnchild
		};
	}

	public ISimpleMoveT AsISimpleMove()
	{
		return As<ISimpleMoveT>();
	}

	public static IActionParams_Union_0Union FromISimpleMove(ISimpleMoveT _isimplemove)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISimpleMove,
			Value = _isimplemove
		};
	}

	public ISetNumberVarT AsISetNumberVar()
	{
		return As<ISetNumberVarT>();
	}

	public static IActionParams_Union_0Union FromISetNumberVar(ISetNumberVarT _isetnumbervar)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetNumberVar,
			Value = _isetnumbervar
		};
	}

	public ISyncVarToActorStateT AsISyncVarToActorState()
	{
		return As<ISyncVarToActorStateT>();
	}

	public static IActionParams_Union_0Union FromISyncVarToActorState(ISyncVarToActorStateT _isyncvartoactorstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISyncVarToActorState,
			Value = _isyncvartoactorstate
		};
	}

	public IDoCalculateT AsIDoCalculate()
	{
		return As<IDoCalculateT>();
	}

	public static IActionParams_Union_0Union FromIDoCalculate(IDoCalculateT _idocalculate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDoCalculate,
			Value = _idocalculate
		};
	}

	public ICallByConditionT AsICallByCondition()
	{
		return As<ICallByConditionT>();
	}

	public static IActionParams_Union_0Union FromICallByCondition(ICallByConditionT _icallbycondition)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICallByCondition,
			Value = _icallbycondition
		};
	}

	public ICallFunctionT AsICallFunction()
	{
		return As<ICallFunctionT>();
	}

	public static IActionParams_Union_0Union FromICallFunction(ICallFunctionT _icallfunction)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICallFunction,
			Value = _icallfunction
		};
	}

	public IAddFlowInteractOptionT AsIAddFlowInteractOption()
	{
		return As<IAddFlowInteractOptionT>();
	}

	public static IActionParams_Union_0Union FromIAddFlowInteractOption(IAddFlowInteractOptionT _iaddflowinteractoption)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddFlowInteractOption,
			Value = _iaddflowinteractoption
		};
	}

	public IRemoveFlowInteractOptionT AsIRemoveFlowInteractOption()
	{
		return As<IRemoveFlowInteractOptionT>();
	}

	public static IActionParams_Union_0Union FromIRemoveFlowInteractOption(IRemoveFlowInteractOptionT _iremoveflowinteractoption)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveFlowInteractOption,
			Value = _iremoveflowinteractoption
		};
	}

	public IChangeInteractOptionTextT AsIChangeInteractOptionText()
	{
		return As<IChangeInteractOptionTextT>();
	}

	public static IActionParams_Union_0Union FromIChangeInteractOptionText(IChangeInteractOptionTextT _ichangeinteractoptiontext)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeInteractOptionText,
			Value = _ichangeinteractoptiontext
		};
	}

	public ISpawnEntityT AsISpawnEntity()
	{
		return As<ISpawnEntityT>();
	}

	public static IActionParams_Union_0Union FromISpawnEntity(ISpawnEntityT _ispawnentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISpawnEntity,
			Value = _ispawnentity
		};
	}

	public IDestroyAllChildT AsIDestroyAllChild()
	{
		return As<IDestroyAllChildT>();
	}

	public static IActionParams_Union_0Union FromIDestroyAllChild(IDestroyAllChildT _idestroyallchild)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyAllChild,
			Value = _idestroyallchild
		};
	}

	public IDestroyEntityT AsIDestroyEntity()
	{
		return As<IDestroyEntityT>();
	}

	public static IActionParams_Union_0Union FromIDestroyEntity(IDestroyEntityT _idestroyentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyEntity,
			Value = _idestroyentity
		};
	}

	public IPlayFlowT AsIPlayFlow()
	{
		return As<IPlayFlowT>();
	}

	public static IActionParams_Union_0Union FromIPlayFlow(IPlayFlowT _iplayflow)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayFlow,
			Value = _iplayflow
		};
	}

	public IBubbleDataT AsIBubbleData()
	{
		return As<IBubbleDataT>();
	}

	public static IActionParams_Union_0Union FromIBubbleData(IBubbleDataT _ibubbledata)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IBubbleData,
			Value = _ibubbledata
		};
	}

	public IPlayerLookAtT AsIPlayerLookAt()
	{
		return As<IPlayerLookAtT>();
	}

	public static IActionParams_Union_0Union FromIPlayerLookAt(IPlayerLookAtT _iplayerlookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayerLookAt,
			Value = _iplayerlookat
		};
	}

	public IEntityLookAtT AsIEntityLookAt()
	{
		return As<IEntityLookAtT>();
	}

	public static IActionParams_Union_0Union FromIEntityLookAt(IEntityLookAtT _ientitylookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEntityLookAt,
			Value = _ientitylookat
		};
	}

	public ICharacterLookAtT AsICharacterLookAt()
	{
		return As<ICharacterLookAtT>();
	}

	public static IActionParams_Union_0Union FromICharacterLookAt(ICharacterLookAtT _icharacterlookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICharacterLookAt,
			Value = _icharacterlookat
		};
	}

	public IPlayerLookTowardsT AsIPlayerLookTowards()
	{
		return As<IPlayerLookTowardsT>();
	}

	public static IActionParams_Union_0Union FromIPlayerLookTowards(IPlayerLookTowardsT _iplayerlooktowards)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayerLookTowards,
			Value = _iplayerlooktowards
		};
	}

	public IEntityTurnToT AsIEntityTurnTo()
	{
		return As<IEntityTurnToT>();
	}

	public static IActionParams_Union_0Union FromIEntityTurnTo(IEntityTurnToT _ientityturnto)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEntityTurnTo,
			Value = _ientityturnto
		};
	}

	public ICameraLookAtT AsICameraLookAt()
	{
		return As<ICameraLookAtT>();
	}

	public static IActionParams_Union_0Union FromICameraLookAt(ICameraLookAtT _icameralookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICameraLookAt,
			Value = _icameralookat
		};
	}

	public IStopCameraLookAtT AsIStopCameraLookAt()
	{
		return As<IStopCameraLookAtT>();
	}

	public static IActionParams_Union_0Union FromIStopCameraLookAt(IStopCameraLookAtT _istopcameralookat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IStopCameraLookAt,
			Value = _istopcameralookat
		};
	}

	public ISetVarT AsISetVar()
	{
		return As<ISetVarT>();
	}

	public static IActionParams_Union_0Union FromISetVar(ISetVarT _isetvar)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetVar,
			Value = _isetvar
		};
	}

	public ISetActorVarT AsISetActorVar()
	{
		return As<ISetActorVarT>();
	}

	public static IActionParams_Union_0Union FromISetActorVar(ISetActorVarT _isetactorvar)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetActorVar,
			Value = _isetactorvar
		};
	}

	public ICalculateVarT AsICalculateVar()
	{
		return As<ICalculateVarT>();
	}

	public static IActionParams_Union_0Union FromICalculateVar(ICalculateVarT _icalculatevar)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICalculateVar,
			Value = _icalculatevar
		};
	}

	public IRandomVarT AsIRandomVar()
	{
		return As<IRandomVarT>();
	}

	public static IActionParams_Union_0Union FromIRandomVar(IRandomVarT _irandomvar)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRandomVar,
			Value = _irandomvar
		};
	}

	public IGuideTriggerT AsIGuideTrigger()
	{
		return As<IGuideTriggerT>();
	}

	public static IActionParams_Union_0Union FromIGuideTrigger(IGuideTriggerT _iguidetrigger)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IGuideTrigger,
			Value = _iguidetrigger
		};
	}

	public ICompleteGuideT AsICompleteGuide()
	{
		return As<ICompleteGuideT>();
	}

	public static IActionParams_Union_0Union FromICompleteGuide(ICompleteGuideT _icompleteguide)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICompleteGuide,
			Value = _icompleteguide
		};
	}

	public IGetItemT AsIGetItem()
	{
		return As<IGetItemT>();
	}

	public static IActionParams_Union_0Union FromIGetItem(IGetItemT _igetitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IGetItem,
			Value = _igetitem
		};
	}

	public IDestroyQuestItemT AsIDestroyQuestItem()
	{
		return As<IDestroyQuestItemT>();
	}

	public static IActionParams_Union_0Union FromIDestroyQuestItem(IDestroyQuestItemT _idestroyquestitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyQuestItem,
			Value = _idestroyquestitem
		};
	}

	public IAwakeEntityT AsIAwakeEntity()
	{
		return As<IAwakeEntityT>();
	}

	public static IActionParams_Union_0Union FromIAwakeEntity(IAwakeEntityT _iawakeentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAwakeEntity,
			Value = _iawakeentity
		};
	}

	public ISetEntityVisibleT AsISetEntityVisible()
	{
		return As<ISetEntityVisibleT>();
	}

	public static IActionParams_Union_0Union FromISetEntityVisible(ISetEntityVisibleT _isetentityvisible)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetEntityVisible,
			Value = _isetentityvisible
		};
	}

	public ISetEntityClientVisibleT AsISetEntityClientVisible()
	{
		return As<ISetEntityClientVisibleT>();
	}

	public static IActionParams_Union_0Union FromISetEntityClientVisible(ISetEntityClientVisibleT _isetentityclientvisible)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetEntityClientVisible,
			Value = _isetentityclientvisible
		};
	}

	public ISetEntityClientVisibleSaveT AsISetEntityClientVisibleSave()
	{
		return As<ISetEntityClientVisibleSaveT>();
	}

	public static IActionParams_Union_0Union FromISetEntityClientVisibleSave(ISetEntityClientVisibleSaveT _isetentityclientvisiblesave)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetEntityClientVisibleSave,
			Value = _isetentityclientvisiblesave
		};
	}

	public ILockEntityT AsILockEntity()
	{
		return As<ILockEntityT>();
	}

	public static IActionParams_Union_0Union FromILockEntity(ILockEntityT _ilockentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ILockEntity,
			Value = _ilockentity
		};
	}

	public IUnlockEntityT AsIUnlockEntity()
	{
		return As<IUnlockEntityT>();
	}

	public static IActionParams_Union_0Union FromIUnlockEntity(IUnlockEntityT _iunlockentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUnlockEntity,
			Value = _iunlockentity
		};
	}

	public ICompleteChildQuestT AsICompleteChildQuest()
	{
		return As<ICompleteChildQuestT>();
	}

	public static IActionParams_Union_0Union FromICompleteChildQuest(ICompleteChildQuestT _icompletechildquest)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICompleteChildQuest,
			Value = _icompletechildquest
		};
	}

	public IAcceptCurrentQuestT AsIAcceptCurrentQuest()
	{
		return As<IAcceptCurrentQuestT>();
	}

	public static IActionParams_Union_0Union FromIAcceptCurrentQuest(IAcceptCurrentQuestT _iacceptcurrentquest)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAcceptCurrentQuest,
			Value = _iacceptcurrentquest
		};
	}

	public IFinishDoInteractT AsIFinishDoInteract()
	{
		return As<IFinishDoInteractT>();
	}

	public static IActionParams_Union_0Union FromIFinishDoInteract(IFinishDoInteractT _ifinishdointeract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFinishDoInteract,
			Value = _ifinishdointeract
		};
	}

	public IModifyEntityDecorationT AsIModifyEntityDecoration()
	{
		return As<IModifyEntityDecorationT>();
	}

	public static IActionParams_Union_0Union FromIModifyEntityDecoration(IModifyEntityDecorationT _imodifyentitydecoration)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IModifyEntityDecoration,
			Value = _imodifyentitydecoration
		};
	}

	public IAddBuffToEntityT AsIAddBuffToEntity()
	{
		return As<IAddBuffToEntityT>();
	}

	public static IActionParams_Union_0Union FromIAddBuffToEntity(IAddBuffToEntityT _iaddbufftoentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddBuffToEntity,
			Value = _iaddbufftoentity
		};
	}

	public IAddBuffToPlayerT AsIAddBuffToPlayer()
	{
		return As<IAddBuffToPlayerT>();
	}

	public static IActionParams_Union_0Union FromIAddBuffToPlayer(IAddBuffToPlayerT _iaddbufftoplayer)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddBuffToPlayer,
			Value = _iaddbufftoplayer
		};
	}

	public IAddBuffToFollowShooterT AsIAddBuffToFollowShooter()
	{
		return As<IAddBuffToFollowShooterT>();
	}

	public static IActionParams_Union_0Union FromIAddBuffToFollowShooter(IAddBuffToFollowShooterT _iaddbufftofollowshooter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddBuffToFollowShooter,
			Value = _iaddbufftofollowshooter
		};
	}

	public IOpenSystemBoardT AsIOpenSystemBoard()
	{
		return As<IOpenSystemBoardT>();
	}

	public static IActionParams_Union_0Union FromIOpenSystemBoard(IOpenSystemBoardT _iopensystemboard)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IOpenSystemBoard,
			Value = _iopensystemboard
		};
	}

	public IOpenSystemFunctionT AsIOpenSystemFunction()
	{
		return As<IOpenSystemFunctionT>();
	}

	public static IActionParams_Union_0Union FromIOpenSystemFunction(IOpenSystemFunctionT _iopensystemfunction)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IOpenSystemFunction,
			Value = _iopensystemfunction
		};
	}

	public IChangeEntityStateT AsIChangeEntityState()
	{
		return As<IChangeEntityStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeEntityState(IChangeEntityStateT _ichangeentitystate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeEntityState,
			Value = _ichangeentitystate
		};
	}

	public IChangeEntityStateDirectlyT AsIChangeEntityStateDirectly()
	{
		return As<IChangeEntityStateDirectlyT>();
	}

	public static IActionParams_Union_0Union FromIChangeEntityStateDirectly(IChangeEntityStateDirectlyT _ichangeentitystatedirectly)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeEntityStateDirectly,
			Value = _ichangeentitystatedirectly
		};
	}

	public IChangeEntityStateBatchDirectlyT AsIChangeEntityStateBatchDirectly()
	{
		return As<IChangeEntityStateBatchDirectlyT>();
	}

	public static IActionParams_Union_0Union FromIChangeEntityStateBatchDirectly(IChangeEntityStateBatchDirectlyT _ichangeentitystatebatchdirectly)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeEntityStateBatchDirectly,
			Value = _ichangeentitystatebatchdirectly
		};
	}

	public IChangeEntityStateLoopT AsIChangeEntityStateLoop()
	{
		return As<IChangeEntityStateLoopT>();
	}

	public static IActionParams_Union_0Union FromIChangeEntityStateLoop(IChangeEntityStateLoopT _ichangeentitystateloop)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeEntityStateLoop,
			Value = _ichangeentitystateloop
		};
	}

	public IChangeNpcPerformStateT AsIChangeNpcPerformState()
	{
		return As<IChangeNpcPerformStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeNpcPerformState(IChangeNpcPerformStateT _ichangenpcperformstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeNpcPerformState,
			Value = _ichangenpcperformstate
		};
	}

	public ISetForceLockT AsISetForceLock()
	{
		return As<ISetForceLockT>();
	}

	public static IActionParams_Union_0Union FromISetForceLock(ISetForceLockT _isetforcelock)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetForceLock,
			Value = _isetforcelock
		};
	}

	public ISetAreaStateT AsISetAreaState()
	{
		return As<ISetAreaStateT>();
	}

	public static IActionParams_Union_0Union FromISetAreaState(ISetAreaStateT _isetareastate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetAreaState,
			Value = _isetareastate
		};
	}

	public ISetWuYinQuStateT AsISetWuYinQuState()
	{
		return As<ISetWuYinQuStateT>();
	}

	public static IActionParams_Union_0Union FromISetWuYinQuState(ISetWuYinQuStateT _isetwuyinqustate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetWuYinQuState,
			Value = _isetwuyinqustate
		};
	}

	public IRemoveBuffFromEntityT AsIRemoveBuffFromEntity()
	{
		return As<IRemoveBuffFromEntityT>();
	}

	public static IActionParams_Union_0Union FromIRemoveBuffFromEntity(IRemoveBuffFromEntityT _iremovebufffromentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveBuffFromEntity,
			Value = _iremovebufffromentity
		};
	}

	public IRemoveBuffFromPlayerT AsIRemoveBuffFromPlayer()
	{
		return As<IRemoveBuffFromPlayerT>();
	}

	public static IActionParams_Union_0Union FromIRemoveBuffFromPlayer(IRemoveBuffFromPlayerT _iremovebufffromplayer)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveBuffFromPlayer,
			Value = _iremovebufffromplayer
		};
	}

	public ICollectT AsICollect()
	{
		return As<ICollectT>();
	}

	public static IActionParams_Union_0Union FromICollect(ICollectT _icollect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICollect,
			Value = _icollect
		};
	}

	public IDestroyT AsIDestroy()
	{
		return As<IDestroyT>();
	}

	public static IActionParams_Union_0Union FromIDestroy(IDestroyT _idestroy)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroy,
			Value = _idestroy
		};
	}

	public IDestroySelfT AsIDestroySelf()
	{
		return As<IDestroySelfT>();
	}

	public static IActionParams_Union_0Union FromIDestroySelf(IDestroySelfT _idestroyself)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroySelf,
			Value = _idestroyself
		};
	}

	public ISetPlayerMoveControlT AsISetPlayerMoveControl()
	{
		return As<ISetPlayerMoveControlT>();
	}

	public static IActionParams_Union_0Union FromISetPlayerMoveControl(ISetPlayerMoveControlT _isetplayermovecontrol)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetPlayerMoveControl,
			Value = _isetplayermovecontrol
		};
	}

	public IUnlockTeleportTriggerT AsIUnlockTeleportTrigger()
	{
		return As<IUnlockTeleportTriggerT>();
	}

	public static IActionParams_Union_0Union FromIUnlockTeleportTrigger(IUnlockTeleportTriggerT _iunlockteleporttrigger)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUnlockTeleportTrigger,
			Value = _iunlockteleporttrigger
		};
	}

	public IChangeTeamPositionT AsIChangeTeamPosition()
	{
		return As<IChangeTeamPositionT>();
	}

	public static IActionParams_Union_0Union FromIChangeTeamPosition(IChangeTeamPositionT _ichangeteamposition)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeTeamPosition,
			Value = _ichangeteamposition
		};
	}

	public IClientChangeTeamPositionT AsIClientChangeTeamPosition()
	{
		return As<IClientChangeTeamPositionT>();
	}

	public static IActionParams_Union_0Union FromIClientChangeTeamPosition(IClientChangeTeamPositionT _iclientchangeteamposition)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClientChangeTeamPosition,
			Value = _iclientchangeteamposition
		};
	}

	public IClaimLevelPlayRewardT AsIClaimLevelPlayReward()
	{
		return As<IClaimLevelPlayRewardT>();
	}

	public static IActionParams_Union_0Union FromIClaimLevelPlayReward(IClaimLevelPlayRewardT _iclaimlevelplayreward)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClaimLevelPlayReward,
			Value = _iclaimlevelplayreward
		};
	}

	public IClaimDynamicEntityRewardT AsIClaimDynamicEntityReward()
	{
		return As<IClaimDynamicEntityRewardT>();
	}

	public static IActionParams_Union_0Union FromIClaimDynamicEntityReward(IClaimDynamicEntityRewardT _iclaimdynamicentityreward)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClaimDynamicEntityReward,
			Value = _iclaimdynamicentityreward
		};
	}

	public IClearFishingCabinInSaleItemsT AsIClearFishingCabinInSaleItems()
	{
		return As<IClearFishingCabinInSaleItemsT>();
	}

	public static IActionParams_Union_0Union FromIClearFishingCabinInSaleItems(IClearFishingCabinInSaleItemsT _iclearfishingcabininsaleitems)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClearFishingCabinInSaleItems,
			Value = _iclearfishingcabininsaleitems
		};
	}

	public IAcceptFishingEntrustT AsIAcceptFishingEntrust()
	{
		return As<IAcceptFishingEntrustT>();
	}

	public static IActionParams_Union_0Union FromIAcceptFishingEntrust(IAcceptFishingEntrustT _iacceptfishingentrust)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAcceptFishingEntrust,
			Value = _iacceptfishingentrust
		};
	}

	public IDestroyFishingBoatT AsIDestroyFishingBoat()
	{
		return As<IDestroyFishingBoatT>();
	}

	public static IActionParams_Union_0Union FromIDestroyFishingBoat(IDestroyFishingBoatT _idestroyfishingboat)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyFishingBoat,
			Value = _idestroyfishingboat
		};
	}

	public ITeleportDungeonT AsITeleportDungeon()
	{
		return As<ITeleportDungeonT>();
	}

	public static IActionParams_Union_0Union FromITeleportDungeon(ITeleportDungeonT _iteleportdungeon)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITeleportDungeon,
			Value = _iteleportdungeon
		};
	}

	public IStopUiScreenEffectT AsIStopUiScreenEffect()
	{
		return As<IStopUiScreenEffectT>();
	}

	public static IActionParams_Union_0Union FromIStopUiScreenEffect(IStopUiScreenEffectT _istopuiscreeneffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IStopUiScreenEffect,
			Value = _istopuiscreeneffect
		};
	}

	public IClaimDungeonRewardT AsIClaimDungeonReward()
	{
		return As<IClaimDungeonRewardT>();
	}

	public static IActionParams_Union_0Union FromIClaimDungeonReward(IClaimDungeonRewardT _iclaimdungeonreward)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClaimDungeonReward,
			Value = _iclaimdungeonreward
		};
	}

	public ISettlementDungeonT AsISettlementDungeon()
	{
		return As<ISettlementDungeonT>();
	}

	public static IActionParams_Union_0Union FromISettlementDungeon(ISettlementDungeonT _isettlementdungeon)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISettlementDungeon,
			Value = _isettlementdungeon
		};
	}

	public IExitDungeonT AsIExitDungeon()
	{
		return As<IExitDungeonT>();
	}

	public static IActionParams_Union_0Union FromIExitDungeon(IExitDungeonT _iexitdungeon)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IExitDungeon,
			Value = _iexitdungeon
		};
	}

	public IUnlockDungeonEntryT AsIUnlockDungeonEntry()
	{
		return As<IUnlockDungeonEntryT>();
	}

	public static IActionParams_Union_0Union FromIUnlockDungeonEntry(IUnlockDungeonEntryT _iunlockdungeonentry)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUnlockDungeonEntry,
			Value = _iunlockdungeonentry
		};
	}

	public IFinishDungeonT AsIFinishDungeon()
	{
		return As<IFinishDungeonT>();
	}

	public static IActionParams_Union_0Union FromIFinishDungeon(IFinishDungeonT _ifinishdungeon)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFinishDungeon,
			Value = _ifinishdungeon
		};
	}

	public ISetReviveRegionT AsISetReviveRegion()
	{
		return As<ISetReviveRegionT>();
	}

	public static IActionParams_Union_0Union FromISetReviveRegion(ISetReviveRegionT _isetreviveregion)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetReviveRegion,
			Value = _isetreviveregion
		};
	}

	public IPromptQuestChapterUIT AsIPromptQuestChapterUI()
	{
		return As<IPromptQuestChapterUIT>();
	}

	public static IActionParams_Union_0Union FromIPromptQuestChapterUI(IPromptQuestChapterUIT _ipromptquestchapterui)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPromptQuestChapterUI,
			Value = _ipromptquestchapterui
		};
	}

	public IFireBulletT AsIFireBullet()
	{
		return As<IFireBulletT>();
	}

	public static IActionParams_Union_0Union FromIFireBullet(IFireBulletT _ifirebullet)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFireBullet,
			Value = _ifirebullet
		};
	}

	public IFireBulletEffectT AsIFireBulletEffect()
	{
		return As<IFireBulletEffectT>();
	}

	public static IActionParams_Union_0Union FromIFireBulletEffect(IFireBulletEffectT _ifirebulleteffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFireBulletEffect,
			Value = _ifirebulleteffect
		};
	}

	public ISetAssistCharacterPosT AsISetAssistCharacterPos()
	{
		return As<ISetAssistCharacterPosT>();
	}

	public static IActionParams_Union_0Union FromISetAssistCharacterPos(ISetAssistCharacterPosT _isetassistcharacterpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetAssistCharacterPos,
			Value = _isetassistcharacterpos
		};
	}

	public ISetPlayerPosT AsISetPlayerPos()
	{
		return As<ISetPlayerPosT>();
	}

	public static IActionParams_Union_0Union FromISetPlayerPos(ISetPlayerPosT _isetplayerpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetPlayerPos,
			Value = _isetplayerpos
		};
	}

	public IClientSetPlayerPosT AsIClientSetPlayerPos()
	{
		return As<IClientSetPlayerPosT>();
	}

	public static IActionParams_Union_0Union FromIClientSetPlayerPos(IClientSetPlayerPosT _iclientsetplayerpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClientSetPlayerPos,
			Value = _iclientsetplayerpos
		};
	}

	public IClientPreEnableSubLevelsT AsIClientPreEnableSubLevels()
	{
		return As<IClientPreEnableSubLevelsT>();
	}

	public static IActionParams_Union_0Union FromIClientPreEnableSubLevels(IClientPreEnableSubLevelsT _iclientpreenablesublevels)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClientPreEnableSubLevels,
			Value = _iclientpreenablesublevels
		};
	}

	public IRogueGotoNextFloorT AsIRogueGotoNextFloor()
	{
		return As<IRogueGotoNextFloorT>();
	}

	public static IActionParams_Union_0Union FromIRogueGotoNextFloor(IRogueGotoNextFloorT _iroguegotonextfloor)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRogueGotoNextFloor,
			Value = _iroguegotonextfloor
		};
	}

	public IRogueSelectRoomT AsIRogueSelectRoom()
	{
		return As<IRogueSelectRoomT>();
	}

	public static IActionParams_Union_0Union FromIRogueSelectRoom(IRogueSelectRoomT _irogueselectroom)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRogueSelectRoom,
			Value = _irogueselectroom
		};
	}

	public IRogueActivatePortalT AsIRogueActivatePortal()
	{
		return As<IRogueActivatePortalT>();
	}

	public static IActionParams_Union_0Union FromIRogueActivatePortal(IRogueActivatePortalT _irogueactivateportal)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRogueActivatePortal,
			Value = _irogueactivateportal
		};
	}

	public IRogueReceiveRewardT AsIRogueReceiveReward()
	{
		return As<IRogueReceiveRewardT>();
	}

	public static IActionParams_Union_0Union FromIRogueReceiveReward(IRogueReceiveRewardT _iroguereceivereward)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRogueReceiveReward,
			Value = _iroguereceivereward
		};
	}

	public IChangeSelfEntityStateT AsIChangeSelfEntityState()
	{
		return As<IChangeSelfEntityStateT>();
	}

	public static IActionParams_Union_0Union FromIChangeSelfEntityState(IChangeSelfEntityStateT _ichangeselfentitystate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeSelfEntityState,
			Value = _ichangeselfentitystate
		};
	}

	public IInterludeActionsT AsIInterludeActions()
	{
		return As<IInterludeActionsT>();
	}

	public static IActionParams_Union_0Union FromIInterludeActions(IInterludeActionsT _iinterludeactions)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IInterludeActions,
			Value = _iinterludeactions
		};
	}

	public IAddBuffToTriggeredEntityT AsIAddBuffToTriggeredEntity()
	{
		return As<IAddBuffToTriggeredEntityT>();
	}

	public static IActionParams_Union_0Union FromIAddBuffToTriggeredEntity(IAddBuffToTriggeredEntityT _iaddbufftotriggeredentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddBuffToTriggeredEntity,
			Value = _iaddbufftotriggeredentity
		};
	}

	public IRemoveBuffToTriggeredEntityT AsIRemoveBuffToTriggeredEntity()
	{
		return As<IRemoveBuffToTriggeredEntityT>();
	}

	public static IActionParams_Union_0Union FromIRemoveBuffToTriggeredEntity(IRemoveBuffToTriggeredEntityT _iremovebufftotriggeredentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveBuffToTriggeredEntity,
			Value = _iremovebufftotriggeredentity
		};
	}

	public IDetectTriggerT AsIDetectTrigger()
	{
		return As<IDetectTriggerT>();
	}

	public static IActionParams_Union_0Union FromIDetectTrigger(IDetectTriggerT _idetecttrigger)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDetectTrigger,
			Value = _idetecttrigger
		};
	}

	public IItemFoundationMatchT AsIItemFoundationMatch()
	{
		return As<IItemFoundationMatchT>();
	}

	public static IActionParams_Union_0Union FromIItemFoundationMatch(IItemFoundationMatchT _iitemfoundationmatch)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IItemFoundationMatch,
			Value = _iitemfoundationmatch
		};
	}

	public ISetBattleStateT AsISetBattleState()
	{
		return As<ISetBattleStateT>();
	}

	public static IActionParams_Union_0Union FromISetBattleState(ISetBattleStateT _isetbattlestate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetBattleState,
			Value = _isetbattlestate
		};
	}

	public IExecBattleActionT AsIExecBattleAction()
	{
		return As<IExecBattleActionT>();
	}

	public static IActionParams_Union_0Union FromIExecBattleAction(IExecBattleActionT _iexecbattleaction)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IExecBattleAction,
			Value = _iexecbattleaction
		};
	}

	public IExecClientMonsterNpcInteractT AsIExecClientMonsterNpcInteract()
	{
		return As<IExecClientMonsterNpcInteractT>();
	}

	public static IActionParams_Union_0Union FromIExecClientMonsterNpcInteract(IExecClientMonsterNpcInteractT _iexecclientmonsternpcinteract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IExecClientMonsterNpcInteract,
			Value = _iexecclientmonsternpcinteract
		};
	}

	public IExecClientBattleActionT AsIExecClientBattleAction()
	{
		return As<IExecClientBattleActionT>();
	}

	public static IActionParams_Union_0Union FromIExecClientBattleAction(IExecClientBattleActionT _iexecclientbattleaction)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IExecClientBattleAction,
			Value = _iexecclientbattleaction
		};
	}

	public IWaitBattleConditionT AsIWaitBattleCondition()
	{
		return As<IWaitBattleConditionT>();
	}

	public static IActionParams_Union_0Union FromIWaitBattleCondition(IWaitBattleConditionT _iwaitbattlecondition)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IWaitBattleCondition,
			Value = _iwaitbattlecondition
		};
	}

	public IEnableHostilityT AsIEnableHostility()
	{
		return As<IEnableHostilityT>();
	}

	public static IActionParams_Union_0Union FromIEnableHostility(IEnableHostilityT _ienablehostility)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEnableHostility,
			Value = _ienablehostility
		};
	}

	public IUnlockSystemItemT AsIUnlockSystemItem()
	{
		return As<IUnlockSystemItemT>();
	}

	public static IActionParams_Union_0Union FromIUnlockSystemItem(IUnlockSystemItemT _iunlocksystemitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUnlockSystemItem,
			Value = _iunlocksystemitem
		};
	}

	public IClientUnlockAchievementSystemItemT AsIClientUnlockAchievementSystemItem()
	{
		return As<IClientUnlockAchievementSystemItemT>();
	}

	public static IActionParams_Union_0Union FromIClientUnlockAchievementSystemItem(IClientUnlockAchievementSystemItemT _iclientunlockachievementsystemitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClientUnlockAchievementSystemItem,
			Value = _iclientunlockachievementsystemitem
		};
	}

	public IAddPlayBubbleT AsIAddPlayBubble()
	{
		return As<IAddPlayBubbleT>();
	}

	public static IActionParams_Union_0Union FromIAddPlayBubble(IAddPlayBubbleT _iaddplaybubble)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddPlayBubble,
			Value = _iaddplaybubble
		};
	}

	public IPlayBubbleT AsIPlayBubble()
	{
		return As<IPlayBubbleT>();
	}

	public static IActionParams_Union_0Union FromIPlayBubble(IPlayBubbleT _iplaybubble)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayBubble,
			Value = _iplaybubble
		};
	}

	public IClearPlayBubbleT AsIClearPlayBubble()
	{
		return As<IClearPlayBubbleT>();
	}

	public static IActionParams_Union_0Union FromIClearPlayBubble(IClearPlayBubbleT _iclearplaybubble)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClearPlayBubble,
			Value = _iclearplaybubble
		};
	}

	public IMoveWithSplineT AsIMoveWithSpline()
	{
		return As<IMoveWithSplineT>();
	}

	public static IActionParams_Union_0Union FromIMoveWithSpline(IMoveWithSplineT _imovewithspline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IMoveWithSpline,
			Value = _imovewithspline
		};
	}

	public INewMoveWithSplineT AsINewMoveWithSpline()
	{
		return As<INewMoveWithSplineT>();
	}

	public static IActionParams_Union_0Union FromINewMoveWithSpline(INewMoveWithSplineT _inewmovewithspline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.INewMoveWithSpline,
			Value = _inewmovewithspline
		};
	}

	public IStopNewMoveWithSplineT AsIStopNewMoveWithSpline()
	{
		return As<IStopNewMoveWithSplineT>();
	}

	public static IActionParams_Union_0Union FromIStopNewMoveWithSpline(IStopNewMoveWithSplineT _istopnewmovewithspline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IStopNewMoveWithSpline,
			Value = _istopnewmovewithspline
		};
	}

	public ICharacterMoveToPointT AsICharacterMoveToPoint()
	{
		return As<ICharacterMoveToPointT>();
	}

	public static IActionParams_Union_0Union FromICharacterMoveToPoint(ICharacterMoveToPointT _icharactermovetopoint)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICharacterMoveToPoint,
			Value = _icharactermovetopoint
		};
	}

	public IPlayerMoveToPointT AsIPlayerMoveToPoint()
	{
		return As<IPlayerMoveToPointT>();
	}

	public static IActionParams_Union_0Union FromIPlayerMoveToPoint(IPlayerMoveToPointT _iplayermovetopoint)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPlayerMoveToPoint,
			Value = _iplayermovetopoint
		};
	}

	public INpcMoveToPointT AsINpcMoveToPoint()
	{
		return As<INpcMoveToPointT>();
	}

	public static IActionParams_Union_0Union FromINpcMoveToPoint(INpcMoveToPointT _inpcmovetopoint)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.INpcMoveToPoint,
			Value = _inpcmovetopoint
		};
	}

	public IAssistCharacterMoveToPoint2T AsIAssistCharacterMoveToPoint2()
	{
		return As<IAssistCharacterMoveToPoint2T>();
	}

	public static IActionParams_Union_0Union FromIAssistCharacterMoveToPoint2(IAssistCharacterMoveToPoint2T _iassistcharactermovetopoint2)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAssistCharacterMoveToPoint2,
			Value = _iassistcharactermovetopoint2
		};
	}

	public IToggleScanSplineEffectT AsIToggleScanSplineEffect()
	{
		return As<IToggleScanSplineEffectT>();
	}

	public static IActionParams_Union_0Union FromIToggleScanSplineEffect(IToggleScanSplineEffectT _itogglescansplineeffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IToggleScanSplineEffect,
			Value = _itogglescansplineeffect
		};
	}

	public IOpenTraceSplineT AsIOpenTraceSpline()
	{
		return As<IOpenTraceSplineT>();
	}

	public static IActionParams_Union_0Union FromIOpenTraceSpline(IOpenTraceSplineT _iopentracespline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IOpenTraceSpline,
			Value = _iopentracespline
		};
	}

	public ICloseTraceSplineT AsICloseTraceSpline()
	{
		return As<ICloseTraceSplineT>();
	}

	public static IActionParams_Union_0Union FromICloseTraceSpline(ICloseTraceSplineT _iclosetracespline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICloseTraceSpline,
			Value = _iclosetracespline
		};
	}

	public ITraceSplineT AsITraceSpline()
	{
		return As<ITraceSplineT>();
	}

	public static IActionParams_Union_0Union FromITraceSpline(ITraceSplineT _itracespline)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITraceSpline,
			Value = _itracespline
		};
	}

	public IEnableAIT AsIEnableAI()
	{
		return As<IEnableAIT>();
	}

	public static IActionParams_Union_0Union FromIEnableAI(IEnableAIT _ienableai)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEnableAI,
			Value = _ienableai
		};
	}

	public IRunActionsT AsIRunActions()
	{
		return As<IRunActionsT>();
	}

	public static IActionParams_Union_0Union FromIRunActions(IRunActionsT _irunactions)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRunActions,
			Value = _irunactions
		};
	}

	public ICommonTipT AsICommonTip()
	{
		return As<ICommonTipT>();
	}

	public static IActionParams_Union_0Union FromICommonTip(ICommonTipT _icommontip)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICommonTip,
			Value = _icommontip
		};
	}

	public ICommonTip2T AsICommonTip2()
	{
		return As<ICommonTip2T>();
	}

	public static IActionParams_Union_0Union FromICommonTip2(ICommonTip2T _icommontip2)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICommonTip2,
			Value = _icommontip2
		};
	}

	public IEndCommonTipT AsIEndCommonTip()
	{
		return As<IEndCommonTipT>();
	}

	public static IActionParams_Union_0Union FromIEndCommonTip(IEndCommonTipT _iendcommontip)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEndCommonTip,
			Value = _iendcommontip
		};
	}

	public IEnableNearbyTrackingT AsIEnableNearbyTracking()
	{
		return As<IEnableNearbyTrackingT>();
	}

	public static IActionParams_Union_0Union FromIEnableNearbyTracking(IEnableNearbyTrackingT _ienablenearbytracking)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEnableNearbyTracking,
			Value = _ienablenearbytracking
		};
	}

	public ISendAiEventT AsISendAiEvent()
	{
		return As<ISendAiEventT>();
	}

	public static IActionParams_Union_0Union FromISendAiEvent(ISendAiEventT _isendaievent)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISendAiEvent,
			Value = _isendaievent
		};
	}

	public IEnableLevelPlayT AsIEnableLevelPlay()
	{
		return As<IEnableLevelPlayT>();
	}

	public static IActionParams_Union_0Union FromIEnableLevelPlay(IEnableLevelPlayT _ienablelevelplay)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEnableLevelPlay,
			Value = _ienablelevelplay
		};
	}

	public IServerForceEnableLevelPlayT AsIServerForceEnableLevelPlay()
	{
		return As<IServerForceEnableLevelPlayT>();
	}

	public static IActionParams_Union_0Union FromIServerForceEnableLevelPlay(IServerForceEnableLevelPlayT _iserverforceenablelevelplay)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IServerForceEnableLevelPlay,
			Value = _iserverforceenablelevelplay
		};
	}

	public ITeleportDungeonPosT AsITeleportDungeonPos()
	{
		return As<ITeleportDungeonPosT>();
	}

	public static IActionParams_Union_0Union FromITeleportDungeonPos(ITeleportDungeonPosT _iteleportdungeonpos)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITeleportDungeonPos,
			Value = _iteleportdungeonpos
		};
	}

	public IFadeInScreenT AsIFadeInScreen()
	{
		return As<IFadeInScreenT>();
	}

	public static IActionParams_Union_0Union FromIFadeInScreen(IFadeInScreenT _ifadeinscreen)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFadeInScreen,
			Value = _ifadeinscreen
		};
	}

	public IFadeOutScreenT AsIFadeOutScreen()
	{
		return As<IFadeOutScreenT>();
	}

	public static IActionParams_Union_0Union FromIFadeOutScreen(IFadeOutScreenT _ifadeoutscreen)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IFadeOutScreen,
			Value = _ifadeoutscreen
		};
	}

	public IStartFlowTemplateT AsIStartFlowTemplate()
	{
		return As<IStartFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromIStartFlowTemplate(IStartFlowTemplateT _istartflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IStartFlowTemplate,
			Value = _istartflowtemplate
		};
	}

	public IEndFlowTemplateT AsIEndFlowTemplate()
	{
		return As<IEndFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromIEndFlowTemplate(IEndFlowTemplateT _iendflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEndFlowTemplate,
			Value = _iendflowtemplate
		};
	}

	public ICloseFlowTemplateT AsICloseFlowTemplate()
	{
		return As<ICloseFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromICloseFlowTemplate(ICloseFlowTemplateT _icloseflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ICloseFlowTemplate,
			Value = _icloseflowtemplate
		};
	}

	public IChangeFlowTemplateT AsIChangeFlowTemplate()
	{
		return As<IChangeFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromIChangeFlowTemplate(IChangeFlowTemplateT _ichangeflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeFlowTemplate,
			Value = _ichangeflowtemplate
		};
	}

	public IBeginFlowTemplateT AsIBeginFlowTemplate()
	{
		return As<IBeginFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromIBeginFlowTemplate(IBeginFlowTemplateT _ibeginflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IBeginFlowTemplate,
			Value = _ibeginflowtemplate
		};
	}

	public ISetFlowTemplateT AsISetFlowTemplate()
	{
		return As<ISetFlowTemplateT>();
	}

	public static IActionParams_Union_0Union FromISetFlowTemplate(ISetFlowTemplateT _isetflowtemplate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetFlowTemplate,
			Value = _isetflowtemplate
		};
	}

	public IHideTargetRangeT AsIHideTargetRange()
	{
		return As<IHideTargetRangeT>();
	}

	public static IActionParams_Union_0Union FromIHideTargetRange(IHideTargetRangeT _ihidetargetrange)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IHideTargetRange,
			Value = _ihidetargetrange
		};
	}

	public IShowTargetRangeT AsIShowTargetRange()
	{
		return As<IShowTargetRangeT>();
	}

	public static IActionParams_Union_0Union FromIShowTargetRange(IShowTargetRangeT _ishowtargetrange)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowTargetRange,
			Value = _ishowtargetrange
		};
	}

	public IHideSpecificEntitiesT AsIHideSpecificEntities()
	{
		return As<IHideSpecificEntitiesT>();
	}

	public static IActionParams_Union_0Union FromIHideSpecificEntities(IHideSpecificEntitiesT _ihidespecificentities)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IHideSpecificEntities,
			Value = _ihidespecificentities
		};
	}

	public IShowSpecificEntitiesT AsIShowSpecificEntities()
	{
		return As<IShowSpecificEntitiesT>();
	}

	public static IActionParams_Union_0Union FromIShowSpecificEntities(IShowSpecificEntitiesT _ishowspecificentities)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowSpecificEntities,
			Value = _ishowspecificentities
		};
	}

	public IHideGroupT AsIHideGroup()
	{
		return As<IHideGroupT>();
	}

	public static IActionParams_Union_0Union FromIHideGroup(IHideGroupT _ihidegroup)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IHideGroup,
			Value = _ihidegroup
		};
	}

	public IShowHidedGroupT AsIShowHidedGroup()
	{
		return As<IShowHidedGroupT>();
	}

	public static IActionParams_Union_0Union FromIShowHidedGroup(IShowHidedGroupT _ishowhidedgroup)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowHidedGroup,
			Value = _ishowhidedgroup
		};
	}

	public ISetSubScreenModeT AsISetSubScreenMode()
	{
		return As<ISetSubScreenModeT>();
	}

	public static IActionParams_Union_0Union FromISetSubScreenMode(ISetSubScreenModeT _isetsubscreenmode)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetSubScreenMode,
			Value = _isetsubscreenmode
		};
	}

	public IToggleDragActorPlayT AsIToggleDragActorPlay()
	{
		return As<IToggleDragActorPlayT>();
	}

	public static IActionParams_Union_0Union FromIToggleDragActorPlay(IToggleDragActorPlayT _itoggledragactorplay)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IToggleDragActorPlay,
			Value = _itoggledragactorplay
		};
	}

	public IDarkTideExecutePoisonCircleT AsIDarkTideExecutePoisonCircle()
	{
		return As<IDarkTideExecutePoisonCircleT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideExecutePoisonCircle(IDarkTideExecutePoisonCircleT _idarktideexecutepoisoncircle)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideExecutePoisonCircle,
			Value = _idarktideexecutepoisoncircle
		};
	}

	public IDarkTideSetMapMarkStateT AsIDarkTideSetMapMarkState()
	{
		return As<IDarkTideSetMapMarkStateT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideSetMapMarkState(IDarkTideSetMapMarkStateT _idarktidesetmapmarkstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideSetMapMarkState,
			Value = _idarktidesetmapmarkstate
		};
	}

	public IDarkTideSwitchStageT AsIDarkTideSwitchStage()
	{
		return As<IDarkTideSwitchStageT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideSwitchStage(IDarkTideSwitchStageT _idarktideswitchstage)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideSwitchStage,
			Value = _idarktideswitchstage
		};
	}

	public IDarkTideInteractPickUpT AsIDarkTideInteractPickUp()
	{
		return As<IDarkTideInteractPickUpT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideInteractPickUp(IDarkTideInteractPickUpT _idarktideinteractpickup)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideInteractPickUp,
			Value = _idarktideinteractpickup
		};
	}

	public IDarkTideRecoverHpPotionT AsIDarkTideRecoverHpPotion()
	{
		return As<IDarkTideRecoverHpPotionT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideRecoverHpPotion(IDarkTideRecoverHpPotionT _idarktiderecoverhppotion)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideRecoverHpPotion,
			Value = _idarktiderecoverhppotion
		};
	}

	public IDarkTideRaiseHpPotionLimitT AsIDarkTideRaiseHpPotionLimit()
	{
		return As<IDarkTideRaiseHpPotionLimitT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideRaiseHpPotionLimit(IDarkTideRaiseHpPotionLimitT _idarktideraisehppotionlimit)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideRaiseHpPotionLimit,
			Value = _idarktideraisehppotionlimit
		};
	}

	public IDarkTideRefreshBuffT AsIDarkTideRefreshBuff()
	{
		return As<IDarkTideRefreshBuffT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideRefreshBuff(IDarkTideRefreshBuffT _idarktiderefreshbuff)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideRefreshBuff,
			Value = _idarktiderefreshbuff
		};
	}

	public IDarkTideApplyRewardEffectT AsIDarkTideApplyRewardEffect()
	{
		return As<IDarkTideApplyRewardEffectT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideApplyRewardEffect(IDarkTideApplyRewardEffectT _idarktideapplyrewardeffect)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideApplyRewardEffect,
			Value = _idarktideapplyrewardeffect
		};
	}

	public IDarkTideReceiveChestRewardT AsIDarkTideReceiveChestReward()
	{
		return As<IDarkTideReceiveChestRewardT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideReceiveChestReward(IDarkTideReceiveChestRewardT _idarktidereceivechestreward)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideReceiveChestReward,
			Value = _idarktidereceivechestreward
		};
	}

	public IDarkTideCreateDropBoxT AsIDarkTideCreateDropBox()
	{
		return As<IDarkTideCreateDropBoxT>();
	}

	public static IActionParams_Union_0Union FromIDarkTideCreateDropBox(IDarkTideCreateDropBoxT _idarktidecreatedropbox)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDarkTideCreateDropBox,
			Value = _idarktidecreatedropbox
		};
	}

	public IManualOccupationsT AsIManualOccupations()
	{
		return As<IManualOccupationsT>();
	}

	public static IActionParams_Union_0Union FromIManualOccupations(IManualOccupationsT _imanualoccupations)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IManualOccupations,
			Value = _imanualoccupations
		};
	}

	public IForceOccupationsT AsIForceOccupations()
	{
		return As<IForceOccupationsT>();
	}

	public static IActionParams_Union_0Union FromIForceOccupations(IForceOccupationsT _iforceoccupations)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IForceOccupations,
			Value = _iforceoccupations
		};
	}

	public IChangeFightTeamT AsIChangeFightTeam()
	{
		return As<IChangeFightTeamT>();
	}

	public static IActionParams_Union_0Union FromIChangeFightTeam(IChangeFightTeamT _ichangefightteam)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeFightTeam,
			Value = _ichangefightteam
		};
	}

	public IActiveRangeT AsIActiveRange()
	{
		return As<IActiveRangeT>();
	}

	public static IActionParams_Union_0Union FromIActiveRange(IActiveRangeT _iactiverange)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IActiveRange,
			Value = _iactiverange
		};
	}

	public IAddTrialCharacterT AsIAddTrialCharacter()
	{
		return As<IAddTrialCharacterT>();
	}

	public static IActionParams_Union_0Union FromIAddTrialCharacter(IAddTrialCharacterT _iaddtrialcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddTrialCharacter,
			Value = _iaddtrialcharacter
		};
	}

	public IUpdateTrialCharacterT AsIUpdateTrialCharacter()
	{
		return As<IUpdateTrialCharacterT>();
	}

	public static IActionParams_Union_0Union FromIUpdateTrialCharacter(IUpdateTrialCharacterT _iupdatetrialcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUpdateTrialCharacter,
			Value = _iupdatetrialcharacter
		};
	}

	public IRestoreTrialCharacterT AsIRestoreTrialCharacter()
	{
		return As<IRestoreTrialCharacterT>();
	}

	public static IActionParams_Union_0Union FromIRestoreTrialCharacter(IRestoreTrialCharacterT _irestoretrialcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRestoreTrialCharacter,
			Value = _irestoretrialcharacter
		};
	}

	public IRemoveTrialCharacterT AsIRemoveTrialCharacter()
	{
		return As<IRemoveTrialCharacterT>();
	}

	public static IActionParams_Union_0Union FromIRemoveTrialCharacter(IRemoveTrialCharacterT _iremovetrialcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveTrialCharacter,
			Value = _iremovetrialcharacter
		};
	}

	public IAddGuestCharacterT AsIAddGuestCharacter()
	{
		return As<IAddGuestCharacterT>();
	}

	public static IActionParams_Union_0Union FromIAddGuestCharacter(IAddGuestCharacterT _iaddguestcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IAddGuestCharacter,
			Value = _iaddguestcharacter
		};
	}

	public IRemoveGuestCharacterT AsIRemoveGuestCharacter()
	{
		return As<IRemoveGuestCharacterT>();
	}

	public static IActionParams_Union_0Union FromIRemoveGuestCharacter(IRemoveGuestCharacterT _iremoveguestcharacter)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRemoveGuestCharacter,
			Value = _iremoveguestcharacter
		};
	}

	public IDestroyQuestT AsIDestroyQuest()
	{
		return As<IDestroyQuestT>();
	}

	public static IActionParams_Union_0Union FromIDestroyQuest(IDestroyQuestT _idestroyquest)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IDestroyQuest,
			Value = _idestroyquest
		};
	}

	public ISetCameraAnimT AsISetCameraAnim()
	{
		return As<ISetCameraAnimT>();
	}

	public static IActionParams_Union_0Union FromISetCameraAnim(ISetCameraAnimT _isetcameraanim)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetCameraAnim,
			Value = _isetcameraanim
		};
	}

	public IChangeTimerT AsIChangeTimer()
	{
		return As<IChangeTimerT>();
	}

	public static IActionParams_Union_0Union FromIChangeTimer(IChangeTimerT _ichangetimer)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeTimer,
			Value = _ichangetimer
		};
	}

	public IToggleTimerPauseStateT AsIToggleTimerPauseState()
	{
		return As<IToggleTimerPauseStateT>();
	}

	public static IActionParams_Union_0Union FromIToggleTimerPauseState(IToggleTimerPauseStateT _itoggletimerpausestate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IToggleTimerPauseState,
			Value = _itoggletimerpausestate
		};
	}

	public IRotatorEntityT AsIRotatorEntity()
	{
		return As<IRotatorEntityT>();
	}

	public static IActionParams_Union_0Union FromIRotatorEntity(IRotatorEntityT _irotatorentity)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRotatorEntity,
			Value = _irotatorentity
		};
	}

	public IUnLimitPlayerOperationT AsIUnLimitPlayerOperation()
	{
		return As<IUnLimitPlayerOperationT>();
	}

	public static IActionParams_Union_0Union FromIUnLimitPlayerOperation(IUnLimitPlayerOperationT _iunlimitplayeroperation)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IUnLimitPlayerOperation,
			Value = _iunlimitplayeroperation
		};
	}

	public ILimitPlayerOperationT AsILimitPlayerOperation()
	{
		return As<ILimitPlayerOperationT>();
	}

	public static IActionParams_Union_0Union FromILimitPlayerOperation(ILimitPlayerOperationT _ilimitplayeroperation)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ILimitPlayerOperation,
			Value = _ilimitplayeroperation
		};
	}

	public IEnableSystemT AsIEnableSystem()
	{
		return As<IEnableSystemT>();
	}

	public static IActionParams_Union_0Union FromIEnableSystem(IEnableSystemT _ienablesystem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IEnableSystem,
			Value = _ienablesystem
		};
	}

	public ILeisureInteractT AsILeisureInteract()
	{
		return As<ILeisureInteractT>();
	}

	public static IActionParams_Union_0Union FromILeisureInteract(ILeisureInteractT _ileisureinteract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ILeisureInteract,
			Value = _ileisureinteract
		};
	}

	public INpcLeisureInteractT AsINpcLeisureInteract()
	{
		return As<INpcLeisureInteractT>();
	}

	public static IActionParams_Union_0Union FromINpcLeisureInteract(INpcLeisureInteractT _inpcleisureinteract)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.INpcLeisureInteract,
			Value = _inpcleisureinteract
		};
	}

	public IPostAkEventT AsIPostAkEvent()
	{
		return As<IPostAkEventT>();
	}

	public static IActionParams_Union_0Union FromIPostAkEvent(IPostAkEventT _ipostakevent)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPostAkEvent,
			Value = _ipostakevent
		};
	}

	public IMoveSceneItemT AsIMoveSceneItem()
	{
		return As<IMoveSceneItemT>();
	}

	public static IActionParams_Union_0Union FromIMoveSceneItem(IMoveSceneItemT _imovesceneitem)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IMoveSceneItem,
			Value = _imovesceneitem
		};
	}

	public IStopSceneItemMoveT AsIStopSceneItemMove()
	{
		return As<IStopSceneItemMoveT>();
	}

	public static IActionParams_Union_0Union FromIStopSceneItemMove(IStopSceneItemMoveT _istopsceneitemmove)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IStopSceneItemMove,
			Value = _istopsceneitemmove
		};
	}

	public IChangeLiftTargetT AsIChangeLiftTarget()
	{
		return As<IChangeLiftTargetT>();
	}

	public static IActionParams_Union_0Union FromIChangeLiftTarget(IChangeLiftTargetT _ichangelifttarget)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeLiftTarget,
			Value = _ichangelifttarget
		};
	}

	public IHideByRangeInFlowT AsIHideByRangeInFlow()
	{
		return As<IHideByRangeInFlowT>();
	}

	public static IActionParams_Union_0Union FromIHideByRangeInFlow(IHideByRangeInFlowT _ihidebyrangeinflow)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IHideByRangeInFlow,
			Value = _ihidebyrangeinflow
		};
	}

	public IShowAllHidedGroupInFlowT AsIShowAllHidedGroupInFlow()
	{
		return As<IShowAllHidedGroupInFlowT>();
	}

	public static IActionParams_Union_0Union FromIShowAllHidedGroupInFlow(IShowAllHidedGroupInFlowT _ishowallhidedgroupinflow)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IShowAllHidedGroupInFlow,
			Value = _ishowallhidedgroupinflow
		};
	}

	public IOpenSimpleGameplayT AsIOpenSimpleGameplay()
	{
		return As<IOpenSimpleGameplayT>();
	}

	public static IActionParams_Union_0Union FromIOpenSimpleGameplay(IOpenSimpleGameplayT _iopensimplegameplay)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IOpenSimpleGameplay,
			Value = _iopensimplegameplay
		};
	}

	public IToggleRideFlyingCarUiGameplayT AsIToggleRideFlyingCarUiGameplay()
	{
		return As<IToggleRideFlyingCarUiGameplayT>();
	}

	public static IActionParams_Union_0Union FromIToggleRideFlyingCarUiGameplay(IToggleRideFlyingCarUiGameplayT _itogglerideflyingcaruigameplay)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IToggleRideFlyingCarUiGameplay,
			Value = _itogglerideflyingcaruigameplay
		};
	}

	public IChangePhantomT AsIChangePhantom()
	{
		return As<IChangePhantomT>();
	}

	public static IActionParams_Union_0Union FromIChangePhantom(IChangePhantomT _ichangephantom)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangePhantom,
			Value = _ichangephantom
		};
	}

	public IRestorePhantomT AsIRestorePhantom()
	{
		return As<IRestorePhantomT>();
	}

	public static IActionParams_Union_0Union FromIRestorePhantom(IRestorePhantomT _irestorephantom)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IRestorePhantom,
			Value = _irestorephantom
		};
	}

	public ITakePlotPhotoT AsITakePlotPhoto()
	{
		return As<ITakePlotPhotoT>();
	}

	public static IActionParams_Union_0Union FromITakePlotPhoto(ITakePlotPhotoT _itakeplotphoto)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITakePlotPhoto,
			Value = _itakeplotphoto
		};
	}

	public IChangeActorTalkerT AsIChangeActorTalker()
	{
		return As<IChangeActorTalkerT>();
	}

	public static IActionParams_Union_0Union FromIChangeActorTalker(IChangeActorTalkerT _ichangeactortalker)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IChangeActorTalker,
			Value = _ichangeactortalker
		};
	}

	public ISwitchSubLevelsT AsISwitchSubLevels()
	{
		return As<ISwitchSubLevelsT>();
	}

	public static IActionParams_Union_0Union FromISwitchSubLevels(ISwitchSubLevelsT _iswitchsublevels)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISwitchSubLevels,
			Value = _iswitchsublevels
		};
	}

	public ISwitchSubLevelsDirectlyT AsISwitchSubLevelsDirectly()
	{
		return As<ISwitchSubLevelsDirectlyT>();
	}

	public static IActionParams_Union_0Union FromISwitchSubLevelsDirectly(ISwitchSubLevelsDirectlyT _iswitchsublevelsdirectly)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISwitchSubLevelsDirectly,
			Value = _iswitchsublevelsdirectly
		};
	}

	public IPreloadSubLevelsT AsIPreloadSubLevels()
	{
		return As<IPreloadSubLevelsT>();
	}

	public static IActionParams_Union_0Union FromIPreloadSubLevels(IPreloadSubLevelsT _ipreloadsublevels)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IPreloadSubLevels,
			Value = _ipreloadsublevels
		};
	}

	public ISwitchPermissionT AsISwitchPermission()
	{
		return As<ISwitchPermissionT>();
	}

	public static IActionParams_Union_0Union FromISwitchPermission(ISwitchPermissionT _iswitchpermission)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISwitchPermission,
			Value = _iswitchpermission
		};
	}

	public ISwitchDataLayersT AsISwitchDataLayers()
	{
		return As<ISwitchDataLayersT>();
	}

	public static IActionParams_Union_0Union FromISwitchDataLayers(ISwitchDataLayersT _iswitchdatalayers)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISwitchDataLayers,
			Value = _iswitchdatalayers
		};
	}

	public IActivateResetPointT AsIActivateResetPoint()
	{
		return As<IActivateResetPointT>();
	}

	public static IActionParams_Union_0Union FromIActivateResetPoint(IActivateResetPointT _iactivateresetpoint)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IActivateResetPoint,
			Value = _iactivateresetpoint
		};
	}

	public ITeleportToLatestResetPointT AsITeleportToLatestResetPoint()
	{
		return As<ITeleportToLatestResetPointT>();
	}

	public static IActionParams_Union_0Union FromITeleportToLatestResetPoint(ITeleportToLatestResetPointT _iteleporttolatestresetpoint)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ITeleportToLatestResetPoint,
			Value = _iteleporttolatestresetpoint
		};
	}

	public ISetWeatherT AsISetWeather()
	{
		return As<ISetWeatherT>();
	}

	public static IActionParams_Union_0Union FromISetWeather(ISetWeatherT _isetweather)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetWeather,
			Value = _isetweather
		};
	}

	public ISetTimeLockStateT AsISetTimeLockState()
	{
		return As<ISetTimeLockStateT>();
	}

	public static IActionParams_Union_0Union FromISetTimeLockState(ISetTimeLockStateT _isettimelockstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetTimeLockState,
			Value = _isettimelockstate
		};
	}

	public ISetWeatherLockStateT AsISetWeatherLockState()
	{
		return As<ISetWeatherLockStateT>();
	}

	public static IActionParams_Union_0Union FromISetWeatherLockState(ISetWeatherLockStateT _isetweatherlockstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.ISetWeatherLockState,
			Value = _isetweatherlockstate
		};
	}

	public IClientSetSeasonStateT AsIClientSetSeasonState()
	{
		return As<IClientSetSeasonStateT>();
	}

	public static IActionParams_Union_0Union FromIClientSetSeasonState(IClientSetSeasonStateT _iclientsetseasonstate)
	{
		return new IActionParams_Union_0Union
		{
			Type = IActionParams_Union_0.IClientSetSeasonState,
			Value = _iclientsetseasonstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActionParams_Union_0Union _o)
	{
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
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1008: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_103e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1050: Unknown result type (might be due to invalid IL or missing references)
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_1074: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1104: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Unknown result type (might be due to invalid IL or missing references)
		//IL_113a: Unknown result type (might be due to invalid IL or missing references)
		//IL_114c: Unknown result type (might be due to invalid IL or missing references)
		//IL_115e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Unknown result type (might be due to invalid IL or missing references)
		//IL_1182: Unknown result type (might be due to invalid IL or missing references)
		//IL_1194: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Unknown result type (might be due to invalid IL or missing references)
		//IL_1224: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1248: Unknown result type (might be due to invalid IL or missing references)
		//IL_125a: Unknown result type (might be due to invalid IL or missing references)
		//IL_126c: Unknown result type (might be due to invalid IL or missing references)
		//IL_127e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1290: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_1332: Unknown result type (might be due to invalid IL or missing references)
		//IL_1344: Unknown result type (might be due to invalid IL or missing references)
		//IL_1356: Unknown result type (might be due to invalid IL or missing references)
		//IL_1368: Unknown result type (might be due to invalid IL or missing references)
		//IL_137a: Unknown result type (might be due to invalid IL or missing references)
		//IL_138c: Unknown result type (might be due to invalid IL or missing references)
		//IL_139e: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_140a: Unknown result type (might be due to invalid IL or missing references)
		//IL_141c: Unknown result type (might be due to invalid IL or missing references)
		//IL_142e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1440: Unknown result type (might be due to invalid IL or missing references)
		//IL_1452: Unknown result type (might be due to invalid IL or missing references)
		//IL_1464: Unknown result type (might be due to invalid IL or missing references)
		//IL_1476: Unknown result type (might be due to invalid IL or missing references)
		//IL_1488: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_14be: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Unknown result type (might be due to invalid IL or missing references)
		//IL_1518: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Unknown result type (might be due to invalid IL or missing references)
		//IL_153c: Unknown result type (might be due to invalid IL or missing references)
		//IL_154e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1560: Unknown result type (might be due to invalid IL or missing references)
		//IL_1572: Unknown result type (might be due to invalid IL or missing references)
		//IL_1584: Unknown result type (might be due to invalid IL or missing references)
		//IL_1596: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15de: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActionParams_Union_0.IActionParams => IActionParams.Pack(builder, _o.AsIActionParams()).Value, 
			IActionParams_Union_0.IInvoke => IInvoke.Pack(builder, _o.AsIInvoke()).Value, 
			IActionParams_Union_0.IInteract => IInteract.Pack(builder, _o.AsIInteract()).Value, 
			IActionParams_Union_0.IFinishCondition => IFinishCondition.Pack(builder, _o.AsIFinishCondition()).Value, 
			IActionParams_Union_0.IGetRewardByInteract => IGetRewardByInteract.Pack(builder, _o.AsIGetRewardByInteract()).Value, 
			IActionParams_Union_0.IWaitUntilLevelSequenceReachMark => IWaitUntilLevelSequenceReachMark.Pack(builder, _o.AsIWaitUntilLevelSequenceReachMark()).Value, 
			IActionParams_Union_0.IClearEntityVisibleTag => IClearEntityVisibleTag.Pack(builder, _o.AsIClearEntityVisibleTag()).Value, 
			IActionParams_Union_0.ISetEntityPos => ISetEntityPos.Pack(builder, _o.AsISetEntityPos()).Value, 
			IActionParams_Union_0.IResetEntityPos => IResetEntityPos.Pack(builder, _o.AsIResetEntityPos()).Value, 
			IActionParams_Union_0.IServerSetPlayerPos => IServerSetPlayerPos.Pack(builder, _o.AsIServerSetPlayerPos()).Value, 
			IActionParams_Union_0.IFixTeleControllerPos => IFixTeleControllerPos.Pack(builder, _o.AsIFixTeleControllerPos()).Value, 
			IActionParams_Union_0.IFixTeleControllerResetPos => IFixTeleControllerResetPos.Pack(builder, _o.AsIFixTeleControllerResetPos()).Value, 
			IActionParams_Union_0.IFixFoundationRelation => IFixFoundationRelation.Pack(builder, _o.AsIFixFoundationRelation()).Value, 
			IActionParams_Union_0.ITraceCurrentQuest => ITraceCurrentQuest.Pack(builder, _o.AsITraceCurrentQuest()).Value, 
			IActionParams_Union_0.IFixShowTargetRange => IFixShowTargetRange.Pack(builder, _o.AsIFixShowTargetRange()).Value, 
			IActionParams_Union_0.IFixGetItem => IFixGetItem.Pack(builder, _o.AsIFixGetItem()).Value, 
			IActionParams_Union_0.ILog => ILog.Pack(builder, _o.AsILog()).Value, 
			IActionParams_Union_0.IShowMessage => IShowMessage.Pack(builder, _o.AsIShowMessage()).Value, 
			IActionParams_Union_0.IPrompt => IPrompt.Pack(builder, _o.AsIPrompt()).Value, 
			IActionParams_Union_0.ISendNpcMail => ISendNpcMail.Pack(builder, _o.AsISendNpcMail()).Value, 
			IActionParams_Union_0.IAdjustTodTime => IAdjustTodTime.Pack(builder, _o.AsIAdjustTodTime()).Value, 
			IActionParams_Union_0.ISetAreaTimeState => ISetAreaTimeState.Pack(builder, _o.AsISetAreaTimeState()).Value, 
			IActionParams_Union_0.ISetTimeScale => ISetTimeScale.Pack(builder, _o.AsISetTimeScale()).Value, 
			IActionParams_Union_0.IJumpTalk => IJumpTalk.Pack(builder, _o.AsIJumpTalk()).Value, 
			IActionParams_Union_0.ISetHeadIconVisible => ISetHeadIconVisible.Pack(builder, _o.AsISetHeadIconVisible()).Value, 
			IActionParams_Union_0.IPlayMontage => IPlayMontage.Pack(builder, _o.AsIPlayMontage()).Value, 
			IActionParams_Union_0.IAvgPlayRoleAction => IAvgPlayRoleAction.Pack(builder, _o.AsIAvgPlayRoleAction()).Value, 
			IActionParams_Union_0.IAvgMoveRole => IAvgMoveRole.Pack(builder, _o.AsIAvgMoveRole()).Value, 
			IActionParams_Union_0.IAvgFocusRole => IAvgFocusRole.Pack(builder, _o.AsIAvgFocusRole()).Value, 
			IActionParams_Union_0.IAvgShakeUi => IAvgShakeUi.Pack(builder, _o.AsIAvgShakeUi()).Value, 
			IActionParams_Union_0.IDestroyDynamicEntities => IDestroyDynamicEntities.Pack(builder, _o.AsIDestroyDynamicEntities()).Value, 
			IActionParams_Union_0.IActorLookAt => IActorLookAt.Pack(builder, _o.AsIActorLookAt()).Value, 
			IActionParams_Union_0.IActorTurnTo => IActorTurnTo.Pack(builder, _o.AsIActorTurnTo()).Value, 
			IActionParams_Union_0.IShowTalk => IShowTalk.Pack(builder, _o.AsIShowTalk()).Value, 
			IActionParams_Union_0.IFinishTalk => IFinishTalk.Pack(builder, _o.AsIFinishTalk()).Value, 
			IActionParams_Union_0.IShowCenterText => IShowCenterText.Pack(builder, _o.AsIShowCenterText()).Value, 
			IActionParams_Union_0.IFinishState => IFinishState.Pack(builder, _o.AsIFinishState()).Value, 
			IActionParams_Union_0.IChangeState => IChangeState.Pack(builder, _o.AsIChangeState()).Value, 
			IActionParams_Union_0.IChangeBehaviorState => IChangeBehaviorState.Pack(builder, _o.AsIChangeBehaviorState()).Value, 
			IActionParams_Union_0.ISetBehaviorIsPaused => ISetBehaviorIsPaused.Pack(builder, _o.AsISetBehaviorIsPaused()).Value, 
			IActionParams_Union_0.IChangeRandomState => IChangeRandomState.Pack(builder, _o.AsIChangeRandomState()).Value, 
			IActionParams_Union_0.IChangeActorState => IChangeActorState.Pack(builder, _o.AsIChangeActorState()).Value, 
			IActionParams_Union_0.IChangeOtherState => IChangeOtherState.Pack(builder, _o.AsIChangeOtherState()).Value, 
			IActionParams_Union_0.ISetCameraMode => ISetCameraMode.Pack(builder, _o.AsISetCameraMode()).Value, 
			IActionParams_Union_0.IModifySceneUiSubtitle => IModifySceneUiSubtitle.Pack(builder, _o.AsIModifySceneUiSubtitle()).Value, 
			IActionParams_Union_0.ISetPlotMode => ISetPlotMode.Pack(builder, _o.AsISetPlotMode()).Value, 
			IActionParams_Union_0.IPlaySequenceData => IPlaySequenceData.Pack(builder, _o.AsIPlaySequenceData()).Value, 
			IActionParams_Union_0.IPlayCustomSequence => IPlayCustomSequence.Pack(builder, _o.AsIPlayCustomSequence()).Value, 
			IActionParams_Union_0.IPlayMovie => IPlayMovie.Pack(builder, _o.AsIPlayMovie()).Value, 
			IActionParams_Union_0.IPlayEffect => IPlayEffect.Pack(builder, _o.AsIPlayEffect()).Value, 
			IActionParams_Union_0.IPlayEffect2 => IPlayEffect2.Pack(builder, _o.AsIPlayEffect2()).Value, 
			IActionParams_Union_0.IPlayCommonEffect => IPlayCommonEffect.Pack(builder, _o.AsIPlayCommonEffect()).Value, 
			IActionParams_Union_0.IPlayScreenEffect => IPlayScreenEffect.Pack(builder, _o.AsIPlayScreenEffect()).Value, 
			IActionParams_Union_0.ISwitchEffectState => ISwitchEffectState.Pack(builder, _o.AsISwitchEffectState()).Value, 
			IActionParams_Union_0.IPlayDissolveEffect => IPlayDissolveEffect.Pack(builder, _o.AsIPlayDissolveEffect()).Value, 
			IActionParams_Union_0.IPlayMpcEffect => IPlayMpcEffect.Pack(builder, _o.AsIPlayMpcEffect()).Value, 
			IActionParams_Union_0.IRemoveEffect => IRemoveEffect.Pack(builder, _o.AsIRemoveEffect()).Value, 
			IActionParams_Union_0.IWait => IWait.Pack(builder, _o.AsIWait()).Value, 
			IActionParams_Union_0.IMoveToPosA => IMoveToPosA.Pack(builder, _o.AsIMoveToPosA()).Value, 
			IActionParams_Union_0.ISetMoveSpeed => ISetMoveSpeed.Pack(builder, _o.AsISetMoveSpeed()).Value, 
			IActionParams_Union_0.ISetPosA => ISetPosA.Pack(builder, _o.AsISetPosA()).Value, 
			IActionParams_Union_0.IFaceToPos => IFaceToPos.Pack(builder, _o.AsIFaceToPos()).Value, 
			IActionParams_Union_0.ISpawnChild => ISpawnChild.Pack(builder, _o.AsISpawnChild()).Value, 
			IActionParams_Union_0.ISimpleMove => ISimpleMove.Pack(builder, _o.AsISimpleMove()).Value, 
			IActionParams_Union_0.ISetNumberVar => ISetNumberVar.Pack(builder, _o.AsISetNumberVar()).Value, 
			IActionParams_Union_0.ISyncVarToActorState => ISyncVarToActorState.Pack(builder, _o.AsISyncVarToActorState()).Value, 
			IActionParams_Union_0.IDoCalculate => IDoCalculate.Pack(builder, _o.AsIDoCalculate()).Value, 
			IActionParams_Union_0.ICallByCondition => ICallByCondition.Pack(builder, _o.AsICallByCondition()).Value, 
			IActionParams_Union_0.ICallFunction => ICallFunction.Pack(builder, _o.AsICallFunction()).Value, 
			IActionParams_Union_0.IAddFlowInteractOption => IAddFlowInteractOption.Pack(builder, _o.AsIAddFlowInteractOption()).Value, 
			IActionParams_Union_0.IRemoveFlowInteractOption => IRemoveFlowInteractOption.Pack(builder, _o.AsIRemoveFlowInteractOption()).Value, 
			IActionParams_Union_0.IChangeInteractOptionText => IChangeInteractOptionText.Pack(builder, _o.AsIChangeInteractOptionText()).Value, 
			IActionParams_Union_0.ISpawnEntity => ISpawnEntity.Pack(builder, _o.AsISpawnEntity()).Value, 
			IActionParams_Union_0.IDestroyAllChild => IDestroyAllChild.Pack(builder, _o.AsIDestroyAllChild()).Value, 
			IActionParams_Union_0.IDestroyEntity => IDestroyEntity.Pack(builder, _o.AsIDestroyEntity()).Value, 
			IActionParams_Union_0.IPlayFlow => IPlayFlow.Pack(builder, _o.AsIPlayFlow()).Value, 
			IActionParams_Union_0.IBubbleData => IBubbleData.Pack(builder, _o.AsIBubbleData()).Value, 
			IActionParams_Union_0.IPlayerLookAt => IPlayerLookAt.Pack(builder, _o.AsIPlayerLookAt()).Value, 
			IActionParams_Union_0.IEntityLookAt => IEntityLookAt.Pack(builder, _o.AsIEntityLookAt()).Value, 
			IActionParams_Union_0.ICharacterLookAt => ICharacterLookAt.Pack(builder, _o.AsICharacterLookAt()).Value, 
			IActionParams_Union_0.IPlayerLookTowards => IPlayerLookTowards.Pack(builder, _o.AsIPlayerLookTowards()).Value, 
			IActionParams_Union_0.IEntityTurnTo => IEntityTurnTo.Pack(builder, _o.AsIEntityTurnTo()).Value, 
			IActionParams_Union_0.ICameraLookAt => ICameraLookAt.Pack(builder, _o.AsICameraLookAt()).Value, 
			IActionParams_Union_0.IStopCameraLookAt => IStopCameraLookAt.Pack(builder, _o.AsIStopCameraLookAt()).Value, 
			IActionParams_Union_0.ISetVar => ISetVar.Pack(builder, _o.AsISetVar()).Value, 
			IActionParams_Union_0.ISetActorVar => ISetActorVar.Pack(builder, _o.AsISetActorVar()).Value, 
			IActionParams_Union_0.ICalculateVar => ICalculateVar.Pack(builder, _o.AsICalculateVar()).Value, 
			IActionParams_Union_0.IRandomVar => IRandomVar.Pack(builder, _o.AsIRandomVar()).Value, 
			IActionParams_Union_0.IGuideTrigger => IGuideTrigger.Pack(builder, _o.AsIGuideTrigger()).Value, 
			IActionParams_Union_0.ICompleteGuide => ICompleteGuide.Pack(builder, _o.AsICompleteGuide()).Value, 
			IActionParams_Union_0.IGetItem => IGetItem.Pack(builder, _o.AsIGetItem()).Value, 
			IActionParams_Union_0.IDestroyQuestItem => IDestroyQuestItem.Pack(builder, _o.AsIDestroyQuestItem()).Value, 
			IActionParams_Union_0.IAwakeEntity => IAwakeEntity.Pack(builder, _o.AsIAwakeEntity()).Value, 
			IActionParams_Union_0.ISetEntityVisible => ISetEntityVisible.Pack(builder, _o.AsISetEntityVisible()).Value, 
			IActionParams_Union_0.ISetEntityClientVisible => ISetEntityClientVisible.Pack(builder, _o.AsISetEntityClientVisible()).Value, 
			IActionParams_Union_0.ISetEntityClientVisibleSave => ISetEntityClientVisibleSave.Pack(builder, _o.AsISetEntityClientVisibleSave()).Value, 
			IActionParams_Union_0.ILockEntity => ILockEntity.Pack(builder, _o.AsILockEntity()).Value, 
			IActionParams_Union_0.IUnlockEntity => IUnlockEntity.Pack(builder, _o.AsIUnlockEntity()).Value, 
			IActionParams_Union_0.ICompleteChildQuest => ICompleteChildQuest.Pack(builder, _o.AsICompleteChildQuest()).Value, 
			IActionParams_Union_0.IAcceptCurrentQuest => IAcceptCurrentQuest.Pack(builder, _o.AsIAcceptCurrentQuest()).Value, 
			IActionParams_Union_0.IFinishDoInteract => IFinishDoInteract.Pack(builder, _o.AsIFinishDoInteract()).Value, 
			IActionParams_Union_0.IModifyEntityDecoration => IModifyEntityDecoration.Pack(builder, _o.AsIModifyEntityDecoration()).Value, 
			IActionParams_Union_0.IAddBuffToEntity => IAddBuffToEntity.Pack(builder, _o.AsIAddBuffToEntity()).Value, 
			IActionParams_Union_0.IAddBuffToPlayer => IAddBuffToPlayer.Pack(builder, _o.AsIAddBuffToPlayer()).Value, 
			IActionParams_Union_0.IAddBuffToFollowShooter => IAddBuffToFollowShooter.Pack(builder, _o.AsIAddBuffToFollowShooter()).Value, 
			IActionParams_Union_0.IOpenSystemBoard => IOpenSystemBoard.Pack(builder, _o.AsIOpenSystemBoard()).Value, 
			IActionParams_Union_0.IOpenSystemFunction => IOpenSystemFunction.Pack(builder, _o.AsIOpenSystemFunction()).Value, 
			IActionParams_Union_0.IChangeEntityState => IChangeEntityState.Pack(builder, _o.AsIChangeEntityState()).Value, 
			IActionParams_Union_0.IChangeEntityStateDirectly => IChangeEntityStateDirectly.Pack(builder, _o.AsIChangeEntityStateDirectly()).Value, 
			IActionParams_Union_0.IChangeEntityStateBatchDirectly => IChangeEntityStateBatchDirectly.Pack(builder, _o.AsIChangeEntityStateBatchDirectly()).Value, 
			IActionParams_Union_0.IChangeEntityStateLoop => IChangeEntityStateLoop.Pack(builder, _o.AsIChangeEntityStateLoop()).Value, 
			IActionParams_Union_0.IChangeNpcPerformState => IChangeNpcPerformState.Pack(builder, _o.AsIChangeNpcPerformState()).Value, 
			IActionParams_Union_0.ISetForceLock => ISetForceLock.Pack(builder, _o.AsISetForceLock()).Value, 
			IActionParams_Union_0.ISetAreaState => ISetAreaState.Pack(builder, _o.AsISetAreaState()).Value, 
			IActionParams_Union_0.ISetWuYinQuState => ISetWuYinQuState.Pack(builder, _o.AsISetWuYinQuState()).Value, 
			IActionParams_Union_0.IRemoveBuffFromEntity => IRemoveBuffFromEntity.Pack(builder, _o.AsIRemoveBuffFromEntity()).Value, 
			IActionParams_Union_0.IRemoveBuffFromPlayer => IRemoveBuffFromPlayer.Pack(builder, _o.AsIRemoveBuffFromPlayer()).Value, 
			IActionParams_Union_0.ICollect => ICollect.Pack(builder, _o.AsICollect()).Value, 
			IActionParams_Union_0.IDestroy => IDestroy.Pack(builder, _o.AsIDestroy()).Value, 
			IActionParams_Union_0.IDestroySelf => IDestroySelf.Pack(builder, _o.AsIDestroySelf()).Value, 
			IActionParams_Union_0.ISetPlayerMoveControl => ISetPlayerMoveControl.Pack(builder, _o.AsISetPlayerMoveControl()).Value, 
			IActionParams_Union_0.IUnlockTeleportTrigger => IUnlockTeleportTrigger.Pack(builder, _o.AsIUnlockTeleportTrigger()).Value, 
			IActionParams_Union_0.IChangeTeamPosition => IChangeTeamPosition.Pack(builder, _o.AsIChangeTeamPosition()).Value, 
			IActionParams_Union_0.IClientChangeTeamPosition => IClientChangeTeamPosition.Pack(builder, _o.AsIClientChangeTeamPosition()).Value, 
			IActionParams_Union_0.IClaimLevelPlayReward => IClaimLevelPlayReward.Pack(builder, _o.AsIClaimLevelPlayReward()).Value, 
			IActionParams_Union_0.IClaimDynamicEntityReward => IClaimDynamicEntityReward.Pack(builder, _o.AsIClaimDynamicEntityReward()).Value, 
			IActionParams_Union_0.IClearFishingCabinInSaleItems => IClearFishingCabinInSaleItems.Pack(builder, _o.AsIClearFishingCabinInSaleItems()).Value, 
			IActionParams_Union_0.IAcceptFishingEntrust => IAcceptFishingEntrust.Pack(builder, _o.AsIAcceptFishingEntrust()).Value, 
			IActionParams_Union_0.IDestroyFishingBoat => IDestroyFishingBoat.Pack(builder, _o.AsIDestroyFishingBoat()).Value, 
			IActionParams_Union_0.ITeleportDungeon => ITeleportDungeon.Pack(builder, _o.AsITeleportDungeon()).Value, 
			IActionParams_Union_0.IStopUiScreenEffect => IStopUiScreenEffect.Pack(builder, _o.AsIStopUiScreenEffect()).Value, 
			IActionParams_Union_0.IClaimDungeonReward => IClaimDungeonReward.Pack(builder, _o.AsIClaimDungeonReward()).Value, 
			IActionParams_Union_0.ISettlementDungeon => ISettlementDungeon.Pack(builder, _o.AsISettlementDungeon()).Value, 
			IActionParams_Union_0.IExitDungeon => IExitDungeon.Pack(builder, _o.AsIExitDungeon()).Value, 
			IActionParams_Union_0.IUnlockDungeonEntry => IUnlockDungeonEntry.Pack(builder, _o.AsIUnlockDungeonEntry()).Value, 
			IActionParams_Union_0.IFinishDungeon => IFinishDungeon.Pack(builder, _o.AsIFinishDungeon()).Value, 
			IActionParams_Union_0.ISetReviveRegion => ISetReviveRegion.Pack(builder, _o.AsISetReviveRegion()).Value, 
			IActionParams_Union_0.IPromptQuestChapterUI => IPromptQuestChapterUI.Pack(builder, _o.AsIPromptQuestChapterUI()).Value, 
			IActionParams_Union_0.IFireBullet => IFireBullet.Pack(builder, _o.AsIFireBullet()).Value, 
			IActionParams_Union_0.IFireBulletEffect => IFireBulletEffect.Pack(builder, _o.AsIFireBulletEffect()).Value, 
			IActionParams_Union_0.ISetAssistCharacterPos => ISetAssistCharacterPos.Pack(builder, _o.AsISetAssistCharacterPos()).Value, 
			IActionParams_Union_0.ISetPlayerPos => ISetPlayerPos.Pack(builder, _o.AsISetPlayerPos()).Value, 
			IActionParams_Union_0.IClientSetPlayerPos => IClientSetPlayerPos.Pack(builder, _o.AsIClientSetPlayerPos()).Value, 
			IActionParams_Union_0.IClientPreEnableSubLevels => IClientPreEnableSubLevels.Pack(builder, _o.AsIClientPreEnableSubLevels()).Value, 
			IActionParams_Union_0.IRogueGotoNextFloor => IRogueGotoNextFloor.Pack(builder, _o.AsIRogueGotoNextFloor()).Value, 
			IActionParams_Union_0.IRogueSelectRoom => IRogueSelectRoom.Pack(builder, _o.AsIRogueSelectRoom()).Value, 
			IActionParams_Union_0.IRogueActivatePortal => IRogueActivatePortal.Pack(builder, _o.AsIRogueActivatePortal()).Value, 
			IActionParams_Union_0.IRogueReceiveReward => IRogueReceiveReward.Pack(builder, _o.AsIRogueReceiveReward()).Value, 
			IActionParams_Union_0.IChangeSelfEntityState => IChangeSelfEntityState.Pack(builder, _o.AsIChangeSelfEntityState()).Value, 
			IActionParams_Union_0.IInterludeActions => IInterludeActions.Pack(builder, _o.AsIInterludeActions()).Value, 
			IActionParams_Union_0.IAddBuffToTriggeredEntity => IAddBuffToTriggeredEntity.Pack(builder, _o.AsIAddBuffToTriggeredEntity()).Value, 
			IActionParams_Union_0.IRemoveBuffToTriggeredEntity => IRemoveBuffToTriggeredEntity.Pack(builder, _o.AsIRemoveBuffToTriggeredEntity()).Value, 
			IActionParams_Union_0.IDetectTrigger => IDetectTrigger.Pack(builder, _o.AsIDetectTrigger()).Value, 
			IActionParams_Union_0.IItemFoundationMatch => IItemFoundationMatch.Pack(builder, _o.AsIItemFoundationMatch()).Value, 
			IActionParams_Union_0.ISetBattleState => ISetBattleState.Pack(builder, _o.AsISetBattleState()).Value, 
			IActionParams_Union_0.IExecBattleAction => IExecBattleAction.Pack(builder, _o.AsIExecBattleAction()).Value, 
			IActionParams_Union_0.IExecClientMonsterNpcInteract => IExecClientMonsterNpcInteract.Pack(builder, _o.AsIExecClientMonsterNpcInteract()).Value, 
			IActionParams_Union_0.IExecClientBattleAction => IExecClientBattleAction.Pack(builder, _o.AsIExecClientBattleAction()).Value, 
			IActionParams_Union_0.IWaitBattleCondition => IWaitBattleCondition.Pack(builder, _o.AsIWaitBattleCondition()).Value, 
			IActionParams_Union_0.IEnableHostility => IEnableHostility.Pack(builder, _o.AsIEnableHostility()).Value, 
			IActionParams_Union_0.IUnlockSystemItem => IUnlockSystemItem.Pack(builder, _o.AsIUnlockSystemItem()).Value, 
			IActionParams_Union_0.IClientUnlockAchievementSystemItem => IClientUnlockAchievementSystemItem.Pack(builder, _o.AsIClientUnlockAchievementSystemItem()).Value, 
			IActionParams_Union_0.IAddPlayBubble => IAddPlayBubble.Pack(builder, _o.AsIAddPlayBubble()).Value, 
			IActionParams_Union_0.IPlayBubble => IPlayBubble.Pack(builder, _o.AsIPlayBubble()).Value, 
			IActionParams_Union_0.IClearPlayBubble => IClearPlayBubble.Pack(builder, _o.AsIClearPlayBubble()).Value, 
			IActionParams_Union_0.IMoveWithSpline => IMoveWithSpline.Pack(builder, _o.AsIMoveWithSpline()).Value, 
			IActionParams_Union_0.INewMoveWithSpline => INewMoveWithSpline.Pack(builder, _o.AsINewMoveWithSpline()).Value, 
			IActionParams_Union_0.IStopNewMoveWithSpline => IStopNewMoveWithSpline.Pack(builder, _o.AsIStopNewMoveWithSpline()).Value, 
			IActionParams_Union_0.ICharacterMoveToPoint => ICharacterMoveToPoint.Pack(builder, _o.AsICharacterMoveToPoint()).Value, 
			IActionParams_Union_0.IPlayerMoveToPoint => IPlayerMoveToPoint.Pack(builder, _o.AsIPlayerMoveToPoint()).Value, 
			IActionParams_Union_0.INpcMoveToPoint => INpcMoveToPoint.Pack(builder, _o.AsINpcMoveToPoint()).Value, 
			IActionParams_Union_0.IAssistCharacterMoveToPoint2 => IAssistCharacterMoveToPoint2.Pack(builder, _o.AsIAssistCharacterMoveToPoint2()).Value, 
			IActionParams_Union_0.IToggleScanSplineEffect => IToggleScanSplineEffect.Pack(builder, _o.AsIToggleScanSplineEffect()).Value, 
			IActionParams_Union_0.IOpenTraceSpline => IOpenTraceSpline.Pack(builder, _o.AsIOpenTraceSpline()).Value, 
			IActionParams_Union_0.ICloseTraceSpline => ICloseTraceSpline.Pack(builder, _o.AsICloseTraceSpline()).Value, 
			IActionParams_Union_0.ITraceSpline => ITraceSpline.Pack(builder, _o.AsITraceSpline()).Value, 
			IActionParams_Union_0.IEnableAI => IEnableAI.Pack(builder, _o.AsIEnableAI()).Value, 
			IActionParams_Union_0.IRunActions => IRunActions.Pack(builder, _o.AsIRunActions()).Value, 
			IActionParams_Union_0.ICommonTip => ICommonTip.Pack(builder, _o.AsICommonTip()).Value, 
			IActionParams_Union_0.ICommonTip2 => ICommonTip2.Pack(builder, _o.AsICommonTip2()).Value, 
			IActionParams_Union_0.IEndCommonTip => IEndCommonTip.Pack(builder, _o.AsIEndCommonTip()).Value, 
			IActionParams_Union_0.IEnableNearbyTracking => IEnableNearbyTracking.Pack(builder, _o.AsIEnableNearbyTracking()).Value, 
			IActionParams_Union_0.ISendAiEvent => ISendAiEvent.Pack(builder, _o.AsISendAiEvent()).Value, 
			IActionParams_Union_0.IEnableLevelPlay => IEnableLevelPlay.Pack(builder, _o.AsIEnableLevelPlay()).Value, 
			IActionParams_Union_0.IServerForceEnableLevelPlay => IServerForceEnableLevelPlay.Pack(builder, _o.AsIServerForceEnableLevelPlay()).Value, 
			IActionParams_Union_0.ITeleportDungeonPos => ITeleportDungeonPos.Pack(builder, _o.AsITeleportDungeonPos()).Value, 
			IActionParams_Union_0.IFadeInScreen => IFadeInScreen.Pack(builder, _o.AsIFadeInScreen()).Value, 
			IActionParams_Union_0.IFadeOutScreen => IFadeOutScreen.Pack(builder, _o.AsIFadeOutScreen()).Value, 
			IActionParams_Union_0.IStartFlowTemplate => IStartFlowTemplate.Pack(builder, _o.AsIStartFlowTemplate()).Value, 
			IActionParams_Union_0.IEndFlowTemplate => IEndFlowTemplate.Pack(builder, _o.AsIEndFlowTemplate()).Value, 
			IActionParams_Union_0.ICloseFlowTemplate => ICloseFlowTemplate.Pack(builder, _o.AsICloseFlowTemplate()).Value, 
			IActionParams_Union_0.IChangeFlowTemplate => IChangeFlowTemplate.Pack(builder, _o.AsIChangeFlowTemplate()).Value, 
			IActionParams_Union_0.IBeginFlowTemplate => IBeginFlowTemplate.Pack(builder, _o.AsIBeginFlowTemplate()).Value, 
			IActionParams_Union_0.ISetFlowTemplate => ISetFlowTemplate.Pack(builder, _o.AsISetFlowTemplate()).Value, 
			IActionParams_Union_0.IHideTargetRange => IHideTargetRange.Pack(builder, _o.AsIHideTargetRange()).Value, 
			IActionParams_Union_0.IShowTargetRange => IShowTargetRange.Pack(builder, _o.AsIShowTargetRange()).Value, 
			IActionParams_Union_0.IHideSpecificEntities => IHideSpecificEntities.Pack(builder, _o.AsIHideSpecificEntities()).Value, 
			IActionParams_Union_0.IShowSpecificEntities => IShowSpecificEntities.Pack(builder, _o.AsIShowSpecificEntities()).Value, 
			IActionParams_Union_0.IHideGroup => IHideGroup.Pack(builder, _o.AsIHideGroup()).Value, 
			IActionParams_Union_0.IShowHidedGroup => IShowHidedGroup.Pack(builder, _o.AsIShowHidedGroup()).Value, 
			IActionParams_Union_0.ISetSubScreenMode => ISetSubScreenMode.Pack(builder, _o.AsISetSubScreenMode()).Value, 
			IActionParams_Union_0.IToggleDragActorPlay => IToggleDragActorPlay.Pack(builder, _o.AsIToggleDragActorPlay()).Value, 
			IActionParams_Union_0.IDarkTideExecutePoisonCircle => IDarkTideExecutePoisonCircle.Pack(builder, _o.AsIDarkTideExecutePoisonCircle()).Value, 
			IActionParams_Union_0.IDarkTideSetMapMarkState => IDarkTideSetMapMarkState.Pack(builder, _o.AsIDarkTideSetMapMarkState()).Value, 
			IActionParams_Union_0.IDarkTideSwitchStage => IDarkTideSwitchStage.Pack(builder, _o.AsIDarkTideSwitchStage()).Value, 
			IActionParams_Union_0.IDarkTideInteractPickUp => IDarkTideInteractPickUp.Pack(builder, _o.AsIDarkTideInteractPickUp()).Value, 
			IActionParams_Union_0.IDarkTideRecoverHpPotion => IDarkTideRecoverHpPotion.Pack(builder, _o.AsIDarkTideRecoverHpPotion()).Value, 
			IActionParams_Union_0.IDarkTideRaiseHpPotionLimit => IDarkTideRaiseHpPotionLimit.Pack(builder, _o.AsIDarkTideRaiseHpPotionLimit()).Value, 
			IActionParams_Union_0.IDarkTideRefreshBuff => IDarkTideRefreshBuff.Pack(builder, _o.AsIDarkTideRefreshBuff()).Value, 
			IActionParams_Union_0.IDarkTideApplyRewardEffect => IDarkTideApplyRewardEffect.Pack(builder, _o.AsIDarkTideApplyRewardEffect()).Value, 
			IActionParams_Union_0.IDarkTideReceiveChestReward => IDarkTideReceiveChestReward.Pack(builder, _o.AsIDarkTideReceiveChestReward()).Value, 
			IActionParams_Union_0.IDarkTideCreateDropBox => IDarkTideCreateDropBox.Pack(builder, _o.AsIDarkTideCreateDropBox()).Value, 
			IActionParams_Union_0.IManualOccupations => IManualOccupations.Pack(builder, _o.AsIManualOccupations()).Value, 
			IActionParams_Union_0.IForceOccupations => IForceOccupations.Pack(builder, _o.AsIForceOccupations()).Value, 
			IActionParams_Union_0.IChangeFightTeam => IChangeFightTeam.Pack(builder, _o.AsIChangeFightTeam()).Value, 
			IActionParams_Union_0.IActiveRange => IActiveRange.Pack(builder, _o.AsIActiveRange()).Value, 
			IActionParams_Union_0.IAddTrialCharacter => IAddTrialCharacter.Pack(builder, _o.AsIAddTrialCharacter()).Value, 
			IActionParams_Union_0.IUpdateTrialCharacter => IUpdateTrialCharacter.Pack(builder, _o.AsIUpdateTrialCharacter()).Value, 
			IActionParams_Union_0.IRestoreTrialCharacter => IRestoreTrialCharacter.Pack(builder, _o.AsIRestoreTrialCharacter()).Value, 
			IActionParams_Union_0.IRemoveTrialCharacter => IRemoveTrialCharacter.Pack(builder, _o.AsIRemoveTrialCharacter()).Value, 
			IActionParams_Union_0.IAddGuestCharacter => IAddGuestCharacter.Pack(builder, _o.AsIAddGuestCharacter()).Value, 
			IActionParams_Union_0.IRemoveGuestCharacter => IRemoveGuestCharacter.Pack(builder, _o.AsIRemoveGuestCharacter()).Value, 
			IActionParams_Union_0.IDestroyQuest => IDestroyQuest.Pack(builder, _o.AsIDestroyQuest()).Value, 
			IActionParams_Union_0.ISetCameraAnim => ISetCameraAnim.Pack(builder, _o.AsISetCameraAnim()).Value, 
			IActionParams_Union_0.IChangeTimer => IChangeTimer.Pack(builder, _o.AsIChangeTimer()).Value, 
			IActionParams_Union_0.IToggleTimerPauseState => IToggleTimerPauseState.Pack(builder, _o.AsIToggleTimerPauseState()).Value, 
			IActionParams_Union_0.IRotatorEntity => IRotatorEntity.Pack(builder, _o.AsIRotatorEntity()).Value, 
			IActionParams_Union_0.IUnLimitPlayerOperation => IUnLimitPlayerOperation.Pack(builder, _o.AsIUnLimitPlayerOperation()).Value, 
			IActionParams_Union_0.ILimitPlayerOperation => ILimitPlayerOperation.Pack(builder, _o.AsILimitPlayerOperation()).Value, 
			IActionParams_Union_0.IEnableSystem => IEnableSystem.Pack(builder, _o.AsIEnableSystem()).Value, 
			IActionParams_Union_0.ILeisureInteract => ILeisureInteract.Pack(builder, _o.AsILeisureInteract()).Value, 
			IActionParams_Union_0.INpcLeisureInteract => INpcLeisureInteract.Pack(builder, _o.AsINpcLeisureInteract()).Value, 
			IActionParams_Union_0.IPostAkEvent => IPostAkEvent.Pack(builder, _o.AsIPostAkEvent()).Value, 
			IActionParams_Union_0.IMoveSceneItem => IMoveSceneItem.Pack(builder, _o.AsIMoveSceneItem()).Value, 
			IActionParams_Union_0.IStopSceneItemMove => IStopSceneItemMove.Pack(builder, _o.AsIStopSceneItemMove()).Value, 
			IActionParams_Union_0.IChangeLiftTarget => IChangeLiftTarget.Pack(builder, _o.AsIChangeLiftTarget()).Value, 
			IActionParams_Union_0.IHideByRangeInFlow => IHideByRangeInFlow.Pack(builder, _o.AsIHideByRangeInFlow()).Value, 
			IActionParams_Union_0.IShowAllHidedGroupInFlow => IShowAllHidedGroupInFlow.Pack(builder, _o.AsIShowAllHidedGroupInFlow()).Value, 
			IActionParams_Union_0.IOpenSimpleGameplay => IOpenSimpleGameplay.Pack(builder, _o.AsIOpenSimpleGameplay()).Value, 
			IActionParams_Union_0.IToggleRideFlyingCarUiGameplay => IToggleRideFlyingCarUiGameplay.Pack(builder, _o.AsIToggleRideFlyingCarUiGameplay()).Value, 
			IActionParams_Union_0.IChangePhantom => IChangePhantom.Pack(builder, _o.AsIChangePhantom()).Value, 
			IActionParams_Union_0.IRestorePhantom => IRestorePhantom.Pack(builder, _o.AsIRestorePhantom()).Value, 
			IActionParams_Union_0.ITakePlotPhoto => ITakePlotPhoto.Pack(builder, _o.AsITakePlotPhoto()).Value, 
			IActionParams_Union_0.IChangeActorTalker => IChangeActorTalker.Pack(builder, _o.AsIChangeActorTalker()).Value, 
			IActionParams_Union_0.ISwitchSubLevels => ISwitchSubLevels.Pack(builder, _o.AsISwitchSubLevels()).Value, 
			IActionParams_Union_0.ISwitchSubLevelsDirectly => ISwitchSubLevelsDirectly.Pack(builder, _o.AsISwitchSubLevelsDirectly()).Value, 
			IActionParams_Union_0.IPreloadSubLevels => IPreloadSubLevels.Pack(builder, _o.AsIPreloadSubLevels()).Value, 
			IActionParams_Union_0.ISwitchPermission => ISwitchPermission.Pack(builder, _o.AsISwitchPermission()).Value, 
			IActionParams_Union_0.ISwitchDataLayers => ISwitchDataLayers.Pack(builder, _o.AsISwitchDataLayers()).Value, 
			IActionParams_Union_0.IActivateResetPoint => IActivateResetPoint.Pack(builder, _o.AsIActivateResetPoint()).Value, 
			IActionParams_Union_0.ITeleportToLatestResetPoint => ITeleportToLatestResetPoint.Pack(builder, _o.AsITeleportToLatestResetPoint()).Value, 
			IActionParams_Union_0.ISetWeather => ISetWeather.Pack(builder, _o.AsISetWeather()).Value, 
			IActionParams_Union_0.ISetTimeLockState => ISetTimeLockState.Pack(builder, _o.AsISetTimeLockState()).Value, 
			IActionParams_Union_0.ISetWeatherLockState => ISetWeatherLockState.Pack(builder, _o.AsISetWeatherLockState()).Value, 
			IActionParams_Union_0.IClientSetSeasonState => IClientSetSeasonState.Pack(builder, _o.AsIClientSetSeasonState()).Value, 
			_ => 0, 
		};
	}
}
