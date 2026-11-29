using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionParams_Union : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public byte UnionIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActionParams_Union_0 Data0Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IActionParams_Union_0.NONE;
			}
			return (IActionParams_Union_0)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActionParams_Union_1 Data1Type
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return IActionParams_Union_1.NONE;
			}
			return (IActionParams_Union_1)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActionParams_Union GetRootAsIActionParams_Union(ByteBuffer _bb)
	{
		return GetRootAsIActionParams_Union(_bb, default);
	}

	public static IActionParams_Union GetRootAsIActionParams_Union(ByteBuffer _bb, IActionParams_Union obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionParams_Union __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Data0<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActionParams Data0AsIActionParams()
	{
		return this.Data0<IActionParams>().Value;
	}

	public IInvoke Data0AsIInvoke()
	{
		return this.Data0<IInvoke>().Value;
	}

	public IInteract Data0AsIInteract()
	{
		return this.Data0<IInteract>().Value;
	}

	public IFinishCondition Data0AsIFinishCondition()
	{
		return this.Data0<IFinishCondition>().Value;
	}

	public IGetRewardByInteract Data0AsIGetRewardByInteract()
	{
		return this.Data0<IGetRewardByInteract>().Value;
	}

	public IWaitUntilLevelSequenceReachMark Data0AsIWaitUntilLevelSequenceReachMark()
	{
		return this.Data0<IWaitUntilLevelSequenceReachMark>().Value;
	}

	public IClearEntityVisibleTag Data0AsIClearEntityVisibleTag()
	{
		return this.Data0<IClearEntityVisibleTag>().Value;
	}

	public ISetEntityPos Data0AsISetEntityPos()
	{
		return this.Data0<ISetEntityPos>().Value;
	}

	public IResetEntityPos Data0AsIResetEntityPos()
	{
		return this.Data0<IResetEntityPos>().Value;
	}

	public IServerSetPlayerPos Data0AsIServerSetPlayerPos()
	{
		return this.Data0<IServerSetPlayerPos>().Value;
	}

	public IFixTeleControllerPos Data0AsIFixTeleControllerPos()
	{
		return this.Data0<IFixTeleControllerPos>().Value;
	}

	public IFixTeleControllerResetPos Data0AsIFixTeleControllerResetPos()
	{
		return this.Data0<IFixTeleControllerResetPos>().Value;
	}

	public IFixFoundationRelation Data0AsIFixFoundationRelation()
	{
		return this.Data0<IFixFoundationRelation>().Value;
	}

	public ITraceCurrentQuest Data0AsITraceCurrentQuest()
	{
		return this.Data0<ITraceCurrentQuest>().Value;
	}

	public IFixShowTargetRange Data0AsIFixShowTargetRange()
	{
		return this.Data0<IFixShowTargetRange>().Value;
	}

	public IFixGetItem Data0AsIFixGetItem()
	{
		return this.Data0<IFixGetItem>().Value;
	}

	public ILog Data0AsILog()
	{
		return this.Data0<ILog>().Value;
	}

	public IShowMessage Data0AsIShowMessage()
	{
		return this.Data0<IShowMessage>().Value;
	}

	public IPrompt Data0AsIPrompt()
	{
		return this.Data0<IPrompt>().Value;
	}

	public ISendNpcMail Data0AsISendNpcMail()
	{
		return this.Data0<ISendNpcMail>().Value;
	}

	public IAdjustTodTime Data0AsIAdjustTodTime()
	{
		return this.Data0<IAdjustTodTime>().Value;
	}

	public ISetAreaTimeState Data0AsISetAreaTimeState()
	{
		return this.Data0<ISetAreaTimeState>().Value;
	}

	public ISetTimeScale Data0AsISetTimeScale()
	{
		return this.Data0<ISetTimeScale>().Value;
	}

	public IJumpTalk Data0AsIJumpTalk()
	{
		return this.Data0<IJumpTalk>().Value;
	}

	public ISetHeadIconVisible Data0AsISetHeadIconVisible()
	{
		return this.Data0<ISetHeadIconVisible>().Value;
	}

	public IPlayMontage Data0AsIPlayMontage()
	{
		return this.Data0<IPlayMontage>().Value;
	}

	public IAvgPlayRoleAction Data0AsIAvgPlayRoleAction()
	{
		return this.Data0<IAvgPlayRoleAction>().Value;
	}

	public IAvgMoveRole Data0AsIAvgMoveRole()
	{
		return this.Data0<IAvgMoveRole>().Value;
	}

	public IAvgFocusRole Data0AsIAvgFocusRole()
	{
		return this.Data0<IAvgFocusRole>().Value;
	}

	public IAvgShakeUi Data0AsIAvgShakeUi()
	{
		return this.Data0<IAvgShakeUi>().Value;
	}

	public IDestroyDynamicEntities Data0AsIDestroyDynamicEntities()
	{
		return this.Data0<IDestroyDynamicEntities>().Value;
	}

	public IActorLookAt Data0AsIActorLookAt()
	{
		return this.Data0<IActorLookAt>().Value;
	}

	public IActorTurnTo Data0AsIActorTurnTo()
	{
		return this.Data0<IActorTurnTo>().Value;
	}

	public IShowTalk Data0AsIShowTalk()
	{
		return this.Data0<IShowTalk>().Value;
	}

	public IFinishTalk Data0AsIFinishTalk()
	{
		return this.Data0<IFinishTalk>().Value;
	}

	public IShowCenterText Data0AsIShowCenterText()
	{
		return this.Data0<IShowCenterText>().Value;
	}

	public IFinishState Data0AsIFinishState()
	{
		return this.Data0<IFinishState>().Value;
	}

	public IChangeState Data0AsIChangeState()
	{
		return this.Data0<IChangeState>().Value;
	}

	public IChangeBehaviorState Data0AsIChangeBehaviorState()
	{
		return this.Data0<IChangeBehaviorState>().Value;
	}

	public ISetBehaviorIsPaused Data0AsISetBehaviorIsPaused()
	{
		return this.Data0<ISetBehaviorIsPaused>().Value;
	}

	public IChangeRandomState Data0AsIChangeRandomState()
	{
		return this.Data0<IChangeRandomState>().Value;
	}

	public IChangeActorState Data0AsIChangeActorState()
	{
		return this.Data0<IChangeActorState>().Value;
	}

	public IChangeOtherState Data0AsIChangeOtherState()
	{
		return this.Data0<IChangeOtherState>().Value;
	}

	public ISetCameraMode Data0AsISetCameraMode()
	{
		return this.Data0<ISetCameraMode>().Value;
	}

	public IModifySceneUiSubtitle Data0AsIModifySceneUiSubtitle()
	{
		return this.Data0<IModifySceneUiSubtitle>().Value;
	}

	public ISetPlotMode Data0AsISetPlotMode()
	{
		return this.Data0<ISetPlotMode>().Value;
	}

	public IPlaySequenceData Data0AsIPlaySequenceData()
	{
		return this.Data0<IPlaySequenceData>().Value;
	}

	public IPlayCustomSequence Data0AsIPlayCustomSequence()
	{
		return this.Data0<IPlayCustomSequence>().Value;
	}

	public IPlayMovie Data0AsIPlayMovie()
	{
		return this.Data0<IPlayMovie>().Value;
	}

	public IPlayEffect Data0AsIPlayEffect()
	{
		return this.Data0<IPlayEffect>().Value;
	}

	public IPlayEffect2 Data0AsIPlayEffect2()
	{
		return this.Data0<IPlayEffect2>().Value;
	}

	public IPlayCommonEffect Data0AsIPlayCommonEffect()
	{
		return this.Data0<IPlayCommonEffect>().Value;
	}

	public IPlayScreenEffect Data0AsIPlayScreenEffect()
	{
		return this.Data0<IPlayScreenEffect>().Value;
	}

	public ISwitchEffectState Data0AsISwitchEffectState()
	{
		return this.Data0<ISwitchEffectState>().Value;
	}

	public IPlayDissolveEffect Data0AsIPlayDissolveEffect()
	{
		return this.Data0<IPlayDissolveEffect>().Value;
	}

	public IPlayMpcEffect Data0AsIPlayMpcEffect()
	{
		return this.Data0<IPlayMpcEffect>().Value;
	}

	public IRemoveEffect Data0AsIRemoveEffect()
	{
		return this.Data0<IRemoveEffect>().Value;
	}

	public IWait Data0AsIWait()
	{
		return this.Data0<IWait>().Value;
	}

	public IMoveToPosA Data0AsIMoveToPosA()
	{
		return this.Data0<IMoveToPosA>().Value;
	}

	public ISetMoveSpeed Data0AsISetMoveSpeed()
	{
		return this.Data0<ISetMoveSpeed>().Value;
	}

	public ISetPosA Data0AsISetPosA()
	{
		return this.Data0<ISetPosA>().Value;
	}

	public IFaceToPos Data0AsIFaceToPos()
	{
		return this.Data0<IFaceToPos>().Value;
	}

	public ISpawnChild Data0AsISpawnChild()
	{
		return this.Data0<ISpawnChild>().Value;
	}

	public ISimpleMove Data0AsISimpleMove()
	{
		return this.Data0<ISimpleMove>().Value;
	}

	public ISetNumberVar Data0AsISetNumberVar()
	{
		return this.Data0<ISetNumberVar>().Value;
	}

	public ISyncVarToActorState Data0AsISyncVarToActorState()
	{
		return this.Data0<ISyncVarToActorState>().Value;
	}

	public IDoCalculate Data0AsIDoCalculate()
	{
		return this.Data0<IDoCalculate>().Value;
	}

	public ICallByCondition Data0AsICallByCondition()
	{
		return this.Data0<ICallByCondition>().Value;
	}

	public ICallFunction Data0AsICallFunction()
	{
		return this.Data0<ICallFunction>().Value;
	}

	public IAddFlowInteractOption Data0AsIAddFlowInteractOption()
	{
		return this.Data0<IAddFlowInteractOption>().Value;
	}

	public IRemoveFlowInteractOption Data0AsIRemoveFlowInteractOption()
	{
		return this.Data0<IRemoveFlowInteractOption>().Value;
	}

	public IChangeInteractOptionText Data0AsIChangeInteractOptionText()
	{
		return this.Data0<IChangeInteractOptionText>().Value;
	}

	public ISpawnEntity Data0AsISpawnEntity()
	{
		return this.Data0<ISpawnEntity>().Value;
	}

	public IDestroyAllChild Data0AsIDestroyAllChild()
	{
		return this.Data0<IDestroyAllChild>().Value;
	}

	public IDestroyEntity Data0AsIDestroyEntity()
	{
		return this.Data0<IDestroyEntity>().Value;
	}

	public IPlayFlow Data0AsIPlayFlow()
	{
		return this.Data0<IPlayFlow>().Value;
	}

	public IBubbleData Data0AsIBubbleData()
	{
		return this.Data0<IBubbleData>().Value;
	}

	public IPlayerLookAt Data0AsIPlayerLookAt()
	{
		return this.Data0<IPlayerLookAt>().Value;
	}

	public IEntityLookAt Data0AsIEntityLookAt()
	{
		return this.Data0<IEntityLookAt>().Value;
	}

	public ICharacterLookAt Data0AsICharacterLookAt()
	{
		return this.Data0<ICharacterLookAt>().Value;
	}

	public IPlayerLookTowards Data0AsIPlayerLookTowards()
	{
		return this.Data0<IPlayerLookTowards>().Value;
	}

	public IEntityTurnTo Data0AsIEntityTurnTo()
	{
		return this.Data0<IEntityTurnTo>().Value;
	}

	public ICameraLookAt Data0AsICameraLookAt()
	{
		return this.Data0<ICameraLookAt>().Value;
	}

	public IStopCameraLookAt Data0AsIStopCameraLookAt()
	{
		return this.Data0<IStopCameraLookAt>().Value;
	}

	public ISetVar Data0AsISetVar()
	{
		return this.Data0<ISetVar>().Value;
	}

	public ISetActorVar Data0AsISetActorVar()
	{
		return this.Data0<ISetActorVar>().Value;
	}

	public ICalculateVar Data0AsICalculateVar()
	{
		return this.Data0<ICalculateVar>().Value;
	}

	public IRandomVar Data0AsIRandomVar()
	{
		return this.Data0<IRandomVar>().Value;
	}

	public IGuideTrigger Data0AsIGuideTrigger()
	{
		return this.Data0<IGuideTrigger>().Value;
	}

	public ICompleteGuide Data0AsICompleteGuide()
	{
		return this.Data0<ICompleteGuide>().Value;
	}

	public IGetItem Data0AsIGetItem()
	{
		return this.Data0<IGetItem>().Value;
	}

	public IDestroyQuestItem Data0AsIDestroyQuestItem()
	{
		return this.Data0<IDestroyQuestItem>().Value;
	}

	public IAwakeEntity Data0AsIAwakeEntity()
	{
		return this.Data0<IAwakeEntity>().Value;
	}

	public ISetEntityVisible Data0AsISetEntityVisible()
	{
		return this.Data0<ISetEntityVisible>().Value;
	}

	public ISetEntityClientVisible Data0AsISetEntityClientVisible()
	{
		return this.Data0<ISetEntityClientVisible>().Value;
	}

	public ISetEntityClientVisibleSave Data0AsISetEntityClientVisibleSave()
	{
		return this.Data0<ISetEntityClientVisibleSave>().Value;
	}

	public ILockEntity Data0AsILockEntity()
	{
		return this.Data0<ILockEntity>().Value;
	}

	public IUnlockEntity Data0AsIUnlockEntity()
	{
		return this.Data0<IUnlockEntity>().Value;
	}

	public ICompleteChildQuest Data0AsICompleteChildQuest()
	{
		return this.Data0<ICompleteChildQuest>().Value;
	}

	public IAcceptCurrentQuest Data0AsIAcceptCurrentQuest()
	{
		return this.Data0<IAcceptCurrentQuest>().Value;
	}

	public IFinishDoInteract Data0AsIFinishDoInteract()
	{
		return this.Data0<IFinishDoInteract>().Value;
	}

	public IModifyEntityDecoration Data0AsIModifyEntityDecoration()
	{
		return this.Data0<IModifyEntityDecoration>().Value;
	}

	public IAddBuffToEntity Data0AsIAddBuffToEntity()
	{
		return this.Data0<IAddBuffToEntity>().Value;
	}

	public IAddBuffToPlayer Data0AsIAddBuffToPlayer()
	{
		return this.Data0<IAddBuffToPlayer>().Value;
	}

	public IAddBuffToFollowShooter Data0AsIAddBuffToFollowShooter()
	{
		return this.Data0<IAddBuffToFollowShooter>().Value;
	}

	public IOpenSystemBoard Data0AsIOpenSystemBoard()
	{
		return this.Data0<IOpenSystemBoard>().Value;
	}

	public IOpenSystemFunction Data0AsIOpenSystemFunction()
	{
		return this.Data0<IOpenSystemFunction>().Value;
	}

	public IChangeEntityState Data0AsIChangeEntityState()
	{
		return this.Data0<IChangeEntityState>().Value;
	}

	public IChangeEntityStateDirectly Data0AsIChangeEntityStateDirectly()
	{
		return this.Data0<IChangeEntityStateDirectly>().Value;
	}

	public IChangeEntityStateBatchDirectly Data0AsIChangeEntityStateBatchDirectly()
	{
		return this.Data0<IChangeEntityStateBatchDirectly>().Value;
	}

	public IChangeEntityStateLoop Data0AsIChangeEntityStateLoop()
	{
		return this.Data0<IChangeEntityStateLoop>().Value;
	}

	public IChangeNpcPerformState Data0AsIChangeNpcPerformState()
	{
		return this.Data0<IChangeNpcPerformState>().Value;
	}

	public ISetForceLock Data0AsISetForceLock()
	{
		return this.Data0<ISetForceLock>().Value;
	}

	public ISetAreaState Data0AsISetAreaState()
	{
		return this.Data0<ISetAreaState>().Value;
	}

	public ISetWuYinQuState Data0AsISetWuYinQuState()
	{
		return this.Data0<ISetWuYinQuState>().Value;
	}

	public IRemoveBuffFromEntity Data0AsIRemoveBuffFromEntity()
	{
		return this.Data0<IRemoveBuffFromEntity>().Value;
	}

	public IRemoveBuffFromPlayer Data0AsIRemoveBuffFromPlayer()
	{
		return this.Data0<IRemoveBuffFromPlayer>().Value;
	}

	public ICollect Data0AsICollect()
	{
		return this.Data0<ICollect>().Value;
	}

	public IDestroy Data0AsIDestroy()
	{
		return this.Data0<IDestroy>().Value;
	}

	public IDestroySelf Data0AsIDestroySelf()
	{
		return this.Data0<IDestroySelf>().Value;
	}

	public ISetPlayerMoveControl Data0AsISetPlayerMoveControl()
	{
		return this.Data0<ISetPlayerMoveControl>().Value;
	}

	public IUnlockTeleportTrigger Data0AsIUnlockTeleportTrigger()
	{
		return this.Data0<IUnlockTeleportTrigger>().Value;
	}

	public IChangeTeamPosition Data0AsIChangeTeamPosition()
	{
		return this.Data0<IChangeTeamPosition>().Value;
	}

	public IClientChangeTeamPosition Data0AsIClientChangeTeamPosition()
	{
		return this.Data0<IClientChangeTeamPosition>().Value;
	}

	public IClaimLevelPlayReward Data0AsIClaimLevelPlayReward()
	{
		return this.Data0<IClaimLevelPlayReward>().Value;
	}

	public IClaimDynamicEntityReward Data0AsIClaimDynamicEntityReward()
	{
		return this.Data0<IClaimDynamicEntityReward>().Value;
	}

	public IClearFishingCabinInSaleItems Data0AsIClearFishingCabinInSaleItems()
	{
		return this.Data0<IClearFishingCabinInSaleItems>().Value;
	}

	public IAcceptFishingEntrust Data0AsIAcceptFishingEntrust()
	{
		return this.Data0<IAcceptFishingEntrust>().Value;
	}

	public IDestroyFishingBoat Data0AsIDestroyFishingBoat()
	{
		return this.Data0<IDestroyFishingBoat>().Value;
	}

	public ITeleportDungeon Data0AsITeleportDungeon()
	{
		return this.Data0<ITeleportDungeon>().Value;
	}

	public IStopUiScreenEffect Data0AsIStopUiScreenEffect()
	{
		return this.Data0<IStopUiScreenEffect>().Value;
	}

	public IClaimDungeonReward Data0AsIClaimDungeonReward()
	{
		return this.Data0<IClaimDungeonReward>().Value;
	}

	public ISettlementDungeon Data0AsISettlementDungeon()
	{
		return this.Data0<ISettlementDungeon>().Value;
	}

	public IExitDungeon Data0AsIExitDungeon()
	{
		return this.Data0<IExitDungeon>().Value;
	}

	public IUnlockDungeonEntry Data0AsIUnlockDungeonEntry()
	{
		return this.Data0<IUnlockDungeonEntry>().Value;
	}

	public IFinishDungeon Data0AsIFinishDungeon()
	{
		return this.Data0<IFinishDungeon>().Value;
	}

	public ISetReviveRegion Data0AsISetReviveRegion()
	{
		return this.Data0<ISetReviveRegion>().Value;
	}

	public IPromptQuestChapterUI Data0AsIPromptQuestChapterUI()
	{
		return this.Data0<IPromptQuestChapterUI>().Value;
	}

	public IFireBullet Data0AsIFireBullet()
	{
		return this.Data0<IFireBullet>().Value;
	}

	public IFireBulletEffect Data0AsIFireBulletEffect()
	{
		return this.Data0<IFireBulletEffect>().Value;
	}

	public ISetAssistCharacterPos Data0AsISetAssistCharacterPos()
	{
		return this.Data0<ISetAssistCharacterPos>().Value;
	}

	public ISetPlayerPos Data0AsISetPlayerPos()
	{
		return this.Data0<ISetPlayerPos>().Value;
	}

	public IClientSetPlayerPos Data0AsIClientSetPlayerPos()
	{
		return this.Data0<IClientSetPlayerPos>().Value;
	}

	public IClientPreEnableSubLevels Data0AsIClientPreEnableSubLevels()
	{
		return this.Data0<IClientPreEnableSubLevels>().Value;
	}

	public IRogueGotoNextFloor Data0AsIRogueGotoNextFloor()
	{
		return this.Data0<IRogueGotoNextFloor>().Value;
	}

	public IRogueSelectRoom Data0AsIRogueSelectRoom()
	{
		return this.Data0<IRogueSelectRoom>().Value;
	}

	public IRogueActivatePortal Data0AsIRogueActivatePortal()
	{
		return this.Data0<IRogueActivatePortal>().Value;
	}

	public IRogueReceiveReward Data0AsIRogueReceiveReward()
	{
		return this.Data0<IRogueReceiveReward>().Value;
	}

	public IChangeSelfEntityState Data0AsIChangeSelfEntityState()
	{
		return this.Data0<IChangeSelfEntityState>().Value;
	}

	public IInterludeActions Data0AsIInterludeActions()
	{
		return this.Data0<IInterludeActions>().Value;
	}

	public IAddBuffToTriggeredEntity Data0AsIAddBuffToTriggeredEntity()
	{
		return this.Data0<IAddBuffToTriggeredEntity>().Value;
	}

	public IRemoveBuffToTriggeredEntity Data0AsIRemoveBuffToTriggeredEntity()
	{
		return this.Data0<IRemoveBuffToTriggeredEntity>().Value;
	}

	public IDetectTrigger Data0AsIDetectTrigger()
	{
		return this.Data0<IDetectTrigger>().Value;
	}

	public IItemFoundationMatch Data0AsIItemFoundationMatch()
	{
		return this.Data0<IItemFoundationMatch>().Value;
	}

	public ISetBattleState Data0AsISetBattleState()
	{
		return this.Data0<ISetBattleState>().Value;
	}

	public IExecBattleAction Data0AsIExecBattleAction()
	{
		return this.Data0<IExecBattleAction>().Value;
	}

	public IExecClientMonsterNpcInteract Data0AsIExecClientMonsterNpcInteract()
	{
		return this.Data0<IExecClientMonsterNpcInteract>().Value;
	}

	public IExecClientBattleAction Data0AsIExecClientBattleAction()
	{
		return this.Data0<IExecClientBattleAction>().Value;
	}

	public IWaitBattleCondition Data0AsIWaitBattleCondition()
	{
		return this.Data0<IWaitBattleCondition>().Value;
	}

	public IEnableHostility Data0AsIEnableHostility()
	{
		return this.Data0<IEnableHostility>().Value;
	}

	public IUnlockSystemItem Data0AsIUnlockSystemItem()
	{
		return this.Data0<IUnlockSystemItem>().Value;
	}

	public IClientUnlockAchievementSystemItem Data0AsIClientUnlockAchievementSystemItem()
	{
		return this.Data0<IClientUnlockAchievementSystemItem>().Value;
	}

	public IAddPlayBubble Data0AsIAddPlayBubble()
	{
		return this.Data0<IAddPlayBubble>().Value;
	}

	public IPlayBubble Data0AsIPlayBubble()
	{
		return this.Data0<IPlayBubble>().Value;
	}

	public IClearPlayBubble Data0AsIClearPlayBubble()
	{
		return this.Data0<IClearPlayBubble>().Value;
	}

	public IMoveWithSpline Data0AsIMoveWithSpline()
	{
		return this.Data0<IMoveWithSpline>().Value;
	}

	public INewMoveWithSpline Data0AsINewMoveWithSpline()
	{
		return this.Data0<INewMoveWithSpline>().Value;
	}

	public IStopNewMoveWithSpline Data0AsIStopNewMoveWithSpline()
	{
		return this.Data0<IStopNewMoveWithSpline>().Value;
	}

	public ICharacterMoveToPoint Data0AsICharacterMoveToPoint()
	{
		return this.Data0<ICharacterMoveToPoint>().Value;
	}

	public IPlayerMoveToPoint Data0AsIPlayerMoveToPoint()
	{
		return this.Data0<IPlayerMoveToPoint>().Value;
	}

	public INpcMoveToPoint Data0AsINpcMoveToPoint()
	{
		return this.Data0<INpcMoveToPoint>().Value;
	}

	public IAssistCharacterMoveToPoint2 Data0AsIAssistCharacterMoveToPoint2()
	{
		return this.Data0<IAssistCharacterMoveToPoint2>().Value;
	}

	public IToggleScanSplineEffect Data0AsIToggleScanSplineEffect()
	{
		return this.Data0<IToggleScanSplineEffect>().Value;
	}

	public IOpenTraceSpline Data0AsIOpenTraceSpline()
	{
		return this.Data0<IOpenTraceSpline>().Value;
	}

	public ICloseTraceSpline Data0AsICloseTraceSpline()
	{
		return this.Data0<ICloseTraceSpline>().Value;
	}

	public ITraceSpline Data0AsITraceSpline()
	{
		return this.Data0<ITraceSpline>().Value;
	}

	public IEnableAI Data0AsIEnableAI()
	{
		return this.Data0<IEnableAI>().Value;
	}

	public IRunActions Data0AsIRunActions()
	{
		return this.Data0<IRunActions>().Value;
	}

	public ICommonTip Data0AsICommonTip()
	{
		return this.Data0<ICommonTip>().Value;
	}

	public ICommonTip2 Data0AsICommonTip2()
	{
		return this.Data0<ICommonTip2>().Value;
	}

	public IEndCommonTip Data0AsIEndCommonTip()
	{
		return this.Data0<IEndCommonTip>().Value;
	}

	public IEnableNearbyTracking Data0AsIEnableNearbyTracking()
	{
		return this.Data0<IEnableNearbyTracking>().Value;
	}

	public ISendAiEvent Data0AsISendAiEvent()
	{
		return this.Data0<ISendAiEvent>().Value;
	}

	public IEnableLevelPlay Data0AsIEnableLevelPlay()
	{
		return this.Data0<IEnableLevelPlay>().Value;
	}

	public IServerForceEnableLevelPlay Data0AsIServerForceEnableLevelPlay()
	{
		return this.Data0<IServerForceEnableLevelPlay>().Value;
	}

	public ITeleportDungeonPos Data0AsITeleportDungeonPos()
	{
		return this.Data0<ITeleportDungeonPos>().Value;
	}

	public IFadeInScreen Data0AsIFadeInScreen()
	{
		return this.Data0<IFadeInScreen>().Value;
	}

	public IFadeOutScreen Data0AsIFadeOutScreen()
	{
		return this.Data0<IFadeOutScreen>().Value;
	}

	public IStartFlowTemplate Data0AsIStartFlowTemplate()
	{
		return this.Data0<IStartFlowTemplate>().Value;
	}

	public IEndFlowTemplate Data0AsIEndFlowTemplate()
	{
		return this.Data0<IEndFlowTemplate>().Value;
	}

	public ICloseFlowTemplate Data0AsICloseFlowTemplate()
	{
		return this.Data0<ICloseFlowTemplate>().Value;
	}

	public IChangeFlowTemplate Data0AsIChangeFlowTemplate()
	{
		return this.Data0<IChangeFlowTemplate>().Value;
	}

	public IBeginFlowTemplate Data0AsIBeginFlowTemplate()
	{
		return this.Data0<IBeginFlowTemplate>().Value;
	}

	public ISetFlowTemplate Data0AsISetFlowTemplate()
	{
		return this.Data0<ISetFlowTemplate>().Value;
	}

	public IHideTargetRange Data0AsIHideTargetRange()
	{
		return this.Data0<IHideTargetRange>().Value;
	}

	public IShowTargetRange Data0AsIShowTargetRange()
	{
		return this.Data0<IShowTargetRange>().Value;
	}

	public IHideSpecificEntities Data0AsIHideSpecificEntities()
	{
		return this.Data0<IHideSpecificEntities>().Value;
	}

	public IShowSpecificEntities Data0AsIShowSpecificEntities()
	{
		return this.Data0<IShowSpecificEntities>().Value;
	}

	public IHideGroup Data0AsIHideGroup()
	{
		return this.Data0<IHideGroup>().Value;
	}

	public IShowHidedGroup Data0AsIShowHidedGroup()
	{
		return this.Data0<IShowHidedGroup>().Value;
	}

	public ISetSubScreenMode Data0AsISetSubScreenMode()
	{
		return this.Data0<ISetSubScreenMode>().Value;
	}

	public IToggleDragActorPlay Data0AsIToggleDragActorPlay()
	{
		return this.Data0<IToggleDragActorPlay>().Value;
	}

	public IDarkTideExecutePoisonCircle Data0AsIDarkTideExecutePoisonCircle()
	{
		return this.Data0<IDarkTideExecutePoisonCircle>().Value;
	}

	public IDarkTideSetMapMarkState Data0AsIDarkTideSetMapMarkState()
	{
		return this.Data0<IDarkTideSetMapMarkState>().Value;
	}

	public IDarkTideSwitchStage Data0AsIDarkTideSwitchStage()
	{
		return this.Data0<IDarkTideSwitchStage>().Value;
	}

	public IDarkTideInteractPickUp Data0AsIDarkTideInteractPickUp()
	{
		return this.Data0<IDarkTideInteractPickUp>().Value;
	}

	public IDarkTideRecoverHpPotion Data0AsIDarkTideRecoverHpPotion()
	{
		return this.Data0<IDarkTideRecoverHpPotion>().Value;
	}

	public IDarkTideRaiseHpPotionLimit Data0AsIDarkTideRaiseHpPotionLimit()
	{
		return this.Data0<IDarkTideRaiseHpPotionLimit>().Value;
	}

	public IDarkTideRefreshBuff Data0AsIDarkTideRefreshBuff()
	{
		return this.Data0<IDarkTideRefreshBuff>().Value;
	}

	public IDarkTideApplyRewardEffect Data0AsIDarkTideApplyRewardEffect()
	{
		return this.Data0<IDarkTideApplyRewardEffect>().Value;
	}

	public IDarkTideReceiveChestReward Data0AsIDarkTideReceiveChestReward()
	{
		return this.Data0<IDarkTideReceiveChestReward>().Value;
	}

	public IDarkTideCreateDropBox Data0AsIDarkTideCreateDropBox()
	{
		return this.Data0<IDarkTideCreateDropBox>().Value;
	}

	public IManualOccupations Data0AsIManualOccupations()
	{
		return this.Data0<IManualOccupations>().Value;
	}

	public IForceOccupations Data0AsIForceOccupations()
	{
		return this.Data0<IForceOccupations>().Value;
	}

	public IChangeFightTeam Data0AsIChangeFightTeam()
	{
		return this.Data0<IChangeFightTeam>().Value;
	}

	public IActiveRange Data0AsIActiveRange()
	{
		return this.Data0<IActiveRange>().Value;
	}

	public IAddTrialCharacter Data0AsIAddTrialCharacter()
	{
		return this.Data0<IAddTrialCharacter>().Value;
	}

	public IUpdateTrialCharacter Data0AsIUpdateTrialCharacter()
	{
		return this.Data0<IUpdateTrialCharacter>().Value;
	}

	public IRestoreTrialCharacter Data0AsIRestoreTrialCharacter()
	{
		return this.Data0<IRestoreTrialCharacter>().Value;
	}

	public IRemoveTrialCharacter Data0AsIRemoveTrialCharacter()
	{
		return this.Data0<IRemoveTrialCharacter>().Value;
	}

	public IAddGuestCharacter Data0AsIAddGuestCharacter()
	{
		return this.Data0<IAddGuestCharacter>().Value;
	}

	public IRemoveGuestCharacter Data0AsIRemoveGuestCharacter()
	{
		return this.Data0<IRemoveGuestCharacter>().Value;
	}

	public IDestroyQuest Data0AsIDestroyQuest()
	{
		return this.Data0<IDestroyQuest>().Value;
	}

	public ISetCameraAnim Data0AsISetCameraAnim()
	{
		return this.Data0<ISetCameraAnim>().Value;
	}

	public IChangeTimer Data0AsIChangeTimer()
	{
		return this.Data0<IChangeTimer>().Value;
	}

	public IToggleTimerPauseState Data0AsIToggleTimerPauseState()
	{
		return this.Data0<IToggleTimerPauseState>().Value;
	}

	public IRotatorEntity Data0AsIRotatorEntity()
	{
		return this.Data0<IRotatorEntity>().Value;
	}

	public IUnLimitPlayerOperation Data0AsIUnLimitPlayerOperation()
	{
		return this.Data0<IUnLimitPlayerOperation>().Value;
	}

	public ILimitPlayerOperation Data0AsILimitPlayerOperation()
	{
		return this.Data0<ILimitPlayerOperation>().Value;
	}

	public IEnableSystem Data0AsIEnableSystem()
	{
		return this.Data0<IEnableSystem>().Value;
	}

	public ILeisureInteract Data0AsILeisureInteract()
	{
		return this.Data0<ILeisureInteract>().Value;
	}

	public INpcLeisureInteract Data0AsINpcLeisureInteract()
	{
		return this.Data0<INpcLeisureInteract>().Value;
	}

	public IPostAkEvent Data0AsIPostAkEvent()
	{
		return this.Data0<IPostAkEvent>().Value;
	}

	public IMoveSceneItem Data0AsIMoveSceneItem()
	{
		return this.Data0<IMoveSceneItem>().Value;
	}

	public IStopSceneItemMove Data0AsIStopSceneItemMove()
	{
		return this.Data0<IStopSceneItemMove>().Value;
	}

	public IChangeLiftTarget Data0AsIChangeLiftTarget()
	{
		return this.Data0<IChangeLiftTarget>().Value;
	}

	public IHideByRangeInFlow Data0AsIHideByRangeInFlow()
	{
		return this.Data0<IHideByRangeInFlow>().Value;
	}

	public IShowAllHidedGroupInFlow Data0AsIShowAllHidedGroupInFlow()
	{
		return this.Data0<IShowAllHidedGroupInFlow>().Value;
	}

	public IOpenSimpleGameplay Data0AsIOpenSimpleGameplay()
	{
		return this.Data0<IOpenSimpleGameplay>().Value;
	}

	public IToggleRideFlyingCarUiGameplay Data0AsIToggleRideFlyingCarUiGameplay()
	{
		return this.Data0<IToggleRideFlyingCarUiGameplay>().Value;
	}

	public IChangePhantom Data0AsIChangePhantom()
	{
		return this.Data0<IChangePhantom>().Value;
	}

	public IRestorePhantom Data0AsIRestorePhantom()
	{
		return this.Data0<IRestorePhantom>().Value;
	}

	public ITakePlotPhoto Data0AsITakePlotPhoto()
	{
		return this.Data0<ITakePlotPhoto>().Value;
	}

	public IChangeActorTalker Data0AsIChangeActorTalker()
	{
		return this.Data0<IChangeActorTalker>().Value;
	}

	public ISwitchSubLevels Data0AsISwitchSubLevels()
	{
		return this.Data0<ISwitchSubLevels>().Value;
	}

	public ISwitchSubLevelsDirectly Data0AsISwitchSubLevelsDirectly()
	{
		return this.Data0<ISwitchSubLevelsDirectly>().Value;
	}

	public IPreloadSubLevels Data0AsIPreloadSubLevels()
	{
		return this.Data0<IPreloadSubLevels>().Value;
	}

	public ISwitchPermission Data0AsISwitchPermission()
	{
		return this.Data0<ISwitchPermission>().Value;
	}

	public ISwitchDataLayers Data0AsISwitchDataLayers()
	{
		return this.Data0<ISwitchDataLayers>().Value;
	}

	public IActivateResetPoint Data0AsIActivateResetPoint()
	{
		return this.Data0<IActivateResetPoint>().Value;
	}

	public ITeleportToLatestResetPoint Data0AsITeleportToLatestResetPoint()
	{
		return this.Data0<ITeleportToLatestResetPoint>().Value;
	}

	public ISetWeather Data0AsISetWeather()
	{
		return this.Data0<ISetWeather>().Value;
	}

	public ISetTimeLockState Data0AsISetTimeLockState()
	{
		return this.Data0<ISetTimeLockState>().Value;
	}

	public ISetWeatherLockState Data0AsISetWeatherLockState()
	{
		return this.Data0<ISetWeatherLockState>().Value;
	}

	public IClientSetSeasonState Data0AsIClientSetSeasonState()
	{
		return this.Data0<IClientSetSeasonState>().Value;
	}

	public TTable? Data1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAxisLockScreenConfig Data1AsIAxisLockScreenConfig()
	{
		return this.Data1<IAxisLockScreenConfig>().Value;
	}

	public IAdjustPlayerCamera Data1AsIAdjustPlayerCamera()
	{
		return this.Data1<IAdjustPlayerCamera>().Value;
	}

	public IRestorePlayerCameraAdjustment Data1AsIRestorePlayerCameraAdjustment()
	{
		return this.Data1<IRestorePlayerCameraAdjustment>().Value;
	}

	public IAdjustPlayerCameraGravity Data1AsIAdjustPlayerCameraGravity()
	{
		return this.Data1<IAdjustPlayerCameraGravity>().Value;
	}

	public IEnterMovieCamera Data1AsIEnterMovieCamera()
	{
		return this.Data1<IEnterMovieCamera>().Value;
	}

	public IExitMovieCamera Data1AsIExitMovieCamera()
	{
		return this.Data1<IExitMovieCamera>().Value;
	}

	public IResetPlayerCameraFocus Data1AsIResetPlayerCameraFocus()
	{
		return this.Data1<IResetPlayerCameraFocus>().Value;
	}

	public IUsePhantomSkill Data1AsIUsePhantomSkill()
	{
		return this.Data1<IUsePhantomSkill>().Value;
	}

	public IChangePhantomFormation Data1AsIChangePhantomFormation()
	{
		return this.Data1<IChangePhantomFormation>().Value;
	}

	public IRestorePhantomFormation Data1AsIRestorePhantomFormation()
	{
		return this.Data1<IRestorePhantomFormation>().Value;
	}

	public IEnterOrbitalCamera Data1AsIEnterOrbitalCamera()
	{
		return this.Data1<IEnterOrbitalCamera>().Value;
	}

	public IExitOrbitalCamera Data1AsIExitOrbitalCamera()
	{
		return this.Data1<IExitOrbitalCamera>().Value;
	}

	public IEnableSplineMoveModel Data1AsIEnableSplineMoveModel()
	{
		return this.Data1<IEnableSplineMoveModel>().Value;
	}

	public IEnableActor Data1AsIEnableActor()
	{
		return this.Data1<IEnableActor>().Value;
	}

	public ISetSportsState Data1AsISetSportsState()
	{
		return this.Data1<ISetSportsState>().Value;
	}

	public ISetExploreState Data1AsISetExploreState()
	{
		return this.Data1<ISetExploreState>().Value;
	}

	public IModifyActorMaterial Data1AsIModifyActorMaterial()
	{
		return this.Data1<IModifyActorMaterial>().Value;
	}

	public IModifyActorMaterialParamBySplineProgress Data1AsIModifyActorMaterialParamBySplineProgress()
	{
		return this.Data1<IModifyActorMaterialParamBySplineProgress>().Value;
	}

	public IModifyActorMedia Data1AsIModifyActorMedia()
	{
		return this.Data1<IModifyActorMedia>().Value;
	}

	public IPlayLevelSequence Data1AsIPlayLevelSequence()
	{
		return this.Data1<IPlayLevelSequence>().Value;
	}

	public IEnableTakePhotoClip Data1AsIEnableTakePhotoClip()
	{
		return this.Data1<IEnableTakePhotoClip>().Value;
	}

	public IToggleAirWall Data1AsIToggleAirWall()
	{
		return this.Data1<IToggleAirWall>().Value;
	}

	public ITriggerCameraShake Data1AsITriggerCameraShake()
	{
		return this.Data1<ITriggerCameraShake>().Value;
	}

	public ITriggerGamepadShake Data1AsITriggerGamepadShake()
	{
		return this.Data1<ITriggerGamepadShake>().Value;
	}

	public IPlayRegisteredMontage Data1AsIPlayRegisteredMontage()
	{
		return this.Data1<IPlayRegisteredMontage>().Value;
	}

	public ICreatePrefab Data1AsICreatePrefab()
	{
		return this.Data1<ICreatePrefab>().Value;
	}

	public IDestroyPrefab Data1AsIDestroyPrefab()
	{
		return this.Data1<IDestroyPrefab>().Value;
	}

	public ISetDataLayerTransitions Data1AsISetDataLayerTransitions()
	{
		return this.Data1<ISetDataLayerTransitions>().Value;
	}

	public IEnableAoiNotify Data1AsIEnableAoiNotify()
	{
		return this.Data1<IEnableAoiNotify>().Value;
	}

	public IRecoverDurability Data1AsIRecoverDurability()
	{
		return this.Data1<IRecoverDurability>().Value;
	}

	public ISetPlayerOperationRestriction Data1AsISetPlayerOperationRestriction()
	{
		return this.Data1<ISetPlayerOperationRestriction>().Value;
	}

	public IEnableAllPlayerOperation Data1AsIEnableAllPlayerOperation()
	{
		return this.Data1<IEnableAllPlayerOperation>().Value;
	}

	public IDisableAllPlayerOperation Data1AsIDisableAllPlayerOperation()
	{
		return this.Data1<IDisableAllPlayerOperation>().Value;
	}

	public IDisableModulePlayerOperation Data1AsIDisableModulePlayerOperation()
	{
		return this.Data1<IDisableModulePlayerOperation>().Value;
	}

	public IClientSetPlayerOperationRestriction Data1AsIClientSetPlayerOperationRestriction()
	{
		return this.Data1<IClientSetPlayerOperationRestriction>().Value;
	}

	public IClientEnableAllPlayerOperation Data1AsIClientEnableAllPlayerOperation()
	{
		return this.Data1<IClientEnableAllPlayerOperation>().Value;
	}

	public IClientDisableAllPlayerOperation Data1AsIClientDisableAllPlayerOperation()
	{
		return this.Data1<IClientDisableAllPlayerOperation>().Value;
	}

	public IClientDisableModulePlayerOperation Data1AsIClientDisableModulePlayerOperation()
	{
		return this.Data1<IClientDisableModulePlayerOperation>().Value;
	}

	public IEnableFunction Data1AsIEnableFunction()
	{
		return this.Data1<IEnableFunction>().Value;
	}

	public ITeleportDungeonFunction Data1AsITeleportDungeonFunction()
	{
		return this.Data1<ITeleportDungeonFunction>().Value;
	}

	public IMotorRadioUiFunction Data1AsIMotorRadioUiFunction()
	{
		return this.Data1<IMotorRadioUiFunction>().Value;
	}

	public IInteractiveItemsFunction Data1AsIInteractiveItemsFunction()
	{
		return this.Data1<IInteractiveItemsFunction>().Value;
	}

	public IEnableClientFunction Data1AsIEnableClientFunction()
	{
		return this.Data1<IEnableClientFunction>().Value;
	}

	public IHealthBarDisplayClientFunction Data1AsIHealthBarDisplayClientFunction()
	{
		return this.Data1<IHealthBarDisplayClientFunction>().Value;
	}

	public IChangeEntityPrefabPerformance Data1AsIChangeEntityPrefabPerformance()
	{
		return this.Data1<IChangeEntityPrefabPerformance>().Value;
	}

	public IChangeTargetEntityPrefabPerformance Data1AsIChangeTargetEntityPrefabPerformance()
	{
		return this.Data1<IChangeTargetEntityPrefabPerformance>().Value;
	}

	public IChangeSelfEntityPrefabPerformance Data1AsIChangeSelfEntityPrefabPerformance()
	{
		return this.Data1<IChangeSelfEntityPrefabPerformance>().Value;
	}

	public IModifySceneItemAttributeTag Data1AsIModifySceneItemAttributeTag()
	{
		return this.Data1<IModifySceneItemAttributeTag>().Value;
	}

	public IModifySelfSceneItemAttributeTag Data1AsIModifySelfSceneItemAttributeTag()
	{
		return this.Data1<IModifySelfSceneItemAttributeTag>().Value;
	}

	public IModifyTargetSceneItemAttributeTag Data1AsIModifyTargetSceneItemAttributeTag()
	{
		return this.Data1<IModifyTargetSceneItemAttributeTag>().Value;
	}

	public IClientModifyTargetTag Data1AsIClientModifyTargetTag()
	{
		return this.Data1<IClientModifyTargetTag>().Value;
	}

	public IToggleMapMarkState Data1AsIToggleMapMarkState()
	{
		return this.Data1<IToggleMapMarkState>().Value;
	}

	public IShowMapMark Data1AsIShowMapMark()
	{
		return this.Data1<IShowMapMark>().Value;
	}

	public IHideMapMark Data1AsIHideMapMark()
	{
		return this.Data1<IHideMapMark>().Value;
	}

	public IDisableMapMark Data1AsIDisableMapMark()
	{
		return this.Data1<IDisableMapMark>().Value;
	}

	public IFocusOnMapMarkAction Data1AsIFocusOnMapMarkAction()
	{
		return this.Data1<IFocusOnMapMarkAction>().Value;
	}

	public IEnableTemporaryTeleport Data1AsIEnableTemporaryTeleport()
	{
		return this.Data1<IEnableTemporaryTeleport>().Value;
	}

	public ISetRegionConfig Data1AsISetRegionConfig()
	{
		return this.Data1<ISetRegionConfig>().Value;
	}

	public ISetRegionMpc Data1AsISetRegionMpc()
	{
		return this.Data1<ISetRegionMpc>().Value;
	}

	public ISetJigsawItem Data1AsISetJigsawItem()
	{
		return this.Data1<ISetJigsawItem>().Value;
	}

	public ISetJigsawFoundation Data1AsISetJigsawFoundation()
	{
		return this.Data1<ISetJigsawFoundation>().Value;
	}

	public IToggleHighlightExploreUi Data1AsIToggleHighlightExploreUi()
	{
		return this.Data1<IToggleHighlightExploreUi>().Value;
	}

	public IShowHighlightExploreSkillIcon Data1AsIShowHighlightExploreSkillIcon()
	{
		return this.Data1<IShowHighlightExploreSkillIcon>().Value;
	}

	public IHideHighlightExploreSkillIcon Data1AsIHideHighlightExploreSkillIcon()
	{
		return this.Data1<IHideHighlightExploreSkillIcon>().Value;
	}

	public IToggleAndHighlightItem Data1AsIToggleAndHighlightItem()
	{
		return this.Data1<IToggleAndHighlightItem>().Value;
	}

	public IResetEntity Data1AsIResetEntity()
	{
		return this.Data1<IResetEntity>().Value;
	}

	public IResetLevelPlay Data1AsIResetLevelPlay()
	{
		return this.Data1<IResetLevelPlay>().Value;
	}

	public IPlayDynamicSettlement Data1AsIPlayDynamicSettlement()
	{
		return this.Data1<IPlayDynamicSettlement>().Value;
	}

	public ISetInteractionLockState Data1AsISetInteractionLockState()
	{
		return this.Data1<ISetInteractionLockState>().Value;
	}

	public ISetAudioState Data1AsISetAudioState()
	{
		return this.Data1<ISetAudioState>().Value;
	}

	public ISendBattleTag Data1AsISendBattleTag()
	{
		return this.Data1<ISendBattleTag>().Value;
	}

	public IPerformerAiSplineMove Data1AsIPerformerAiSplineMove()
	{
		return this.Data1<IPerformerAiSplineMove>().Value;
	}

	public IPerformerAiMoveTo Data1AsIPerformerAiMoveTo()
	{
		return this.Data1<IPerformerAiMoveTo>().Value;
	}

	public IAddTrialFollowShooter Data1AsIAddTrialFollowShooter()
	{
		return this.Data1<IAddTrialFollowShooter>().Value;
	}

	public IRemoveTrialFollowShooter Data1AsIRemoveTrialFollowShooter()
	{
		return this.Data1<IRemoveTrialFollowShooter>().Value;
	}

	public IEnableFollowShooterAbility Data1AsIEnableFollowShooterAbility()
	{
		return this.Data1<IEnableFollowShooterAbility>().Value;
	}

	public IFollowShooterLeisureInteract Data1AsIFollowShooterLeisureInteract()
	{
		return this.Data1<IFollowShooterLeisureInteract>().Value;
	}

	public IClientFollowShooterLeisureInteract Data1AsIClientFollowShooterLeisureInteract()
	{
		return this.Data1<IClientFollowShooterLeisureInteract>().Value;
	}

	public ICustomJson Data1AsICustomJson()
	{
		return this.Data1<ICustomJson>().Value;
	}

	public IExecResurrection Data1AsIExecResurrection()
	{
		return this.Data1<IExecResurrection>().Value;
	}

	public IOpenSystemBoardWithReturn Data1AsIOpenSystemBoardWithReturn()
	{
		return this.Data1<IOpenSystemBoardWithReturn>().Value;
	}

	public IResumeSystemRewardPopup Data1AsIResumeSystemRewardPopup()
	{
		return this.Data1<IResumeSystemRewardPopup>().Value;
	}

	public IExecRiskHarvestEffect Data1AsIExecRiskHarvestEffect()
	{
		return this.Data1<IExecRiskHarvestEffect>().Value;
	}

	public ISetTeleControl Data1AsISetTeleControl()
	{
		return this.Data1<ISetTeleControl>().Value;
	}

	public IMowingTowerGotoNextFloor Data1AsIMowingTowerGotoNextFloor()
	{
		return this.Data1<IMowingTowerGotoNextFloor>().Value;
	}

	public ISlashAndTowerGotoNextFloor Data1AsISlashAndTowerGotoNextFloor()
	{
		return this.Data1<ISlashAndTowerGotoNextFloor>().Value;
	}

	public IRoleTowerGotoNextFloor Data1AsIRoleTowerGotoNextFloor()
	{
		return this.Data1<IRoleTowerGotoNextFloor>().Value;
	}

	public IVehicleEnter Data1AsIVehicleEnter()
	{
		return this.Data1<IVehicleEnter>().Value;
	}

	public IEnterNpcVehicle Data1AsIEnterNpcVehicle()
	{
		return this.Data1<IEnterNpcVehicle>().Value;
	}

	public IVehicleExitPlayer Data1AsIVehicleExitPlayer()
	{
		return this.Data1<IVehicleExitPlayer>().Value;
	}

	public IVehicleExitNpc Data1AsIVehicleExitNpc()
	{
		return this.Data1<IVehicleExitNpc>().Value;
	}

	public ITeleportVehicle Data1AsITeleportVehicle()
	{
		return this.Data1<ITeleportVehicle>().Value;
	}

	public IClientTeleportVehicle Data1AsIClientTeleportVehicle()
	{
		return this.Data1<IClientTeleportVehicle>().Value;
	}

	public IVehiclePlayPassengerVoice Data1AsIVehiclePlayPassengerVoice()
	{
		return this.Data1<IVehiclePlayPassengerVoice>().Value;
	}

	public IVehicleWaterfallClimbing Data1AsIVehicleWaterfallClimbing()
	{
		return this.Data1<IVehicleWaterfallClimbing>().Value;
	}

	public ITeleportToAndEnterVehicle Data1AsITeleportToAndEnterVehicle()
	{
		return this.Data1<ITeleportToAndEnterVehicle>().Value;
	}

	public IVehicleMoveWithPathLine Data1AsIVehicleMoveWithPathLine()
	{
		return this.Data1<IVehicleMoveWithPathLine>().Value;
	}

	public IVehicleSprint Data1AsIVehicleSprint()
	{
		return this.Data1<IVehicleSprint>().Value;
	}

	public IOpenQteAction Data1AsIOpenQteAction()
	{
		return this.Data1<IOpenQteAction>().Value;
	}

	public IPlayerInput Data1AsIPlayerInput()
	{
		return this.Data1<IPlayerInput>().Value;
	}

	public IPreloadAction Data1AsIPreloadAction()
	{
		return this.Data1<IPreloadAction>().Value;
	}

	public IRemovePreloadResourceAction Data1AsIRemovePreloadResourceAction()
	{
		return this.Data1<IRemovePreloadResourceAction>().Value;
	}

	public IExecAlertSystemAction Data1AsIExecAlertSystemAction()
	{
		return this.Data1<IExecAlertSystemAction>().Value;
	}

	public ISetSpineAnimation Data1AsISetSpineAnimation()
	{
		return this.Data1<ISetSpineAnimation>().Value;
	}

	public IChangeEntityCamp Data1AsIChangeEntityCamp()
	{
		return this.Data1<IChangeEntityCamp>().Value;
	}

	public IRecordDungeonEvent Data1AsIRecordDungeonEvent()
	{
		return this.Data1<IRecordDungeonEvent>().Value;
	}

	public IDangoAbyssGotoNextFloor Data1AsIDangoAbyssGotoNextFloor()
	{
		return this.Data1<IDangoAbyssGotoNextFloor>().Value;
	}

	public IDangoAbyssCreateRewardTreasureBox Data1AsIDangoAbyssCreateRewardTreasureBox()
	{
		return this.Data1<IDangoAbyssCreateRewardTreasureBox>().Value;
	}

	public IDangoAbyssActivatePortal Data1AsIDangoAbyssActivatePortal()
	{
		return this.Data1<IDangoAbyssActivatePortal>().Value;
	}

	public IDangoAbyssReceiveReward Data1AsIDangoAbyssReceiveReward()
	{
		return this.Data1<IDangoAbyssReceiveReward>().Value;
	}

	public IRoverRogueActivate Data1AsIRoverRogueActivate()
	{
		return this.Data1<IRoverRogueActivate>().Value;
	}

	public IRoverRogueRoomFinish Data1AsIRoverRogueRoomFinish()
	{
		return this.Data1<IRoverRogueRoomFinish>().Value;
	}

	public IRoverRogueCreateRoomReward Data1AsIRoverRogueCreateRoomReward()
	{
		return this.Data1<IRoverRogueCreateRoomReward>().Value;
	}

	public IGuestOperateUiAnimation Data1AsIGuestOperateUiAnimation()
	{
		return this.Data1<IGuestOperateUiAnimation>().Value;
	}

	public ISlideRailStart Data1AsISlideRailStart()
	{
		return this.Data1<ISlideRailStart>().Value;
	}

	public ISlideRailEnd Data1AsISlideRailEnd()
	{
		return this.Data1<ISlideRailEnd>().Value;
	}

	public ISlidePerformStart Data1AsISlidePerformStart()
	{
		return this.Data1<ISlidePerformStart>().Value;
	}

	public IBvbSendSystemEvent Data1AsIBvbSendSystemEvent()
	{
		return this.Data1<IBvbSendSystemEvent>().Value;
	}

	public IBvbSendAiEvent Data1AsIBvbSendAiEvent()
	{
		return this.Data1<IBvbSendAiEvent>().Value;
	}

	public IBvbPlayDialog Data1AsIBvbPlayDialog()
	{
		return this.Data1<IBvbPlayDialog>().Value;
	}

	public IBvbPlayerOperationConstraint Data1AsIBvbPlayerOperationConstraint()
	{
		return this.Data1<IBvbPlayerOperationConstraint>().Value;
	}

	public IBvbSkipChallenge Data1AsIBvbSkipChallenge()
	{
		return this.Data1<IBvbSkipChallenge>().Value;
	}

	public IActiveAntiGravitySafePoint Data1AsIActiveAntiGravitySafePoint()
	{
		return this.Data1<IActiveAntiGravitySafePoint>().Value;
	}

	public ISummonEntity Data1AsISummonEntity()
	{
		return this.Data1<ISummonEntity>().Value;
	}

	public IDestroySummonedEntities Data1AsIDestroySummonedEntities()
	{
		return this.Data1<IDestroySummonedEntities>().Value;
	}

	public ISetupMoraleSystem Data1AsISetupMoraleSystem()
	{
		return this.Data1<ISetupMoraleSystem>().Value;
	}

	public IGiantToggleModel Data1AsIGiantToggleModel()
	{
		return this.Data1<IGiantToggleModel>().Value;
	}

	public IGiantTriggerResponse Data1AsIGiantTriggerResponse()
	{
		return this.Data1<IGiantTriggerResponse>().Value;
	}

	public IActivateGiantTotalProgressNode Data1AsIActivateGiantTotalProgressNode()
	{
		return this.Data1<IActivateGiantTotalProgressNode>().Value;
	}

	public IRunActorCustomEvent Data1AsIRunActorCustomEvent()
	{
		return this.Data1<IRunActorCustomEvent>().Value;
	}

	public ITriggerSpecificScanEffect Data1AsITriggerSpecificScanEffect()
	{
		return this.Data1<ITriggerSpecificScanEffect>().Value;
	}

	public ISendClientEvent Data1AsISendClientEvent()
	{
		return this.Data1<ISendClientEvent>().Value;
	}

	public IScanEnrichmentArea Data1AsIScanEnrichmentArea()
	{
		return this.Data1<IScanEnrichmentArea>().Value;
	}

	public IRequestSystemFunction Data1AsIRequestSystemFunction()
	{
		return this.Data1<IRequestSystemFunction>().Value;
	}

	public IReignsSetPropertyVisible Data1AsIReignsSetPropertyVisible()
	{
		return this.Data1<IReignsSetPropertyVisible>().Value;
	}

	public IReignsChangeBackground Data1AsIReignsChangeBackground()
	{
		return this.Data1<IReignsChangeBackground>().Value;
	}

	public IReignsSetUiEffect Data1AsIReignsSetUiEffect()
	{
		return this.Data1<IReignsSetUiEffect>().Value;
	}

	public IReignsChangePlayerName Data1AsIReignsChangePlayerName()
	{
		return this.Data1<IReignsChangePlayerName>().Value;
	}

	public IReignsCallCard Data1AsIReignsCallCard()
	{
		return this.Data1<IReignsCallCard>().Value;
	}

	public IReignsTriggerGuide Data1AsIReignsTriggerGuide()
	{
		return this.Data1<IReignsTriggerGuide>().Value;
	}

	public IReignsAddBuff Data1AsIReignsAddBuff()
	{
		return this.Data1<IReignsAddBuff>().Value;
	}

	public IReignsCheckSettle Data1AsIReignsCheckSettle()
	{
		return this.Data1<IReignsCheckSettle>().Value;
	}

	public ISetNpcGroupPerform Data1AsISetNpcGroupPerform()
	{
		return this.Data1<ISetNpcGroupPerform>().Value;
	}

	public IRemoveNpcGroupPerform Data1AsIRemoveNpcGroupPerform()
	{
		return this.Data1<IRemoveNpcGroupPerform>().Value;
	}

	public IEnableEntityLookAt Data1AsIEnableEntityLookAt()
	{
		return this.Data1<IEnableEntityLookAt>().Value;
	}

	public IDisableEntityLookAt Data1AsIDisableEntityLookAt()
	{
		return this.Data1<IDisableEntityLookAt>().Value;
	}

	public IOverrideAiBehaviorTree Data1AsIOverrideAiBehaviorTree()
	{
		return this.Data1<IOverrideAiBehaviorTree>().Value;
	}

	public IRestoreAiBehaviorTree Data1AsIRestoreAiBehaviorTree()
	{
		return this.Data1<IRestoreAiBehaviorTree>().Value;
	}

	public IFlowDefineNpcGroupPerform Data1AsIFlowDefineNpcGroupPerform()
	{
		return this.Data1<IFlowDefineNpcGroupPerform>().Value;
	}

	public ISeqEventAddTagToSelf Data1AsISeqEventAddTagToSelf()
	{
		return this.Data1<ISeqEventAddTagToSelf>().Value;
	}

	public ISeqEventFireBullet Data1AsISeqEventFireBullet()
	{
		return this.Data1<ISeqEventFireBullet>().Value;
	}

	public ITrapDefenseChangeMiniMap Data1AsITrapDefenseChangeMiniMap()
	{
		return this.Data1<ITrapDefenseChangeMiniMap>().Value;
	}

	public ITrapDefensePlayerOperationConstraint Data1AsITrapDefensePlayerOperationConstraint()
	{
		return this.Data1<ITrapDefensePlayerOperationConstraint>().Value;
	}

	public IHonamiStoryInteractPickUp Data1AsIHonamiStoryInteractPickUp()
	{
		return this.Data1<IHonamiStoryInteractPickUp>().Value;
	}

	public IHonamiStoryReceiveCorruptedChestReward Data1AsIHonamiStoryReceiveCorruptedChestReward()
	{
		return this.Data1<IHonamiStoryReceiveCorruptedChestReward>().Value;
	}

	public IHonamiStoryActivateSafeEvacuation Data1AsIHonamiStoryActivateSafeEvacuation()
	{
		return this.Data1<IHonamiStoryActivateSafeEvacuation>().Value;
	}

	public IHonamiStorySetFormation Data1AsIHonamiStorySetFormation()
	{
		return this.Data1<IHonamiStorySetFormation>().Value;
	}

	public IHonamiStoryGetItem Data1AsIHonamiStoryGetItem()
	{
		return this.Data1<IHonamiStoryGetItem>().Value;
	}

	public IInfrActivityUpgradeInfrastructure Data1AsIInfrActivityUpgradeInfrastructure()
	{
		return this.Data1<IInfrActivityUpgradeInfrastructure>().Value;
	}

	public IPlayWalkingOverlayMontage Data1AsIPlayWalkingOverlayMontage()
	{
		return this.Data1<IPlayWalkingOverlayMontage>().Value;
	}

	public IEnableKey4Func Data1AsIEnableKey4Func()
	{
		return this.Data1<IEnableKey4Func>().Value;
	}

	public IChangeNpcAbpState Data1AsIChangeNpcAbpState()
	{
		return this.Data1<IChangeNpcAbpState>().Value;
	}

	public IOverrideAbpAnimScheme Data1AsIOverrideAbpAnimScheme()
	{
		return this.Data1<IOverrideAbpAnimScheme>().Value;
	}

	public ICloseWalkingOverlayMontage Data1AsICloseWalkingOverlayMontage()
	{
		return this.Data1<ICloseWalkingOverlayMontage>().Value;
	}

	public ISetMotorSpeed Data1AsISetMotorSpeed()
	{
		return this.Data1<ISetMotorSpeed>().Value;
	}

	public IVehicleSetSpeedImmediately Data1AsIVehicleSetSpeedImmediately()
	{
		return this.Data1<IVehicleSetSpeedImmediately>().Value;
	}

	public IStartMotorCruise Data1AsIStartMotorCruise()
	{
		return this.Data1<IStartMotorCruise>().Value;
	}

	public IStopMotorCruise Data1AsIStopMotorCruise()
	{
		return this.Data1<IStopMotorCruise>().Value;
	}

	public IDriveMotorInSpecConfig Data1AsIDriveMotorInSpecConfig()
	{
		return this.Data1<IDriveMotorInSpecConfig>().Value;
	}

	public IMotorSoarInWindField Data1AsIMotorSoarInWindField()
	{
		return this.Data1<IMotorSoarInWindField>().Value;
	}

	public ISetSkillBtnEffect Data1AsISetSkillBtnEffect()
	{
		return this.Data1<ISetSkillBtnEffect>().Value;
	}

	public ICollectSunSpirit Data1AsICollectSunSpirit()
	{
		return this.Data1<ICollectSunSpirit>().Value;
	}

	public IPerformSunSpiritGearRoundTrip Data1AsIPerformSunSpiritGearRoundTrip()
	{
		return this.Data1<IPerformSunSpiritGearRoundTrip>().Value;
	}

	public ITriggerDeadeyeMode Data1AsITriggerDeadeyeMode()
	{
		return this.Data1<ITriggerDeadeyeMode>().Value;
	}

	public ITriggerSystemRandomPlot Data1AsITriggerSystemRandomPlot()
	{
		return this.Data1<ITriggerSystemRandomPlot>().Value;
	}

	public ISetAudioEnable Data1AsISetAudioEnable()
	{
		return this.Data1<ISetAudioEnable>().Value;
	}

	public IPhoneSystemInteract Data1AsIPhoneSystemInteract()
	{
		return this.Data1<IPhoneSystemInteract>().Value;
	}

	public IRollBlockGetReward Data1AsIRollBlockGetReward()
	{
		return this.Data1<IRollBlockGetReward>().Value;
	}

	public IEnterMovieMode Data1AsIEnterMovieMode()
	{
		return this.Data1<IEnterMovieMode>().Value;
	}

	public IExitMovieMode Data1AsIExitMovieMode()
	{
		return this.Data1<IExitMovieMode>().Value;
	}

	public IStartRoadNetworkNavigation Data1AsIStartRoadNetworkNavigation()
	{
		return this.Data1<IStartRoadNetworkNavigation>().Value;
	}

	public ISetWayOccupancyState Data1AsISetWayOccupancyState()
	{
		return this.Data1<ISetWayOccupancyState>().Value;
	}

	public IEnterPatrolState Data1AsIEnterPatrolState()
	{
		return this.Data1<IEnterPatrolState>().Value;
	}

	public IPerformAiHideSelf Data1AsIPerformAiHideSelf()
	{
		return this.Data1<IPerformAiHideSelf>().Value;
	}

	public ISendSceneActorEvent Data1AsISendSceneActorEvent()
	{
		return this.Data1<ISendSceneActorEvent>().Value;
	}

	public IExecBpActorFunc Data1AsIExecBpActorFunc()
	{
		return this.Data1<IExecBpActorFunc>().Value;
	}

	public IResetPlayerPosWithPresentation Data1AsIResetPlayerPosWithPresentation()
	{
		return this.Data1<IResetPlayerPosWithPresentation>().Value;
	}

	public IDrinksRollRoleRequirement Data1AsIDrinksRollRoleRequirement()
	{
		return this.Data1<IDrinksRollRoleRequirement>().Value;
	}

	public ISetBlendAnim Data1AsISetBlendAnim()
	{
		return this.Data1<ISetBlendAnim>().Value;
	}

	public IReportTrackingEvent Data1AsIReportTrackingEvent()
	{
		return this.Data1<IReportTrackingEvent>().Value;
	}

	public ITetrisThrowBlock Data1AsITetrisThrowBlock()
	{
		return this.Data1<ITetrisThrowBlock>().Value;
	}

	public ITetrisGameComplete Data1AsITetrisGameComplete()
	{
		return this.Data1<ITetrisGameComplete>().Value;
	}

	public ITetrisTriggerDelayFall Data1AsITetrisTriggerDelayFall()
	{
		return this.Data1<ITetrisTriggerDelayFall>().Value;
	}

	public IBossPilingRandomBuff Data1AsIBossPilingRandomBuff()
	{
		return this.Data1<IBossPilingRandomBuff>().Value;
	}

	public IBossPilingEnterNextInst Data1AsIBossPilingEnterNextInst()
	{
		return this.Data1<IBossPilingEnterNextInst>().Value;
	}

	public IOpenQuickHackSystem Data1AsIOpenQuickHackSystem()
	{
		return this.Data1<IOpenQuickHackSystem>().Value;
	}

	public IDollGrabItemDelivery Data1AsIDollGrabItemDelivery()
	{
		return this.Data1<IDollGrabItemDelivery>().Value;
	}

	public ISheriffUnlockClue Data1AsISheriffUnlockClue()
	{
		return this.Data1<ISheriffUnlockClue>().Value;
	}

	public ISheriffUnlockProgress Data1AsISheriffUnlockProgress()
	{
		return this.Data1<ISheriffUnlockProgress>().Value;
	}

	public ISheriffChangeCriminalState Data1AsISheriffChangeCriminalState()
	{
		return this.Data1<ISheriffChangeCriminalState>().Value;
	}

	public ISheriffChangeCriminalIdentity Data1AsISheriffChangeCriminalIdentity()
	{
		return this.Data1<ISheriffChangeCriminalIdentity>().Value;
	}

	public ISheriffUnlockEnding Data1AsISheriffUnlockEnding()
	{
		return this.Data1<ISheriffUnlockEnding>().Value;
	}

	public ISetTargetElementalAbility Data1AsISetTargetElementalAbility()
	{
		return this.Data1<ISetTargetElementalAbility>().Value;
	}

	public IToggleEntityElementalAbility Data1AsIToggleEntityElementalAbility()
	{
		return this.Data1<IToggleEntityElementalAbility>().Value;
	}

	public ICaptureElementalBox Data1AsICaptureElementalBox()
	{
		return this.Data1<ICaptureElementalBox>().Value;
	}

	public IChangeElementalBoxState Data1AsIChangeElementalBoxState()
	{
		return this.Data1<IChangeElementalBoxState>().Value;
	}

	public ISetElementalBoxToTarget Data1AsISetElementalBoxToTarget()
	{
		return this.Data1<ISetElementalBoxToTarget>().Value;
	}

	public ISeasonWeatherSetRotationLock Data1AsISeasonWeatherSetRotationLock()
	{
		return this.Data1<ISeasonWeatherSetRotationLock>().Value;
	}

	public ISeasonWeatherChangeTo Data1AsISeasonWeatherChangeTo()
	{
		return this.Data1<ISeasonWeatherChangeTo>().Value;
	}

	public ISeasonWeatherUnlockSpecial Data1AsISeasonWeatherUnlockSpecial()
	{
		return this.Data1<ISeasonWeatherUnlockSpecial>().Value;
	}

	public IHandBookModifySystemProgress Data1AsIHandBookModifySystemProgress()
	{
		return this.Data1<IHandBookModifySystemProgress>().Value;
	}

	public IClientExecEntityPrefabAction Data1AsIClientExecEntityPrefabAction()
	{
		return this.Data1<IClientExecEntityPrefabAction>().Value;
	}

	public ILiveSetUi Data1AsILiveSetUi()
	{
		return this.Data1<ILiveSetUi>().Value;
	}

	public ILiveSetDanmaku Data1AsILiveSetDanmaku()
	{
		return this.Data1<ILiveSetDanmaku>().Value;
	}

	public ILiveSetParam Data1AsILiveSetParam()
	{
		return this.Data1<ILiveSetParam>().Value;
	}

	public ILiveSetSc Data1AsILiveSetSc()
	{
		return this.Data1<ILiveSetSc>().Value;
	}

	public static Offset<IActionParams_Union> CreateIActionParams_Union(FlatBufferBuilder builder, byte union_index = 0, IActionParams_Union_0 data_0_type = IActionParams_Union_0.NONE, int data_0Offset = 0, IActionParams_Union_1 data_1_type = IActionParams_Union_1.NONE, int data_1Offset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddData1(builder, data_1Offset);
		AddData0(builder, data_0Offset);
		AddData1Type(builder, data_1_type);
		AddData0Type(builder, data_0_type);
		AddUnionIndex(builder, union_index);
		return EndIActionParams_Union(builder);
	}

	public static void StartIActionParams_Union(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddUnionIndex(FlatBufferBuilder builder, byte unionIndex)
	{
		builder.AddByte(0, unionIndex, (byte)0);
	}

	public static void AddData0Type(FlatBufferBuilder builder, IActionParams_Union_0 data0Type)
	{
		builder.AddByte(1, (byte)data0Type, (byte)0);
	}

	public static void AddData0(FlatBufferBuilder builder, int data0Offset)
	{
		builder.AddOffset(2, data0Offset, 0);
	}

	public static void AddData1Type(FlatBufferBuilder builder, IActionParams_Union_1 data1Type)
	{
		builder.AddByte(3, (byte)data1Type, (byte)0);
	}

	public static void AddData1(FlatBufferBuilder builder, int data1Offset)
	{
		builder.AddOffset(4, data1Offset, 0);
	}

	public static Offset<IActionParams_Union> EndIActionParams_Union(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionParams_Union>(builder.EndTable());
	}

	public IActionParams_UnionT UnPack()
	{
		IActionParams_UnionT actionParams_UnionT = new IActionParams_UnionT();
		UnPackTo(actionParams_UnionT);
		return actionParams_UnionT;
	}

	public void UnPackTo(IActionParams_UnionT _o)
	{
		_o.UnionIndex = UnionIndex;
		_o.Data0 = new IActionParams_Union_0Union();
		_o.Data0.Type = Data0Type;
		switch (Data0Type)
		{
		case IActionParams_Union_0.IActionParams:
			_o.Data0.Value = (this.Data0<IActionParams>().HasValue ? this.Data0<IActionParams>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IInvoke:
			_o.Data0.Value = (this.Data0<IInvoke>().HasValue ? this.Data0<IInvoke>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IInteract:
			_o.Data0.Value = (this.Data0<IInteract>().HasValue ? this.Data0<IInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFinishCondition:
			_o.Data0.Value = (this.Data0<IFinishCondition>().HasValue ? this.Data0<IFinishCondition>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IGetRewardByInteract:
			_o.Data0.Value = (this.Data0<IGetRewardByInteract>().HasValue ? this.Data0<IGetRewardByInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IWaitUntilLevelSequenceReachMark:
			_o.Data0.Value = (this.Data0<IWaitUntilLevelSequenceReachMark>().HasValue ? this.Data0<IWaitUntilLevelSequenceReachMark>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClearEntityVisibleTag:
			_o.Data0.Value = (this.Data0<IClearEntityVisibleTag>().HasValue ? this.Data0<IClearEntityVisibleTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetEntityPos:
			_o.Data0.Value = (this.Data0<ISetEntityPos>().HasValue ? this.Data0<ISetEntityPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IResetEntityPos:
			_o.Data0.Value = (this.Data0<IResetEntityPos>().HasValue ? this.Data0<IResetEntityPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IServerSetPlayerPos:
			_o.Data0.Value = (this.Data0<IServerSetPlayerPos>().HasValue ? this.Data0<IServerSetPlayerPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFixTeleControllerPos:
			_o.Data0.Value = (this.Data0<IFixTeleControllerPos>().HasValue ? this.Data0<IFixTeleControllerPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFixTeleControllerResetPos:
			_o.Data0.Value = (this.Data0<IFixTeleControllerResetPos>().HasValue ? this.Data0<IFixTeleControllerResetPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFixFoundationRelation:
			_o.Data0.Value = (this.Data0<IFixFoundationRelation>().HasValue ? this.Data0<IFixFoundationRelation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITraceCurrentQuest:
			_o.Data0.Value = (this.Data0<ITraceCurrentQuest>().HasValue ? this.Data0<ITraceCurrentQuest>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFixShowTargetRange:
			_o.Data0.Value = (this.Data0<IFixShowTargetRange>().HasValue ? this.Data0<IFixShowTargetRange>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFixGetItem:
			_o.Data0.Value = (this.Data0<IFixGetItem>().HasValue ? this.Data0<IFixGetItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ILog:
			_o.Data0.Value = (this.Data0<ILog>().HasValue ? this.Data0<ILog>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowMessage:
			_o.Data0.Value = (this.Data0<IShowMessage>().HasValue ? this.Data0<IShowMessage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPrompt:
			_o.Data0.Value = (this.Data0<IPrompt>().HasValue ? this.Data0<IPrompt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISendNpcMail:
			_o.Data0.Value = (this.Data0<ISendNpcMail>().HasValue ? this.Data0<ISendNpcMail>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAdjustTodTime:
			_o.Data0.Value = (this.Data0<IAdjustTodTime>().HasValue ? this.Data0<IAdjustTodTime>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetAreaTimeState:
			_o.Data0.Value = (this.Data0<ISetAreaTimeState>().HasValue ? this.Data0<ISetAreaTimeState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetTimeScale:
			_o.Data0.Value = (this.Data0<ISetTimeScale>().HasValue ? this.Data0<ISetTimeScale>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IJumpTalk:
			_o.Data0.Value = (this.Data0<IJumpTalk>().HasValue ? this.Data0<IJumpTalk>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetHeadIconVisible:
			_o.Data0.Value = (this.Data0<ISetHeadIconVisible>().HasValue ? this.Data0<ISetHeadIconVisible>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayMontage:
			_o.Data0.Value = (this.Data0<IPlayMontage>().HasValue ? this.Data0<IPlayMontage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAvgPlayRoleAction:
			_o.Data0.Value = (this.Data0<IAvgPlayRoleAction>().HasValue ? this.Data0<IAvgPlayRoleAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAvgMoveRole:
			_o.Data0.Value = (this.Data0<IAvgMoveRole>().HasValue ? this.Data0<IAvgMoveRole>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAvgFocusRole:
			_o.Data0.Value = (this.Data0<IAvgFocusRole>().HasValue ? this.Data0<IAvgFocusRole>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAvgShakeUi:
			_o.Data0.Value = (this.Data0<IAvgShakeUi>().HasValue ? this.Data0<IAvgShakeUi>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyDynamicEntities:
			_o.Data0.Value = (this.Data0<IDestroyDynamicEntities>().HasValue ? this.Data0<IDestroyDynamicEntities>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IActorLookAt:
			_o.Data0.Value = (this.Data0<IActorLookAt>().HasValue ? this.Data0<IActorLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IActorTurnTo:
			_o.Data0.Value = (this.Data0<IActorTurnTo>().HasValue ? this.Data0<IActorTurnTo>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowTalk:
			_o.Data0.Value = (this.Data0<IShowTalk>().HasValue ? this.Data0<IShowTalk>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFinishTalk:
			_o.Data0.Value = (this.Data0<IFinishTalk>().HasValue ? this.Data0<IFinishTalk>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowCenterText:
			_o.Data0.Value = (this.Data0<IShowCenterText>().HasValue ? this.Data0<IShowCenterText>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFinishState:
			_o.Data0.Value = (this.Data0<IFinishState>().HasValue ? this.Data0<IFinishState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeState:
			_o.Data0.Value = (this.Data0<IChangeState>().HasValue ? this.Data0<IChangeState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeBehaviorState:
			_o.Data0.Value = (this.Data0<IChangeBehaviorState>().HasValue ? this.Data0<IChangeBehaviorState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetBehaviorIsPaused:
			_o.Data0.Value = (this.Data0<ISetBehaviorIsPaused>().HasValue ? this.Data0<ISetBehaviorIsPaused>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeRandomState:
			_o.Data0.Value = (this.Data0<IChangeRandomState>().HasValue ? this.Data0<IChangeRandomState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeActorState:
			_o.Data0.Value = (this.Data0<IChangeActorState>().HasValue ? this.Data0<IChangeActorState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeOtherState:
			_o.Data0.Value = (this.Data0<IChangeOtherState>().HasValue ? this.Data0<IChangeOtherState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetCameraMode:
			_o.Data0.Value = (this.Data0<ISetCameraMode>().HasValue ? this.Data0<ISetCameraMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IModifySceneUiSubtitle:
			_o.Data0.Value = (this.Data0<IModifySceneUiSubtitle>().HasValue ? this.Data0<IModifySceneUiSubtitle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetPlotMode:
			_o.Data0.Value = (this.Data0<ISetPlotMode>().HasValue ? this.Data0<ISetPlotMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlaySequenceData:
			_o.Data0.Value = (this.Data0<IPlaySequenceData>().HasValue ? this.Data0<IPlaySequenceData>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayCustomSequence:
			_o.Data0.Value = (this.Data0<IPlayCustomSequence>().HasValue ? this.Data0<IPlayCustomSequence>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayMovie:
			_o.Data0.Value = (this.Data0<IPlayMovie>().HasValue ? this.Data0<IPlayMovie>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayEffect:
			_o.Data0.Value = (this.Data0<IPlayEffect>().HasValue ? this.Data0<IPlayEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayEffect2:
			_o.Data0.Value = (this.Data0<IPlayEffect2>().HasValue ? this.Data0<IPlayEffect2>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayCommonEffect:
			_o.Data0.Value = (this.Data0<IPlayCommonEffect>().HasValue ? this.Data0<IPlayCommonEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayScreenEffect:
			_o.Data0.Value = (this.Data0<IPlayScreenEffect>().HasValue ? this.Data0<IPlayScreenEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISwitchEffectState:
			_o.Data0.Value = (this.Data0<ISwitchEffectState>().HasValue ? this.Data0<ISwitchEffectState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayDissolveEffect:
			_o.Data0.Value = (this.Data0<IPlayDissolveEffect>().HasValue ? this.Data0<IPlayDissolveEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayMpcEffect:
			_o.Data0.Value = (this.Data0<IPlayMpcEffect>().HasValue ? this.Data0<IPlayMpcEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveEffect:
			_o.Data0.Value = (this.Data0<IRemoveEffect>().HasValue ? this.Data0<IRemoveEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IWait:
			_o.Data0.Value = (this.Data0<IWait>().HasValue ? this.Data0<IWait>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IMoveToPosA:
			_o.Data0.Value = (this.Data0<IMoveToPosA>().HasValue ? this.Data0<IMoveToPosA>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetMoveSpeed:
			_o.Data0.Value = (this.Data0<ISetMoveSpeed>().HasValue ? this.Data0<ISetMoveSpeed>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetPosA:
			_o.Data0.Value = (this.Data0<ISetPosA>().HasValue ? this.Data0<ISetPosA>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFaceToPos:
			_o.Data0.Value = (this.Data0<IFaceToPos>().HasValue ? this.Data0<IFaceToPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISpawnChild:
			_o.Data0.Value = (this.Data0<ISpawnChild>().HasValue ? this.Data0<ISpawnChild>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISimpleMove:
			_o.Data0.Value = (this.Data0<ISimpleMove>().HasValue ? this.Data0<ISimpleMove>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetNumberVar:
			_o.Data0.Value = (this.Data0<ISetNumberVar>().HasValue ? this.Data0<ISetNumberVar>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISyncVarToActorState:
			_o.Data0.Value = (this.Data0<ISyncVarToActorState>().HasValue ? this.Data0<ISyncVarToActorState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDoCalculate:
			_o.Data0.Value = (this.Data0<IDoCalculate>().HasValue ? this.Data0<IDoCalculate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICallByCondition:
			_o.Data0.Value = (this.Data0<ICallByCondition>().HasValue ? this.Data0<ICallByCondition>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICallFunction:
			_o.Data0.Value = (this.Data0<ICallFunction>().HasValue ? this.Data0<ICallFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddFlowInteractOption:
			_o.Data0.Value = (this.Data0<IAddFlowInteractOption>().HasValue ? this.Data0<IAddFlowInteractOption>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveFlowInteractOption:
			_o.Data0.Value = (this.Data0<IRemoveFlowInteractOption>().HasValue ? this.Data0<IRemoveFlowInteractOption>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeInteractOptionText:
			_o.Data0.Value = (this.Data0<IChangeInteractOptionText>().HasValue ? this.Data0<IChangeInteractOptionText>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISpawnEntity:
			_o.Data0.Value = (this.Data0<ISpawnEntity>().HasValue ? this.Data0<ISpawnEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyAllChild:
			_o.Data0.Value = (this.Data0<IDestroyAllChild>().HasValue ? this.Data0<IDestroyAllChild>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyEntity:
			_o.Data0.Value = (this.Data0<IDestroyEntity>().HasValue ? this.Data0<IDestroyEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayFlow:
			_o.Data0.Value = (this.Data0<IPlayFlow>().HasValue ? this.Data0<IPlayFlow>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IBubbleData:
			_o.Data0.Value = (this.Data0<IBubbleData>().HasValue ? this.Data0<IBubbleData>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayerLookAt:
			_o.Data0.Value = (this.Data0<IPlayerLookAt>().HasValue ? this.Data0<IPlayerLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEntityLookAt:
			_o.Data0.Value = (this.Data0<IEntityLookAt>().HasValue ? this.Data0<IEntityLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICharacterLookAt:
			_o.Data0.Value = (this.Data0<ICharacterLookAt>().HasValue ? this.Data0<ICharacterLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayerLookTowards:
			_o.Data0.Value = (this.Data0<IPlayerLookTowards>().HasValue ? this.Data0<IPlayerLookTowards>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEntityTurnTo:
			_o.Data0.Value = (this.Data0<IEntityTurnTo>().HasValue ? this.Data0<IEntityTurnTo>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICameraLookAt:
			_o.Data0.Value = (this.Data0<ICameraLookAt>().HasValue ? this.Data0<ICameraLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IStopCameraLookAt:
			_o.Data0.Value = (this.Data0<IStopCameraLookAt>().HasValue ? this.Data0<IStopCameraLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetVar:
			_o.Data0.Value = (this.Data0<ISetVar>().HasValue ? this.Data0<ISetVar>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetActorVar:
			_o.Data0.Value = (this.Data0<ISetActorVar>().HasValue ? this.Data0<ISetActorVar>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICalculateVar:
			_o.Data0.Value = (this.Data0<ICalculateVar>().HasValue ? this.Data0<ICalculateVar>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRandomVar:
			_o.Data0.Value = (this.Data0<IRandomVar>().HasValue ? this.Data0<IRandomVar>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IGuideTrigger:
			_o.Data0.Value = (this.Data0<IGuideTrigger>().HasValue ? this.Data0<IGuideTrigger>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICompleteGuide:
			_o.Data0.Value = (this.Data0<ICompleteGuide>().HasValue ? this.Data0<ICompleteGuide>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IGetItem:
			_o.Data0.Value = (this.Data0<IGetItem>().HasValue ? this.Data0<IGetItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyQuestItem:
			_o.Data0.Value = (this.Data0<IDestroyQuestItem>().HasValue ? this.Data0<IDestroyQuestItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAwakeEntity:
			_o.Data0.Value = (this.Data0<IAwakeEntity>().HasValue ? this.Data0<IAwakeEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetEntityVisible:
			_o.Data0.Value = (this.Data0<ISetEntityVisible>().HasValue ? this.Data0<ISetEntityVisible>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetEntityClientVisible:
			_o.Data0.Value = (this.Data0<ISetEntityClientVisible>().HasValue ? this.Data0<ISetEntityClientVisible>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetEntityClientVisibleSave:
			_o.Data0.Value = (this.Data0<ISetEntityClientVisibleSave>().HasValue ? this.Data0<ISetEntityClientVisibleSave>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ILockEntity:
			_o.Data0.Value = (this.Data0<ILockEntity>().HasValue ? this.Data0<ILockEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUnlockEntity:
			_o.Data0.Value = (this.Data0<IUnlockEntity>().HasValue ? this.Data0<IUnlockEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICompleteChildQuest:
			_o.Data0.Value = (this.Data0<ICompleteChildQuest>().HasValue ? this.Data0<ICompleteChildQuest>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAcceptCurrentQuest:
			_o.Data0.Value = (this.Data0<IAcceptCurrentQuest>().HasValue ? this.Data0<IAcceptCurrentQuest>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFinishDoInteract:
			_o.Data0.Value = (this.Data0<IFinishDoInteract>().HasValue ? this.Data0<IFinishDoInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IModifyEntityDecoration:
			_o.Data0.Value = (this.Data0<IModifyEntityDecoration>().HasValue ? this.Data0<IModifyEntityDecoration>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddBuffToEntity:
			_o.Data0.Value = (this.Data0<IAddBuffToEntity>().HasValue ? this.Data0<IAddBuffToEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddBuffToPlayer:
			_o.Data0.Value = (this.Data0<IAddBuffToPlayer>().HasValue ? this.Data0<IAddBuffToPlayer>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddBuffToFollowShooter:
			_o.Data0.Value = (this.Data0<IAddBuffToFollowShooter>().HasValue ? this.Data0<IAddBuffToFollowShooter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IOpenSystemBoard:
			_o.Data0.Value = (this.Data0<IOpenSystemBoard>().HasValue ? this.Data0<IOpenSystemBoard>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IOpenSystemFunction:
			_o.Data0.Value = (this.Data0<IOpenSystemFunction>().HasValue ? this.Data0<IOpenSystemFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeEntityState:
			_o.Data0.Value = (this.Data0<IChangeEntityState>().HasValue ? this.Data0<IChangeEntityState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeEntityStateDirectly:
			_o.Data0.Value = (this.Data0<IChangeEntityStateDirectly>().HasValue ? this.Data0<IChangeEntityStateDirectly>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeEntityStateBatchDirectly:
			_o.Data0.Value = (this.Data0<IChangeEntityStateBatchDirectly>().HasValue ? this.Data0<IChangeEntityStateBatchDirectly>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeEntityStateLoop:
			_o.Data0.Value = (this.Data0<IChangeEntityStateLoop>().HasValue ? this.Data0<IChangeEntityStateLoop>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeNpcPerformState:
			_o.Data0.Value = (this.Data0<IChangeNpcPerformState>().HasValue ? this.Data0<IChangeNpcPerformState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetForceLock:
			_o.Data0.Value = (this.Data0<ISetForceLock>().HasValue ? this.Data0<ISetForceLock>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetAreaState:
			_o.Data0.Value = (this.Data0<ISetAreaState>().HasValue ? this.Data0<ISetAreaState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetWuYinQuState:
			_o.Data0.Value = (this.Data0<ISetWuYinQuState>().HasValue ? this.Data0<ISetWuYinQuState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveBuffFromEntity:
			_o.Data0.Value = (this.Data0<IRemoveBuffFromEntity>().HasValue ? this.Data0<IRemoveBuffFromEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveBuffFromPlayer:
			_o.Data0.Value = (this.Data0<IRemoveBuffFromPlayer>().HasValue ? this.Data0<IRemoveBuffFromPlayer>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICollect:
			_o.Data0.Value = (this.Data0<ICollect>().HasValue ? this.Data0<ICollect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroy:
			_o.Data0.Value = (this.Data0<IDestroy>().HasValue ? this.Data0<IDestroy>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroySelf:
			_o.Data0.Value = (this.Data0<IDestroySelf>().HasValue ? this.Data0<IDestroySelf>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetPlayerMoveControl:
			_o.Data0.Value = (this.Data0<ISetPlayerMoveControl>().HasValue ? this.Data0<ISetPlayerMoveControl>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUnlockTeleportTrigger:
			_o.Data0.Value = (this.Data0<IUnlockTeleportTrigger>().HasValue ? this.Data0<IUnlockTeleportTrigger>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeTeamPosition:
			_o.Data0.Value = (this.Data0<IChangeTeamPosition>().HasValue ? this.Data0<IChangeTeamPosition>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClientChangeTeamPosition:
			_o.Data0.Value = (this.Data0<IClientChangeTeamPosition>().HasValue ? this.Data0<IClientChangeTeamPosition>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClaimLevelPlayReward:
			_o.Data0.Value = (this.Data0<IClaimLevelPlayReward>().HasValue ? this.Data0<IClaimLevelPlayReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClaimDynamicEntityReward:
			_o.Data0.Value = (this.Data0<IClaimDynamicEntityReward>().HasValue ? this.Data0<IClaimDynamicEntityReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClearFishingCabinInSaleItems:
			_o.Data0.Value = (this.Data0<IClearFishingCabinInSaleItems>().HasValue ? this.Data0<IClearFishingCabinInSaleItems>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAcceptFishingEntrust:
			_o.Data0.Value = (this.Data0<IAcceptFishingEntrust>().HasValue ? this.Data0<IAcceptFishingEntrust>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyFishingBoat:
			_o.Data0.Value = (this.Data0<IDestroyFishingBoat>().HasValue ? this.Data0<IDestroyFishingBoat>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITeleportDungeon:
			_o.Data0.Value = (this.Data0<ITeleportDungeon>().HasValue ? this.Data0<ITeleportDungeon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IStopUiScreenEffect:
			_o.Data0.Value = (this.Data0<IStopUiScreenEffect>().HasValue ? this.Data0<IStopUiScreenEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClaimDungeonReward:
			_o.Data0.Value = (this.Data0<IClaimDungeonReward>().HasValue ? this.Data0<IClaimDungeonReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISettlementDungeon:
			_o.Data0.Value = (this.Data0<ISettlementDungeon>().HasValue ? this.Data0<ISettlementDungeon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IExitDungeon:
			_o.Data0.Value = (this.Data0<IExitDungeon>().HasValue ? this.Data0<IExitDungeon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUnlockDungeonEntry:
			_o.Data0.Value = (this.Data0<IUnlockDungeonEntry>().HasValue ? this.Data0<IUnlockDungeonEntry>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFinishDungeon:
			_o.Data0.Value = (this.Data0<IFinishDungeon>().HasValue ? this.Data0<IFinishDungeon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetReviveRegion:
			_o.Data0.Value = (this.Data0<ISetReviveRegion>().HasValue ? this.Data0<ISetReviveRegion>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPromptQuestChapterUI:
			_o.Data0.Value = (this.Data0<IPromptQuestChapterUI>().HasValue ? this.Data0<IPromptQuestChapterUI>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFireBullet:
			_o.Data0.Value = (this.Data0<IFireBullet>().HasValue ? this.Data0<IFireBullet>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFireBulletEffect:
			_o.Data0.Value = (this.Data0<IFireBulletEffect>().HasValue ? this.Data0<IFireBulletEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetAssistCharacterPos:
			_o.Data0.Value = (this.Data0<ISetAssistCharacterPos>().HasValue ? this.Data0<ISetAssistCharacterPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetPlayerPos:
			_o.Data0.Value = (this.Data0<ISetPlayerPos>().HasValue ? this.Data0<ISetPlayerPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClientSetPlayerPos:
			_o.Data0.Value = (this.Data0<IClientSetPlayerPos>().HasValue ? this.Data0<IClientSetPlayerPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClientPreEnableSubLevels:
			_o.Data0.Value = (this.Data0<IClientPreEnableSubLevels>().HasValue ? this.Data0<IClientPreEnableSubLevels>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRogueGotoNextFloor:
			_o.Data0.Value = (this.Data0<IRogueGotoNextFloor>().HasValue ? this.Data0<IRogueGotoNextFloor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRogueSelectRoom:
			_o.Data0.Value = (this.Data0<IRogueSelectRoom>().HasValue ? this.Data0<IRogueSelectRoom>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRogueActivatePortal:
			_o.Data0.Value = (this.Data0<IRogueActivatePortal>().HasValue ? this.Data0<IRogueActivatePortal>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRogueReceiveReward:
			_o.Data0.Value = (this.Data0<IRogueReceiveReward>().HasValue ? this.Data0<IRogueReceiveReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeSelfEntityState:
			_o.Data0.Value = (this.Data0<IChangeSelfEntityState>().HasValue ? this.Data0<IChangeSelfEntityState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IInterludeActions:
			_o.Data0.Value = (this.Data0<IInterludeActions>().HasValue ? this.Data0<IInterludeActions>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddBuffToTriggeredEntity:
			_o.Data0.Value = (this.Data0<IAddBuffToTriggeredEntity>().HasValue ? this.Data0<IAddBuffToTriggeredEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveBuffToTriggeredEntity:
			_o.Data0.Value = (this.Data0<IRemoveBuffToTriggeredEntity>().HasValue ? this.Data0<IRemoveBuffToTriggeredEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDetectTrigger:
			_o.Data0.Value = (this.Data0<IDetectTrigger>().HasValue ? this.Data0<IDetectTrigger>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IItemFoundationMatch:
			_o.Data0.Value = (this.Data0<IItemFoundationMatch>().HasValue ? this.Data0<IItemFoundationMatch>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetBattleState:
			_o.Data0.Value = (this.Data0<ISetBattleState>().HasValue ? this.Data0<ISetBattleState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IExecBattleAction:
			_o.Data0.Value = (this.Data0<IExecBattleAction>().HasValue ? this.Data0<IExecBattleAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IExecClientMonsterNpcInteract:
			_o.Data0.Value = (this.Data0<IExecClientMonsterNpcInteract>().HasValue ? this.Data0<IExecClientMonsterNpcInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IExecClientBattleAction:
			_o.Data0.Value = (this.Data0<IExecClientBattleAction>().HasValue ? this.Data0<IExecClientBattleAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IWaitBattleCondition:
			_o.Data0.Value = (this.Data0<IWaitBattleCondition>().HasValue ? this.Data0<IWaitBattleCondition>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEnableHostility:
			_o.Data0.Value = (this.Data0<IEnableHostility>().HasValue ? this.Data0<IEnableHostility>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUnlockSystemItem:
			_o.Data0.Value = (this.Data0<IUnlockSystemItem>().HasValue ? this.Data0<IUnlockSystemItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClientUnlockAchievementSystemItem:
			_o.Data0.Value = (this.Data0<IClientUnlockAchievementSystemItem>().HasValue ? this.Data0<IClientUnlockAchievementSystemItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddPlayBubble:
			_o.Data0.Value = (this.Data0<IAddPlayBubble>().HasValue ? this.Data0<IAddPlayBubble>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayBubble:
			_o.Data0.Value = (this.Data0<IPlayBubble>().HasValue ? this.Data0<IPlayBubble>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClearPlayBubble:
			_o.Data0.Value = (this.Data0<IClearPlayBubble>().HasValue ? this.Data0<IClearPlayBubble>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IMoveWithSpline:
			_o.Data0.Value = (this.Data0<IMoveWithSpline>().HasValue ? this.Data0<IMoveWithSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.INewMoveWithSpline:
			_o.Data0.Value = (this.Data0<INewMoveWithSpline>().HasValue ? this.Data0<INewMoveWithSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IStopNewMoveWithSpline:
			_o.Data0.Value = (this.Data0<IStopNewMoveWithSpline>().HasValue ? this.Data0<IStopNewMoveWithSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICharacterMoveToPoint:
			_o.Data0.Value = (this.Data0<ICharacterMoveToPoint>().HasValue ? this.Data0<ICharacterMoveToPoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPlayerMoveToPoint:
			_o.Data0.Value = (this.Data0<IPlayerMoveToPoint>().HasValue ? this.Data0<IPlayerMoveToPoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.INpcMoveToPoint:
			_o.Data0.Value = (this.Data0<INpcMoveToPoint>().HasValue ? this.Data0<INpcMoveToPoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAssistCharacterMoveToPoint2:
			_o.Data0.Value = (this.Data0<IAssistCharacterMoveToPoint2>().HasValue ? this.Data0<IAssistCharacterMoveToPoint2>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IToggleScanSplineEffect:
			_o.Data0.Value = (this.Data0<IToggleScanSplineEffect>().HasValue ? this.Data0<IToggleScanSplineEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IOpenTraceSpline:
			_o.Data0.Value = (this.Data0<IOpenTraceSpline>().HasValue ? this.Data0<IOpenTraceSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICloseTraceSpline:
			_o.Data0.Value = (this.Data0<ICloseTraceSpline>().HasValue ? this.Data0<ICloseTraceSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITraceSpline:
			_o.Data0.Value = (this.Data0<ITraceSpline>().HasValue ? this.Data0<ITraceSpline>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEnableAI:
			_o.Data0.Value = (this.Data0<IEnableAI>().HasValue ? this.Data0<IEnableAI>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRunActions:
			_o.Data0.Value = (this.Data0<IRunActions>().HasValue ? this.Data0<IRunActions>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICommonTip:
			_o.Data0.Value = (this.Data0<ICommonTip>().HasValue ? this.Data0<ICommonTip>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICommonTip2:
			_o.Data0.Value = (this.Data0<ICommonTip2>().HasValue ? this.Data0<ICommonTip2>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEndCommonTip:
			_o.Data0.Value = (this.Data0<IEndCommonTip>().HasValue ? this.Data0<IEndCommonTip>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEnableNearbyTracking:
			_o.Data0.Value = (this.Data0<IEnableNearbyTracking>().HasValue ? this.Data0<IEnableNearbyTracking>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISendAiEvent:
			_o.Data0.Value = (this.Data0<ISendAiEvent>().HasValue ? this.Data0<ISendAiEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEnableLevelPlay:
			_o.Data0.Value = (this.Data0<IEnableLevelPlay>().HasValue ? this.Data0<IEnableLevelPlay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IServerForceEnableLevelPlay:
			_o.Data0.Value = (this.Data0<IServerForceEnableLevelPlay>().HasValue ? this.Data0<IServerForceEnableLevelPlay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITeleportDungeonPos:
			_o.Data0.Value = (this.Data0<ITeleportDungeonPos>().HasValue ? this.Data0<ITeleportDungeonPos>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFadeInScreen:
			_o.Data0.Value = (this.Data0<IFadeInScreen>().HasValue ? this.Data0<IFadeInScreen>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IFadeOutScreen:
			_o.Data0.Value = (this.Data0<IFadeOutScreen>().HasValue ? this.Data0<IFadeOutScreen>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IStartFlowTemplate:
			_o.Data0.Value = (this.Data0<IStartFlowTemplate>().HasValue ? this.Data0<IStartFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEndFlowTemplate:
			_o.Data0.Value = (this.Data0<IEndFlowTemplate>().HasValue ? this.Data0<IEndFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ICloseFlowTemplate:
			_o.Data0.Value = (this.Data0<ICloseFlowTemplate>().HasValue ? this.Data0<ICloseFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeFlowTemplate:
			_o.Data0.Value = (this.Data0<IChangeFlowTemplate>().HasValue ? this.Data0<IChangeFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IBeginFlowTemplate:
			_o.Data0.Value = (this.Data0<IBeginFlowTemplate>().HasValue ? this.Data0<IBeginFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetFlowTemplate:
			_o.Data0.Value = (this.Data0<ISetFlowTemplate>().HasValue ? this.Data0<ISetFlowTemplate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IHideTargetRange:
			_o.Data0.Value = (this.Data0<IHideTargetRange>().HasValue ? this.Data0<IHideTargetRange>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowTargetRange:
			_o.Data0.Value = (this.Data0<IShowTargetRange>().HasValue ? this.Data0<IShowTargetRange>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IHideSpecificEntities:
			_o.Data0.Value = (this.Data0<IHideSpecificEntities>().HasValue ? this.Data0<IHideSpecificEntities>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowSpecificEntities:
			_o.Data0.Value = (this.Data0<IShowSpecificEntities>().HasValue ? this.Data0<IShowSpecificEntities>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IHideGroup:
			_o.Data0.Value = (this.Data0<IHideGroup>().HasValue ? this.Data0<IHideGroup>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowHidedGroup:
			_o.Data0.Value = (this.Data0<IShowHidedGroup>().HasValue ? this.Data0<IShowHidedGroup>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetSubScreenMode:
			_o.Data0.Value = (this.Data0<ISetSubScreenMode>().HasValue ? this.Data0<ISetSubScreenMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IToggleDragActorPlay:
			_o.Data0.Value = (this.Data0<IToggleDragActorPlay>().HasValue ? this.Data0<IToggleDragActorPlay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideExecutePoisonCircle:
			_o.Data0.Value = (this.Data0<IDarkTideExecutePoisonCircle>().HasValue ? this.Data0<IDarkTideExecutePoisonCircle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideSetMapMarkState:
			_o.Data0.Value = (this.Data0<IDarkTideSetMapMarkState>().HasValue ? this.Data0<IDarkTideSetMapMarkState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideSwitchStage:
			_o.Data0.Value = (this.Data0<IDarkTideSwitchStage>().HasValue ? this.Data0<IDarkTideSwitchStage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideInteractPickUp:
			_o.Data0.Value = (this.Data0<IDarkTideInteractPickUp>().HasValue ? this.Data0<IDarkTideInteractPickUp>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideRecoverHpPotion:
			_o.Data0.Value = (this.Data0<IDarkTideRecoverHpPotion>().HasValue ? this.Data0<IDarkTideRecoverHpPotion>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideRaiseHpPotionLimit:
			_o.Data0.Value = (this.Data0<IDarkTideRaiseHpPotionLimit>().HasValue ? this.Data0<IDarkTideRaiseHpPotionLimit>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideRefreshBuff:
			_o.Data0.Value = (this.Data0<IDarkTideRefreshBuff>().HasValue ? this.Data0<IDarkTideRefreshBuff>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideApplyRewardEffect:
			_o.Data0.Value = (this.Data0<IDarkTideApplyRewardEffect>().HasValue ? this.Data0<IDarkTideApplyRewardEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideReceiveChestReward:
			_o.Data0.Value = (this.Data0<IDarkTideReceiveChestReward>().HasValue ? this.Data0<IDarkTideReceiveChestReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDarkTideCreateDropBox:
			_o.Data0.Value = (this.Data0<IDarkTideCreateDropBox>().HasValue ? this.Data0<IDarkTideCreateDropBox>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IManualOccupations:
			_o.Data0.Value = (this.Data0<IManualOccupations>().HasValue ? this.Data0<IManualOccupations>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IForceOccupations:
			_o.Data0.Value = (this.Data0<IForceOccupations>().HasValue ? this.Data0<IForceOccupations>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeFightTeam:
			_o.Data0.Value = (this.Data0<IChangeFightTeam>().HasValue ? this.Data0<IChangeFightTeam>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IActiveRange:
			_o.Data0.Value = (this.Data0<IActiveRange>().HasValue ? this.Data0<IActiveRange>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddTrialCharacter:
			_o.Data0.Value = (this.Data0<IAddTrialCharacter>().HasValue ? this.Data0<IAddTrialCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUpdateTrialCharacter:
			_o.Data0.Value = (this.Data0<IUpdateTrialCharacter>().HasValue ? this.Data0<IUpdateTrialCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRestoreTrialCharacter:
			_o.Data0.Value = (this.Data0<IRestoreTrialCharacter>().HasValue ? this.Data0<IRestoreTrialCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveTrialCharacter:
			_o.Data0.Value = (this.Data0<IRemoveTrialCharacter>().HasValue ? this.Data0<IRemoveTrialCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IAddGuestCharacter:
			_o.Data0.Value = (this.Data0<IAddGuestCharacter>().HasValue ? this.Data0<IAddGuestCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRemoveGuestCharacter:
			_o.Data0.Value = (this.Data0<IRemoveGuestCharacter>().HasValue ? this.Data0<IRemoveGuestCharacter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IDestroyQuest:
			_o.Data0.Value = (this.Data0<IDestroyQuest>().HasValue ? this.Data0<IDestroyQuest>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetCameraAnim:
			_o.Data0.Value = (this.Data0<ISetCameraAnim>().HasValue ? this.Data0<ISetCameraAnim>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeTimer:
			_o.Data0.Value = (this.Data0<IChangeTimer>().HasValue ? this.Data0<IChangeTimer>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IToggleTimerPauseState:
			_o.Data0.Value = (this.Data0<IToggleTimerPauseState>().HasValue ? this.Data0<IToggleTimerPauseState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRotatorEntity:
			_o.Data0.Value = (this.Data0<IRotatorEntity>().HasValue ? this.Data0<IRotatorEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IUnLimitPlayerOperation:
			_o.Data0.Value = (this.Data0<IUnLimitPlayerOperation>().HasValue ? this.Data0<IUnLimitPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ILimitPlayerOperation:
			_o.Data0.Value = (this.Data0<ILimitPlayerOperation>().HasValue ? this.Data0<ILimitPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IEnableSystem:
			_o.Data0.Value = (this.Data0<IEnableSystem>().HasValue ? this.Data0<IEnableSystem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ILeisureInteract:
			_o.Data0.Value = (this.Data0<ILeisureInteract>().HasValue ? this.Data0<ILeisureInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.INpcLeisureInteract:
			_o.Data0.Value = (this.Data0<INpcLeisureInteract>().HasValue ? this.Data0<INpcLeisureInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPostAkEvent:
			_o.Data0.Value = (this.Data0<IPostAkEvent>().HasValue ? this.Data0<IPostAkEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IMoveSceneItem:
			_o.Data0.Value = (this.Data0<IMoveSceneItem>().HasValue ? this.Data0<IMoveSceneItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IStopSceneItemMove:
			_o.Data0.Value = (this.Data0<IStopSceneItemMove>().HasValue ? this.Data0<IStopSceneItemMove>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeLiftTarget:
			_o.Data0.Value = (this.Data0<IChangeLiftTarget>().HasValue ? this.Data0<IChangeLiftTarget>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IHideByRangeInFlow:
			_o.Data0.Value = (this.Data0<IHideByRangeInFlow>().HasValue ? this.Data0<IHideByRangeInFlow>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IShowAllHidedGroupInFlow:
			_o.Data0.Value = (this.Data0<IShowAllHidedGroupInFlow>().HasValue ? this.Data0<IShowAllHidedGroupInFlow>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IOpenSimpleGameplay:
			_o.Data0.Value = (this.Data0<IOpenSimpleGameplay>().HasValue ? this.Data0<IOpenSimpleGameplay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IToggleRideFlyingCarUiGameplay:
			_o.Data0.Value = (this.Data0<IToggleRideFlyingCarUiGameplay>().HasValue ? this.Data0<IToggleRideFlyingCarUiGameplay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangePhantom:
			_o.Data0.Value = (this.Data0<IChangePhantom>().HasValue ? this.Data0<IChangePhantom>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IRestorePhantom:
			_o.Data0.Value = (this.Data0<IRestorePhantom>().HasValue ? this.Data0<IRestorePhantom>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITakePlotPhoto:
			_o.Data0.Value = (this.Data0<ITakePlotPhoto>().HasValue ? this.Data0<ITakePlotPhoto>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IChangeActorTalker:
			_o.Data0.Value = (this.Data0<IChangeActorTalker>().HasValue ? this.Data0<IChangeActorTalker>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISwitchSubLevels:
			_o.Data0.Value = (this.Data0<ISwitchSubLevels>().HasValue ? this.Data0<ISwitchSubLevels>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISwitchSubLevelsDirectly:
			_o.Data0.Value = (this.Data0<ISwitchSubLevelsDirectly>().HasValue ? this.Data0<ISwitchSubLevelsDirectly>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IPreloadSubLevels:
			_o.Data0.Value = (this.Data0<IPreloadSubLevels>().HasValue ? this.Data0<IPreloadSubLevels>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISwitchPermission:
			_o.Data0.Value = (this.Data0<ISwitchPermission>().HasValue ? this.Data0<ISwitchPermission>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISwitchDataLayers:
			_o.Data0.Value = (this.Data0<ISwitchDataLayers>().HasValue ? this.Data0<ISwitchDataLayers>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IActivateResetPoint:
			_o.Data0.Value = (this.Data0<IActivateResetPoint>().HasValue ? this.Data0<IActivateResetPoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ITeleportToLatestResetPoint:
			_o.Data0.Value = (this.Data0<ITeleportToLatestResetPoint>().HasValue ? this.Data0<ITeleportToLatestResetPoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetWeather:
			_o.Data0.Value = (this.Data0<ISetWeather>().HasValue ? this.Data0<ISetWeather>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetTimeLockState:
			_o.Data0.Value = (this.Data0<ISetTimeLockState>().HasValue ? this.Data0<ISetTimeLockState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.ISetWeatherLockState:
			_o.Data0.Value = (this.Data0<ISetWeatherLockState>().HasValue ? this.Data0<ISetWeatherLockState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_0.IClientSetSeasonState:
			_o.Data0.Value = (this.Data0<IClientSetSeasonState>().HasValue ? this.Data0<IClientSetSeasonState>().Value.UnPack() : null);
			break;
		}
		_o.Data1 = new IActionParams_Union_1Union();
		_o.Data1.Type = Data1Type;
		switch (Data1Type)
		{
		case IActionParams_Union_1.IAxisLockScreenConfig:
			_o.Data1.Value = (this.Data1<IAxisLockScreenConfig>().HasValue ? this.Data1<IAxisLockScreenConfig>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IAdjustPlayerCamera:
			_o.Data1.Value = (this.Data1<IAdjustPlayerCamera>().HasValue ? this.Data1<IAdjustPlayerCamera>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRestorePlayerCameraAdjustment:
			_o.Data1.Value = (this.Data1<IRestorePlayerCameraAdjustment>().HasValue ? this.Data1<IRestorePlayerCameraAdjustment>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IAdjustPlayerCameraGravity:
			_o.Data1.Value = (this.Data1<IAdjustPlayerCameraGravity>().HasValue ? this.Data1<IAdjustPlayerCameraGravity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnterMovieCamera:
			_o.Data1.Value = (this.Data1<IEnterMovieCamera>().HasValue ? this.Data1<IEnterMovieCamera>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExitMovieCamera:
			_o.Data1.Value = (this.Data1<IExitMovieCamera>().HasValue ? this.Data1<IExitMovieCamera>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IResetPlayerCameraFocus:
			_o.Data1.Value = (this.Data1<IResetPlayerCameraFocus>().HasValue ? this.Data1<IResetPlayerCameraFocus>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IUsePhantomSkill:
			_o.Data1.Value = (this.Data1<IUsePhantomSkill>().HasValue ? this.Data1<IUsePhantomSkill>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangePhantomFormation:
			_o.Data1.Value = (this.Data1<IChangePhantomFormation>().HasValue ? this.Data1<IChangePhantomFormation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRestorePhantomFormation:
			_o.Data1.Value = (this.Data1<IRestorePhantomFormation>().HasValue ? this.Data1<IRestorePhantomFormation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnterOrbitalCamera:
			_o.Data1.Value = (this.Data1<IEnterOrbitalCamera>().HasValue ? this.Data1<IEnterOrbitalCamera>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExitOrbitalCamera:
			_o.Data1.Value = (this.Data1<IExitOrbitalCamera>().HasValue ? this.Data1<IExitOrbitalCamera>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableSplineMoveModel:
			_o.Data1.Value = (this.Data1<IEnableSplineMoveModel>().HasValue ? this.Data1<IEnableSplineMoveModel>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableActor:
			_o.Data1.Value = (this.Data1<IEnableActor>().HasValue ? this.Data1<IEnableActor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetSportsState:
			_o.Data1.Value = (this.Data1<ISetSportsState>().HasValue ? this.Data1<ISetSportsState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetExploreState:
			_o.Data1.Value = (this.Data1<ISetExploreState>().HasValue ? this.Data1<ISetExploreState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifyActorMaterial:
			_o.Data1.Value = (this.Data1<IModifyActorMaterial>().HasValue ? this.Data1<IModifyActorMaterial>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifyActorMaterialParamBySplineProgress:
			_o.Data1.Value = (this.Data1<IModifyActorMaterialParamBySplineProgress>().HasValue ? this.Data1<IModifyActorMaterialParamBySplineProgress>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifyActorMedia:
			_o.Data1.Value = (this.Data1<IModifyActorMedia>().HasValue ? this.Data1<IModifyActorMedia>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPlayLevelSequence:
			_o.Data1.Value = (this.Data1<IPlayLevelSequence>().HasValue ? this.Data1<IPlayLevelSequence>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableTakePhotoClip:
			_o.Data1.Value = (this.Data1<IEnableTakePhotoClip>().HasValue ? this.Data1<IEnableTakePhotoClip>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IToggleAirWall:
			_o.Data1.Value = (this.Data1<IToggleAirWall>().HasValue ? this.Data1<IToggleAirWall>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITriggerCameraShake:
			_o.Data1.Value = (this.Data1<ITriggerCameraShake>().HasValue ? this.Data1<ITriggerCameraShake>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITriggerGamepadShake:
			_o.Data1.Value = (this.Data1<ITriggerGamepadShake>().HasValue ? this.Data1<ITriggerGamepadShake>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPlayRegisteredMontage:
			_o.Data1.Value = (this.Data1<IPlayRegisteredMontage>().HasValue ? this.Data1<IPlayRegisteredMontage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ICreatePrefab:
			_o.Data1.Value = (this.Data1<ICreatePrefab>().HasValue ? this.Data1<ICreatePrefab>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDestroyPrefab:
			_o.Data1.Value = (this.Data1<IDestroyPrefab>().HasValue ? this.Data1<IDestroyPrefab>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetDataLayerTransitions:
			_o.Data1.Value = (this.Data1<ISetDataLayerTransitions>().HasValue ? this.Data1<ISetDataLayerTransitions>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableAoiNotify:
			_o.Data1.Value = (this.Data1<IEnableAoiNotify>().HasValue ? this.Data1<IEnableAoiNotify>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRecoverDurability:
			_o.Data1.Value = (this.Data1<IRecoverDurability>().HasValue ? this.Data1<IRecoverDurability>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetPlayerOperationRestriction:
			_o.Data1.Value = (this.Data1<ISetPlayerOperationRestriction>().HasValue ? this.Data1<ISetPlayerOperationRestriction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableAllPlayerOperation:
			_o.Data1.Value = (this.Data1<IEnableAllPlayerOperation>().HasValue ? this.Data1<IEnableAllPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDisableAllPlayerOperation:
			_o.Data1.Value = (this.Data1<IDisableAllPlayerOperation>().HasValue ? this.Data1<IDisableAllPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDisableModulePlayerOperation:
			_o.Data1.Value = (this.Data1<IDisableModulePlayerOperation>().HasValue ? this.Data1<IDisableModulePlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientSetPlayerOperationRestriction:
			_o.Data1.Value = (this.Data1<IClientSetPlayerOperationRestriction>().HasValue ? this.Data1<IClientSetPlayerOperationRestriction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientEnableAllPlayerOperation:
			_o.Data1.Value = (this.Data1<IClientEnableAllPlayerOperation>().HasValue ? this.Data1<IClientEnableAllPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientDisableAllPlayerOperation:
			_o.Data1.Value = (this.Data1<IClientDisableAllPlayerOperation>().HasValue ? this.Data1<IClientDisableAllPlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientDisableModulePlayerOperation:
			_o.Data1.Value = (this.Data1<IClientDisableModulePlayerOperation>().HasValue ? this.Data1<IClientDisableModulePlayerOperation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableFunction:
			_o.Data1.Value = (this.Data1<IEnableFunction>().HasValue ? this.Data1<IEnableFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITeleportDungeonFunction:
			_o.Data1.Value = (this.Data1<ITeleportDungeonFunction>().HasValue ? this.Data1<ITeleportDungeonFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IMotorRadioUiFunction:
			_o.Data1.Value = (this.Data1<IMotorRadioUiFunction>().HasValue ? this.Data1<IMotorRadioUiFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IInteractiveItemsFunction:
			_o.Data1.Value = (this.Data1<IInteractiveItemsFunction>().HasValue ? this.Data1<IInteractiveItemsFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableClientFunction:
			_o.Data1.Value = (this.Data1<IEnableClientFunction>().HasValue ? this.Data1<IEnableClientFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHealthBarDisplayClientFunction:
			_o.Data1.Value = (this.Data1<IHealthBarDisplayClientFunction>().HasValue ? this.Data1<IHealthBarDisplayClientFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeEntityPrefabPerformance:
			_o.Data1.Value = (this.Data1<IChangeEntityPrefabPerformance>().HasValue ? this.Data1<IChangeEntityPrefabPerformance>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeTargetEntityPrefabPerformance:
			_o.Data1.Value = (this.Data1<IChangeTargetEntityPrefabPerformance>().HasValue ? this.Data1<IChangeTargetEntityPrefabPerformance>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeSelfEntityPrefabPerformance:
			_o.Data1.Value = (this.Data1<IChangeSelfEntityPrefabPerformance>().HasValue ? this.Data1<IChangeSelfEntityPrefabPerformance>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifySceneItemAttributeTag:
			_o.Data1.Value = (this.Data1<IModifySceneItemAttributeTag>().HasValue ? this.Data1<IModifySceneItemAttributeTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifySelfSceneItemAttributeTag:
			_o.Data1.Value = (this.Data1<IModifySelfSceneItemAttributeTag>().HasValue ? this.Data1<IModifySelfSceneItemAttributeTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IModifyTargetSceneItemAttributeTag:
			_o.Data1.Value = (this.Data1<IModifyTargetSceneItemAttributeTag>().HasValue ? this.Data1<IModifyTargetSceneItemAttributeTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientModifyTargetTag:
			_o.Data1.Value = (this.Data1<IClientModifyTargetTag>().HasValue ? this.Data1<IClientModifyTargetTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IToggleMapMarkState:
			_o.Data1.Value = (this.Data1<IToggleMapMarkState>().HasValue ? this.Data1<IToggleMapMarkState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IShowMapMark:
			_o.Data1.Value = (this.Data1<IShowMapMark>().HasValue ? this.Data1<IShowMapMark>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHideMapMark:
			_o.Data1.Value = (this.Data1<IHideMapMark>().HasValue ? this.Data1<IHideMapMark>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDisableMapMark:
			_o.Data1.Value = (this.Data1<IDisableMapMark>().HasValue ? this.Data1<IDisableMapMark>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IFocusOnMapMarkAction:
			_o.Data1.Value = (this.Data1<IFocusOnMapMarkAction>().HasValue ? this.Data1<IFocusOnMapMarkAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableTemporaryTeleport:
			_o.Data1.Value = (this.Data1<IEnableTemporaryTeleport>().HasValue ? this.Data1<IEnableTemporaryTeleport>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetRegionConfig:
			_o.Data1.Value = (this.Data1<ISetRegionConfig>().HasValue ? this.Data1<ISetRegionConfig>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetRegionMpc:
			_o.Data1.Value = (this.Data1<ISetRegionMpc>().HasValue ? this.Data1<ISetRegionMpc>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetJigsawItem:
			_o.Data1.Value = (this.Data1<ISetJigsawItem>().HasValue ? this.Data1<ISetJigsawItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetJigsawFoundation:
			_o.Data1.Value = (this.Data1<ISetJigsawFoundation>().HasValue ? this.Data1<ISetJigsawFoundation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IToggleHighlightExploreUi:
			_o.Data1.Value = (this.Data1<IToggleHighlightExploreUi>().HasValue ? this.Data1<IToggleHighlightExploreUi>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IShowHighlightExploreSkillIcon:
			_o.Data1.Value = (this.Data1<IShowHighlightExploreSkillIcon>().HasValue ? this.Data1<IShowHighlightExploreSkillIcon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHideHighlightExploreSkillIcon:
			_o.Data1.Value = (this.Data1<IHideHighlightExploreSkillIcon>().HasValue ? this.Data1<IHideHighlightExploreSkillIcon>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IToggleAndHighlightItem:
			_o.Data1.Value = (this.Data1<IToggleAndHighlightItem>().HasValue ? this.Data1<IToggleAndHighlightItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IResetEntity:
			_o.Data1.Value = (this.Data1<IResetEntity>().HasValue ? this.Data1<IResetEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IResetLevelPlay:
			_o.Data1.Value = (this.Data1<IResetLevelPlay>().HasValue ? this.Data1<IResetLevelPlay>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPlayDynamicSettlement:
			_o.Data1.Value = (this.Data1<IPlayDynamicSettlement>().HasValue ? this.Data1<IPlayDynamicSettlement>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetInteractionLockState:
			_o.Data1.Value = (this.Data1<ISetInteractionLockState>().HasValue ? this.Data1<ISetInteractionLockState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetAudioState:
			_o.Data1.Value = (this.Data1<ISetAudioState>().HasValue ? this.Data1<ISetAudioState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISendBattleTag:
			_o.Data1.Value = (this.Data1<ISendBattleTag>().HasValue ? this.Data1<ISendBattleTag>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPerformerAiSplineMove:
			_o.Data1.Value = (this.Data1<IPerformerAiSplineMove>().HasValue ? this.Data1<IPerformerAiSplineMove>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPerformerAiMoveTo:
			_o.Data1.Value = (this.Data1<IPerformerAiMoveTo>().HasValue ? this.Data1<IPerformerAiMoveTo>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IAddTrialFollowShooter:
			_o.Data1.Value = (this.Data1<IAddTrialFollowShooter>().HasValue ? this.Data1<IAddTrialFollowShooter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRemoveTrialFollowShooter:
			_o.Data1.Value = (this.Data1<IRemoveTrialFollowShooter>().HasValue ? this.Data1<IRemoveTrialFollowShooter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableFollowShooterAbility:
			_o.Data1.Value = (this.Data1<IEnableFollowShooterAbility>().HasValue ? this.Data1<IEnableFollowShooterAbility>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IFollowShooterLeisureInteract:
			_o.Data1.Value = (this.Data1<IFollowShooterLeisureInteract>().HasValue ? this.Data1<IFollowShooterLeisureInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientFollowShooterLeisureInteract:
			_o.Data1.Value = (this.Data1<IClientFollowShooterLeisureInteract>().HasValue ? this.Data1<IClientFollowShooterLeisureInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ICustomJson:
			_o.Data1.Value = (this.Data1<ICustomJson>().HasValue ? this.Data1<ICustomJson>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExecResurrection:
			_o.Data1.Value = (this.Data1<IExecResurrection>().HasValue ? this.Data1<IExecResurrection>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IOpenSystemBoardWithReturn:
			_o.Data1.Value = (this.Data1<IOpenSystemBoardWithReturn>().HasValue ? this.Data1<IOpenSystemBoardWithReturn>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IResumeSystemRewardPopup:
			_o.Data1.Value = (this.Data1<IResumeSystemRewardPopup>().HasValue ? this.Data1<IResumeSystemRewardPopup>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExecRiskHarvestEffect:
			_o.Data1.Value = (this.Data1<IExecRiskHarvestEffect>().HasValue ? this.Data1<IExecRiskHarvestEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetTeleControl:
			_o.Data1.Value = (this.Data1<ISetTeleControl>().HasValue ? this.Data1<ISetTeleControl>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IMowingTowerGotoNextFloor:
			_o.Data1.Value = (this.Data1<IMowingTowerGotoNextFloor>().HasValue ? this.Data1<IMowingTowerGotoNextFloor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISlashAndTowerGotoNextFloor:
			_o.Data1.Value = (this.Data1<ISlashAndTowerGotoNextFloor>().HasValue ? this.Data1<ISlashAndTowerGotoNextFloor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRoleTowerGotoNextFloor:
			_o.Data1.Value = (this.Data1<IRoleTowerGotoNextFloor>().HasValue ? this.Data1<IRoleTowerGotoNextFloor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleEnter:
			_o.Data1.Value = (this.Data1<IVehicleEnter>().HasValue ? this.Data1<IVehicleEnter>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnterNpcVehicle:
			_o.Data1.Value = (this.Data1<IEnterNpcVehicle>().HasValue ? this.Data1<IEnterNpcVehicle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleExitPlayer:
			_o.Data1.Value = (this.Data1<IVehicleExitPlayer>().HasValue ? this.Data1<IVehicleExitPlayer>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleExitNpc:
			_o.Data1.Value = (this.Data1<IVehicleExitNpc>().HasValue ? this.Data1<IVehicleExitNpc>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITeleportVehicle:
			_o.Data1.Value = (this.Data1<ITeleportVehicle>().HasValue ? this.Data1<ITeleportVehicle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientTeleportVehicle:
			_o.Data1.Value = (this.Data1<IClientTeleportVehicle>().HasValue ? this.Data1<IClientTeleportVehicle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehiclePlayPassengerVoice:
			_o.Data1.Value = (this.Data1<IVehiclePlayPassengerVoice>().HasValue ? this.Data1<IVehiclePlayPassengerVoice>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleWaterfallClimbing:
			_o.Data1.Value = (this.Data1<IVehicleWaterfallClimbing>().HasValue ? this.Data1<IVehicleWaterfallClimbing>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITeleportToAndEnterVehicle:
			_o.Data1.Value = (this.Data1<ITeleportToAndEnterVehicle>().HasValue ? this.Data1<ITeleportToAndEnterVehicle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleMoveWithPathLine:
			_o.Data1.Value = (this.Data1<IVehicleMoveWithPathLine>().HasValue ? this.Data1<IVehicleMoveWithPathLine>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleSprint:
			_o.Data1.Value = (this.Data1<IVehicleSprint>().HasValue ? this.Data1<IVehicleSprint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IOpenQteAction:
			_o.Data1.Value = (this.Data1<IOpenQteAction>().HasValue ? this.Data1<IOpenQteAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPlayerInput:
			_o.Data1.Value = (this.Data1<IPlayerInput>().HasValue ? this.Data1<IPlayerInput>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPreloadAction:
			_o.Data1.Value = (this.Data1<IPreloadAction>().HasValue ? this.Data1<IPreloadAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRemovePreloadResourceAction:
			_o.Data1.Value = (this.Data1<IRemovePreloadResourceAction>().HasValue ? this.Data1<IRemovePreloadResourceAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExecAlertSystemAction:
			_o.Data1.Value = (this.Data1<IExecAlertSystemAction>().HasValue ? this.Data1<IExecAlertSystemAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetSpineAnimation:
			_o.Data1.Value = (this.Data1<ISetSpineAnimation>().HasValue ? this.Data1<ISetSpineAnimation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeEntityCamp:
			_o.Data1.Value = (this.Data1<IChangeEntityCamp>().HasValue ? this.Data1<IChangeEntityCamp>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRecordDungeonEvent:
			_o.Data1.Value = (this.Data1<IRecordDungeonEvent>().HasValue ? this.Data1<IRecordDungeonEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDangoAbyssGotoNextFloor:
			_o.Data1.Value = (this.Data1<IDangoAbyssGotoNextFloor>().HasValue ? this.Data1<IDangoAbyssGotoNextFloor>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDangoAbyssCreateRewardTreasureBox:
			_o.Data1.Value = (this.Data1<IDangoAbyssCreateRewardTreasureBox>().HasValue ? this.Data1<IDangoAbyssCreateRewardTreasureBox>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDangoAbyssActivatePortal:
			_o.Data1.Value = (this.Data1<IDangoAbyssActivatePortal>().HasValue ? this.Data1<IDangoAbyssActivatePortal>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDangoAbyssReceiveReward:
			_o.Data1.Value = (this.Data1<IDangoAbyssReceiveReward>().HasValue ? this.Data1<IDangoAbyssReceiveReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRoverRogueActivate:
			_o.Data1.Value = (this.Data1<IRoverRogueActivate>().HasValue ? this.Data1<IRoverRogueActivate>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRoverRogueRoomFinish:
			_o.Data1.Value = (this.Data1<IRoverRogueRoomFinish>().HasValue ? this.Data1<IRoverRogueRoomFinish>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRoverRogueCreateRoomReward:
			_o.Data1.Value = (this.Data1<IRoverRogueCreateRoomReward>().HasValue ? this.Data1<IRoverRogueCreateRoomReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IGuestOperateUiAnimation:
			_o.Data1.Value = (this.Data1<IGuestOperateUiAnimation>().HasValue ? this.Data1<IGuestOperateUiAnimation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISlideRailStart:
			_o.Data1.Value = (this.Data1<ISlideRailStart>().HasValue ? this.Data1<ISlideRailStart>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISlideRailEnd:
			_o.Data1.Value = (this.Data1<ISlideRailEnd>().HasValue ? this.Data1<ISlideRailEnd>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISlidePerformStart:
			_o.Data1.Value = (this.Data1<ISlidePerformStart>().HasValue ? this.Data1<ISlidePerformStart>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBvbSendSystemEvent:
			_o.Data1.Value = (this.Data1<IBvbSendSystemEvent>().HasValue ? this.Data1<IBvbSendSystemEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBvbSendAiEvent:
			_o.Data1.Value = (this.Data1<IBvbSendAiEvent>().HasValue ? this.Data1<IBvbSendAiEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBvbPlayDialog:
			_o.Data1.Value = (this.Data1<IBvbPlayDialog>().HasValue ? this.Data1<IBvbPlayDialog>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBvbPlayerOperationConstraint:
			_o.Data1.Value = (this.Data1<IBvbPlayerOperationConstraint>().HasValue ? this.Data1<IBvbPlayerOperationConstraint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBvbSkipChallenge:
			_o.Data1.Value = (this.Data1<IBvbSkipChallenge>().HasValue ? this.Data1<IBvbSkipChallenge>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IActiveAntiGravitySafePoint:
			_o.Data1.Value = (this.Data1<IActiveAntiGravitySafePoint>().HasValue ? this.Data1<IActiveAntiGravitySafePoint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISummonEntity:
			_o.Data1.Value = (this.Data1<ISummonEntity>().HasValue ? this.Data1<ISummonEntity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDestroySummonedEntities:
			_o.Data1.Value = (this.Data1<IDestroySummonedEntities>().HasValue ? this.Data1<IDestroySummonedEntities>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetupMoraleSystem:
			_o.Data1.Value = (this.Data1<ISetupMoraleSystem>().HasValue ? this.Data1<ISetupMoraleSystem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IGiantToggleModel:
			_o.Data1.Value = (this.Data1<IGiantToggleModel>().HasValue ? this.Data1<IGiantToggleModel>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IGiantTriggerResponse:
			_o.Data1.Value = (this.Data1<IGiantTriggerResponse>().HasValue ? this.Data1<IGiantTriggerResponse>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IActivateGiantTotalProgressNode:
			_o.Data1.Value = (this.Data1<IActivateGiantTotalProgressNode>().HasValue ? this.Data1<IActivateGiantTotalProgressNode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRunActorCustomEvent:
			_o.Data1.Value = (this.Data1<IRunActorCustomEvent>().HasValue ? this.Data1<IRunActorCustomEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITriggerSpecificScanEffect:
			_o.Data1.Value = (this.Data1<ITriggerSpecificScanEffect>().HasValue ? this.Data1<ITriggerSpecificScanEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISendClientEvent:
			_o.Data1.Value = (this.Data1<ISendClientEvent>().HasValue ? this.Data1<ISendClientEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IScanEnrichmentArea:
			_o.Data1.Value = (this.Data1<IScanEnrichmentArea>().HasValue ? this.Data1<IScanEnrichmentArea>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRequestSystemFunction:
			_o.Data1.Value = (this.Data1<IRequestSystemFunction>().HasValue ? this.Data1<IRequestSystemFunction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsSetPropertyVisible:
			_o.Data1.Value = (this.Data1<IReignsSetPropertyVisible>().HasValue ? this.Data1<IReignsSetPropertyVisible>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsChangeBackground:
			_o.Data1.Value = (this.Data1<IReignsChangeBackground>().HasValue ? this.Data1<IReignsChangeBackground>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsSetUiEffect:
			_o.Data1.Value = (this.Data1<IReignsSetUiEffect>().HasValue ? this.Data1<IReignsSetUiEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsChangePlayerName:
			_o.Data1.Value = (this.Data1<IReignsChangePlayerName>().HasValue ? this.Data1<IReignsChangePlayerName>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsCallCard:
			_o.Data1.Value = (this.Data1<IReignsCallCard>().HasValue ? this.Data1<IReignsCallCard>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsTriggerGuide:
			_o.Data1.Value = (this.Data1<IReignsTriggerGuide>().HasValue ? this.Data1<IReignsTriggerGuide>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsAddBuff:
			_o.Data1.Value = (this.Data1<IReignsAddBuff>().HasValue ? this.Data1<IReignsAddBuff>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReignsCheckSettle:
			_o.Data1.Value = (this.Data1<IReignsCheckSettle>().HasValue ? this.Data1<IReignsCheckSettle>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetNpcGroupPerform:
			_o.Data1.Value = (this.Data1<ISetNpcGroupPerform>().HasValue ? this.Data1<ISetNpcGroupPerform>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRemoveNpcGroupPerform:
			_o.Data1.Value = (this.Data1<IRemoveNpcGroupPerform>().HasValue ? this.Data1<IRemoveNpcGroupPerform>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableEntityLookAt:
			_o.Data1.Value = (this.Data1<IEnableEntityLookAt>().HasValue ? this.Data1<IEnableEntityLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDisableEntityLookAt:
			_o.Data1.Value = (this.Data1<IDisableEntityLookAt>().HasValue ? this.Data1<IDisableEntityLookAt>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IOverrideAiBehaviorTree:
			_o.Data1.Value = (this.Data1<IOverrideAiBehaviorTree>().HasValue ? this.Data1<IOverrideAiBehaviorTree>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRestoreAiBehaviorTree:
			_o.Data1.Value = (this.Data1<IRestoreAiBehaviorTree>().HasValue ? this.Data1<IRestoreAiBehaviorTree>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IFlowDefineNpcGroupPerform:
			_o.Data1.Value = (this.Data1<IFlowDefineNpcGroupPerform>().HasValue ? this.Data1<IFlowDefineNpcGroupPerform>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISeqEventAddTagToSelf:
			_o.Data1.Value = (this.Data1<ISeqEventAddTagToSelf>().HasValue ? this.Data1<ISeqEventAddTagToSelf>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISeqEventFireBullet:
			_o.Data1.Value = (this.Data1<ISeqEventFireBullet>().HasValue ? this.Data1<ISeqEventFireBullet>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITrapDefenseChangeMiniMap:
			_o.Data1.Value = (this.Data1<ITrapDefenseChangeMiniMap>().HasValue ? this.Data1<ITrapDefenseChangeMiniMap>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITrapDefensePlayerOperationConstraint:
			_o.Data1.Value = (this.Data1<ITrapDefensePlayerOperationConstraint>().HasValue ? this.Data1<ITrapDefensePlayerOperationConstraint>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHonamiStoryInteractPickUp:
			_o.Data1.Value = (this.Data1<IHonamiStoryInteractPickUp>().HasValue ? this.Data1<IHonamiStoryInteractPickUp>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHonamiStoryReceiveCorruptedChestReward:
			_o.Data1.Value = (this.Data1<IHonamiStoryReceiveCorruptedChestReward>().HasValue ? this.Data1<IHonamiStoryReceiveCorruptedChestReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHonamiStoryActivateSafeEvacuation:
			_o.Data1.Value = (this.Data1<IHonamiStoryActivateSafeEvacuation>().HasValue ? this.Data1<IHonamiStoryActivateSafeEvacuation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHonamiStorySetFormation:
			_o.Data1.Value = (this.Data1<IHonamiStorySetFormation>().HasValue ? this.Data1<IHonamiStorySetFormation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHonamiStoryGetItem:
			_o.Data1.Value = (this.Data1<IHonamiStoryGetItem>().HasValue ? this.Data1<IHonamiStoryGetItem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IInfrActivityUpgradeInfrastructure:
			_o.Data1.Value = (this.Data1<IInfrActivityUpgradeInfrastructure>().HasValue ? this.Data1<IInfrActivityUpgradeInfrastructure>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPlayWalkingOverlayMontage:
			_o.Data1.Value = (this.Data1<IPlayWalkingOverlayMontage>().HasValue ? this.Data1<IPlayWalkingOverlayMontage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnableKey4Func:
			_o.Data1.Value = (this.Data1<IEnableKey4Func>().HasValue ? this.Data1<IEnableKey4Func>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeNpcAbpState:
			_o.Data1.Value = (this.Data1<IChangeNpcAbpState>().HasValue ? this.Data1<IChangeNpcAbpState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IOverrideAbpAnimScheme:
			_o.Data1.Value = (this.Data1<IOverrideAbpAnimScheme>().HasValue ? this.Data1<IOverrideAbpAnimScheme>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ICloseWalkingOverlayMontage:
			_o.Data1.Value = (this.Data1<ICloseWalkingOverlayMontage>().HasValue ? this.Data1<ICloseWalkingOverlayMontage>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetMotorSpeed:
			_o.Data1.Value = (this.Data1<ISetMotorSpeed>().HasValue ? this.Data1<ISetMotorSpeed>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IVehicleSetSpeedImmediately:
			_o.Data1.Value = (this.Data1<IVehicleSetSpeedImmediately>().HasValue ? this.Data1<IVehicleSetSpeedImmediately>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IStartMotorCruise:
			_o.Data1.Value = (this.Data1<IStartMotorCruise>().HasValue ? this.Data1<IStartMotorCruise>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IStopMotorCruise:
			_o.Data1.Value = (this.Data1<IStopMotorCruise>().HasValue ? this.Data1<IStopMotorCruise>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDriveMotorInSpecConfig:
			_o.Data1.Value = (this.Data1<IDriveMotorInSpecConfig>().HasValue ? this.Data1<IDriveMotorInSpecConfig>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IMotorSoarInWindField:
			_o.Data1.Value = (this.Data1<IMotorSoarInWindField>().HasValue ? this.Data1<IMotorSoarInWindField>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetSkillBtnEffect:
			_o.Data1.Value = (this.Data1<ISetSkillBtnEffect>().HasValue ? this.Data1<ISetSkillBtnEffect>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ICollectSunSpirit:
			_o.Data1.Value = (this.Data1<ICollectSunSpirit>().HasValue ? this.Data1<ICollectSunSpirit>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPerformSunSpiritGearRoundTrip:
			_o.Data1.Value = (this.Data1<IPerformSunSpiritGearRoundTrip>().HasValue ? this.Data1<IPerformSunSpiritGearRoundTrip>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITriggerDeadeyeMode:
			_o.Data1.Value = (this.Data1<ITriggerDeadeyeMode>().HasValue ? this.Data1<ITriggerDeadeyeMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITriggerSystemRandomPlot:
			_o.Data1.Value = (this.Data1<ITriggerSystemRandomPlot>().HasValue ? this.Data1<ITriggerSystemRandomPlot>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetAudioEnable:
			_o.Data1.Value = (this.Data1<ISetAudioEnable>().HasValue ? this.Data1<ISetAudioEnable>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPhoneSystemInteract:
			_o.Data1.Value = (this.Data1<IPhoneSystemInteract>().HasValue ? this.Data1<IPhoneSystemInteract>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IRollBlockGetReward:
			_o.Data1.Value = (this.Data1<IRollBlockGetReward>().HasValue ? this.Data1<IRollBlockGetReward>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnterMovieMode:
			_o.Data1.Value = (this.Data1<IEnterMovieMode>().HasValue ? this.Data1<IEnterMovieMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExitMovieMode:
			_o.Data1.Value = (this.Data1<IExitMovieMode>().HasValue ? this.Data1<IExitMovieMode>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IStartRoadNetworkNavigation:
			_o.Data1.Value = (this.Data1<IStartRoadNetworkNavigation>().HasValue ? this.Data1<IStartRoadNetworkNavigation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetWayOccupancyState:
			_o.Data1.Value = (this.Data1<ISetWayOccupancyState>().HasValue ? this.Data1<ISetWayOccupancyState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IEnterPatrolState:
			_o.Data1.Value = (this.Data1<IEnterPatrolState>().HasValue ? this.Data1<IEnterPatrolState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IPerformAiHideSelf:
			_o.Data1.Value = (this.Data1<IPerformAiHideSelf>().HasValue ? this.Data1<IPerformAiHideSelf>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISendSceneActorEvent:
			_o.Data1.Value = (this.Data1<ISendSceneActorEvent>().HasValue ? this.Data1<ISendSceneActorEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IExecBpActorFunc:
			_o.Data1.Value = (this.Data1<IExecBpActorFunc>().HasValue ? this.Data1<IExecBpActorFunc>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IResetPlayerPosWithPresentation:
			_o.Data1.Value = (this.Data1<IResetPlayerPosWithPresentation>().HasValue ? this.Data1<IResetPlayerPosWithPresentation>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDrinksRollRoleRequirement:
			_o.Data1.Value = (this.Data1<IDrinksRollRoleRequirement>().HasValue ? this.Data1<IDrinksRollRoleRequirement>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetBlendAnim:
			_o.Data1.Value = (this.Data1<ISetBlendAnim>().HasValue ? this.Data1<ISetBlendAnim>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IReportTrackingEvent:
			_o.Data1.Value = (this.Data1<IReportTrackingEvent>().HasValue ? this.Data1<IReportTrackingEvent>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITetrisThrowBlock:
			_o.Data1.Value = (this.Data1<ITetrisThrowBlock>().HasValue ? this.Data1<ITetrisThrowBlock>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITetrisGameComplete:
			_o.Data1.Value = (this.Data1<ITetrisGameComplete>().HasValue ? this.Data1<ITetrisGameComplete>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ITetrisTriggerDelayFall:
			_o.Data1.Value = (this.Data1<ITetrisTriggerDelayFall>().HasValue ? this.Data1<ITetrisTriggerDelayFall>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBossPilingRandomBuff:
			_o.Data1.Value = (this.Data1<IBossPilingRandomBuff>().HasValue ? this.Data1<IBossPilingRandomBuff>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IBossPilingEnterNextInst:
			_o.Data1.Value = (this.Data1<IBossPilingEnterNextInst>().HasValue ? this.Data1<IBossPilingEnterNextInst>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IOpenQuickHackSystem:
			_o.Data1.Value = (this.Data1<IOpenQuickHackSystem>().HasValue ? this.Data1<IOpenQuickHackSystem>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IDollGrabItemDelivery:
			_o.Data1.Value = (this.Data1<IDollGrabItemDelivery>().HasValue ? this.Data1<IDollGrabItemDelivery>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISheriffUnlockClue:
			_o.Data1.Value = (this.Data1<ISheriffUnlockClue>().HasValue ? this.Data1<ISheriffUnlockClue>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISheriffUnlockProgress:
			_o.Data1.Value = (this.Data1<ISheriffUnlockProgress>().HasValue ? this.Data1<ISheriffUnlockProgress>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISheriffChangeCriminalState:
			_o.Data1.Value = (this.Data1<ISheriffChangeCriminalState>().HasValue ? this.Data1<ISheriffChangeCriminalState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISheriffChangeCriminalIdentity:
			_o.Data1.Value = (this.Data1<ISheriffChangeCriminalIdentity>().HasValue ? this.Data1<ISheriffChangeCriminalIdentity>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISheriffUnlockEnding:
			_o.Data1.Value = (this.Data1<ISheriffUnlockEnding>().HasValue ? this.Data1<ISheriffUnlockEnding>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetTargetElementalAbility:
			_o.Data1.Value = (this.Data1<ISetTargetElementalAbility>().HasValue ? this.Data1<ISetTargetElementalAbility>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IToggleEntityElementalAbility:
			_o.Data1.Value = (this.Data1<IToggleEntityElementalAbility>().HasValue ? this.Data1<IToggleEntityElementalAbility>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ICaptureElementalBox:
			_o.Data1.Value = (this.Data1<ICaptureElementalBox>().HasValue ? this.Data1<ICaptureElementalBox>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IChangeElementalBoxState:
			_o.Data1.Value = (this.Data1<IChangeElementalBoxState>().HasValue ? this.Data1<IChangeElementalBoxState>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISetElementalBoxToTarget:
			_o.Data1.Value = (this.Data1<ISetElementalBoxToTarget>().HasValue ? this.Data1<ISetElementalBoxToTarget>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISeasonWeatherSetRotationLock:
			_o.Data1.Value = (this.Data1<ISeasonWeatherSetRotationLock>().HasValue ? this.Data1<ISeasonWeatherSetRotationLock>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISeasonWeatherChangeTo:
			_o.Data1.Value = (this.Data1<ISeasonWeatherChangeTo>().HasValue ? this.Data1<ISeasonWeatherChangeTo>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ISeasonWeatherUnlockSpecial:
			_o.Data1.Value = (this.Data1<ISeasonWeatherUnlockSpecial>().HasValue ? this.Data1<ISeasonWeatherUnlockSpecial>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IHandBookModifySystemProgress:
			_o.Data1.Value = (this.Data1<IHandBookModifySystemProgress>().HasValue ? this.Data1<IHandBookModifySystemProgress>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.IClientExecEntityPrefabAction:
			_o.Data1.Value = (this.Data1<IClientExecEntityPrefabAction>().HasValue ? this.Data1<IClientExecEntityPrefabAction>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ILiveSetUi:
			_o.Data1.Value = (this.Data1<ILiveSetUi>().HasValue ? this.Data1<ILiveSetUi>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ILiveSetDanmaku:
			_o.Data1.Value = (this.Data1<ILiveSetDanmaku>().HasValue ? this.Data1<ILiveSetDanmaku>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ILiveSetParam:
			_o.Data1.Value = (this.Data1<ILiveSetParam>().HasValue ? this.Data1<ILiveSetParam>().Value.UnPack() : null);
			break;
		case IActionParams_Union_1.ILiveSetSc:
			_o.Data1.Value = (this.Data1<ILiveSetSc>().HasValue ? this.Data1<ILiveSetSc>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IActionParams_Union> Pack(FlatBufferBuilder builder, IActionParams_UnionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		IActionParams_Union_0 data_0_type = ((_o.Data0 != null) ? _o.Data0.Type : IActionParams_Union_0.NONE);
		int data_0Offset = ((_o.Data0 != null) ? IActionParams_Union_0Union.Pack(builder, _o.Data0) : 0);
		IActionParams_Union_1 data_1_type = ((_o.Data1 != null) ? _o.Data1.Type : IActionParams_Union_1.NONE);
		int data_1Offset = ((_o.Data1 != null) ? IActionParams_Union_1Union.Pack(builder, _o.Data1) : 0);
		return CreateIActionParams_Union(builder, _o.UnionIndex, data_0_type, data_0Offset, data_1_type, data_1Offset);
	}
}
