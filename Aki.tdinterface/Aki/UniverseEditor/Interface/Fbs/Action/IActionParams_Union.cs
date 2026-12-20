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

	public IChangeTrialCharacterTeamUi Data0AsIChangeTrialCharacterTeamUi()
	{
		return this.Data0<IChangeTrialCharacterTeamUi>().Value;
	}

	public ISwitchTargetAssistCharacter Data0AsISwitchTargetAssistCharacter()
	{
		return this.Data0<ISwitchTargetAssistCharacter>().Value;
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

	public IRotateSceneItem Data0AsIRotateSceneItem()
	{
		return this.Data0<IRotateSceneItem>().Value;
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

	public IAxisLockScreenConfig Data0AsIAxisLockScreenConfig()
	{
		return this.Data0<IAxisLockScreenConfig>().Value;
	}

	public IAdjustPlayerCamera Data0AsIAdjustPlayerCamera()
	{
		return this.Data0<IAdjustPlayerCamera>().Value;
	}

	public IRestorePlayerCameraAdjustment Data0AsIRestorePlayerCameraAdjustment()
	{
		return this.Data0<IRestorePlayerCameraAdjustment>().Value;
	}

	public IAdjustPlayerCameraGravity Data0AsIAdjustPlayerCameraGravity()
	{
		return this.Data0<IAdjustPlayerCameraGravity>().Value;
	}

	public IEnterMovieCamera Data0AsIEnterMovieCamera()
	{
		return this.Data0<IEnterMovieCamera>().Value;
	}

	public IExitMovieCamera Data0AsIExitMovieCamera()
	{
		return this.Data0<IExitMovieCamera>().Value;
	}

	public IResetPlayerCameraFocus Data0AsIResetPlayerCameraFocus()
	{
		return this.Data0<IResetPlayerCameraFocus>().Value;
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

	public IPlayPlayerRoleMontage Data1AsIPlayPlayerRoleMontage()
	{
		return this.Data1<IPlayPlayerRoleMontage>().Value;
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

	public IAdjustRadioSystem Data1AsIAdjustRadioSystem()
	{
		return this.Data1<IAdjustRadioSystem>().Value;
	}
}
