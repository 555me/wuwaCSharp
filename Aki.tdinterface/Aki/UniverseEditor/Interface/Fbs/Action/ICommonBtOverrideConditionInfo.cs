using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtOverrideConditionInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtPlaceholderTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtPlaceholderTargetType.Action;
			}
			return (ECommonBtPlaceholderTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICondition2_Union ConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ICondition2_Union.NONE;
			}
			return (ICondition2_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonBtOverrideConditionInfo GetRootAsICommonBtOverrideConditionInfo(ByteBuffer _bb)
	{
		return GetRootAsICommonBtOverrideConditionInfo(_bb, default);
	}

	public static ICommonBtOverrideConditionInfo GetRootAsICommonBtOverrideConditionInfo(ByteBuffer _bb, ICommonBtOverrideConditionInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtOverrideConditionInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Condition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICondition2 ConditionAsICondition2()
	{
		return this.Condition<ICondition2>().Value;
	}

	public ICompareVarCondition ConditionAsICompareVarCondition()
	{
		return this.Condition<ICompareVarCondition>().Value;
	}

	public IQuestStateEqualCondition ConditionAsIQuestStateEqualCondition()
	{
		return this.Condition<IQuestStateEqualCondition>().Value;
	}

	public ICompareExploreLevelCondition ConditionAsICompareExploreLevelCondition()
	{
		return this.Condition<ICompareExploreLevelCondition>().Value;
	}

	public ICompareCalabashLevelCondition ConditionAsICompareCalabashLevelCondition()
	{
		return this.Condition<ICompareCalabashLevelCondition>().Value;
	}

	public ICompareLiftCondition ConditionAsICompareLiftCondition()
	{
		return this.Condition<ICompareLiftCondition>().Value;
	}

	public ICompareEntityStateCondition ConditionAsICompareEntityStateCondition()
	{
		return this.Condition<ICompareEntityStateCondition>().Value;
	}

	public ICompareNpcPerformStateCondition ConditionAsICompareNpcPerformStateCondition()
	{
		return this.Condition<ICompareNpcPerformStateCondition>().Value;
	}

	public ICheckTreasureBeenClaimedCondition ConditionAsICheckTreasureBeenClaimedCondition()
	{
		return this.Condition<ICheckTreasureBeenClaimedCondition>().Value;
	}

	public ICompareEntityGroupStateCondition ConditionAsICompareEntityGroupStateCondition()
	{
		return this.Condition<ICompareEntityGroupStateCondition>().Value;
	}

	public ICompareEntitySelfStateCondition ConditionAsICompareEntitySelfStateCondition()
	{
		return this.Condition<ICompareEntitySelfStateCondition>().Value;
	}

	public ICompareLevelPlayRewardStateCondition ConditionAsICompareLevelPlayRewardStateCondition()
	{
		return this.Condition<ICompareLevelPlayRewardStateCondition>().Value;
	}

	public IHourToHourCondition ConditionAsIHourToHourCondition()
	{
		return this.Condition<IHourToHourCondition>().Value;
	}

	public IRangeSphere ConditionAsIRangeSphere()
	{
		return this.Condition<IRangeSphere>().Value;
	}

	public ICheckItems ConditionAsICheckItems()
	{
		return this.Condition<ICheckItems>().Value;
	}

	public IHasBuff ConditionAsIHasBuff()
	{
		return this.Condition<IHasBuff>().Value;
	}

	public ICheckSystemFunction ConditionAsICheckSystemFunction()
	{
		return this.Condition<ICheckSystemFunction>().Value;
	}

	public ICheckAiState ConditionAsICheckAiState()
	{
		return this.Condition<ICheckAiState>().Value;
	}

	public ICompareDungeonId ConditionAsICompareDungeonId()
	{
		return this.Condition<ICompareDungeonId>().Value;
	}

	public ICompareTimePeriod ConditionAsICompareTimePeriod()
	{
		return this.Condition<ICompareTimePeriod>().Value;
	}

	public ICompareWeather ConditionAsICompareWeather()
	{
		return this.Condition<ICompareWeather>().Value;
	}

	public ICheckLevelPlayState ConditionAsICheckLevelPlayState()
	{
		return this.Condition<ICheckLevelPlayState>().Value;
	}

	public ICheckLevelPlayCompleteNumber ConditionAsICheckLevelPlayCompleteNumber()
	{
		return this.Condition<ICheckLevelPlayCompleteNumber>().Value;
	}

	public ICheckLevelPlayChildQuestFinished ConditionAsICheckLevelPlayChildQuestFinished()
	{
		return this.Condition<ICheckLevelPlayChildQuestFinished>().Value;
	}

	public ICheckCurrentRole ConditionAsICheckCurrentRole()
	{
		return this.Condition<ICheckCurrentRole>().Value;
	}

	public ICheckPlayerGender ConditionAsICheckPlayerGender()
	{
		return this.Condition<ICheckPlayerGender>().Value;
	}

	public ICheckInCombat ConditionAsICheckInCombat()
	{
		return this.Condition<ICheckInCombat>().Value;
	}

	public ICheckHasFollowShooter ConditionAsICheckHasFollowShooter()
	{
		return this.Condition<ICheckHasFollowShooter>().Value;
	}

	public ICheckFollowShooterActive ConditionAsICheckFollowShooterActive()
	{
		return this.Condition<ICheckFollowShooterActive>().Value;
	}

	public ICheckChildQuestFinished ConditionAsICheckChildQuestFinished()
	{
		return this.Condition<ICheckChildQuestFinished>().Value;
	}

	public ICheckSyncLevelPlayCompleteNumber ConditionAsICheckSyncLevelPlayCompleteNumber()
	{
		return this.Condition<ICheckSyncLevelPlayCompleteNumber>().Value;
	}

	public ICheckCrossSceneSyncKillMonsterFinished ConditionAsICheckCrossSceneSyncKillMonsterFinished()
	{
		return this.Condition<ICheckCrossSceneSyncKillMonsterFinished>().Value;
	}

	public ICheckNodeStatus ConditionAsICheckNodeStatus()
	{
		return this.Condition<ICheckNodeStatus>().Value;
	}

	public ICheckChildQuestStatus ConditionAsICheckChildQuestStatus()
	{
		return this.Condition<ICheckChildQuestStatus>().Value;
	}

	public ICheckEntitiesExist ConditionAsICheckEntitiesExist()
	{
		return this.Condition<ICheckEntitiesExist>().Value;
	}

	public ICheckPlayerPosition ConditionAsICheckPlayerPosition()
	{
		return this.Condition<ICheckPlayerPosition>().Value;
	}

	public ICheckEntityPosition ConditionAsICheckEntityPosition()
	{
		return this.Condition<ICheckEntityPosition>().Value;
	}

	public ICheckDungeonFinish ConditionAsICheckDungeonFinish()
	{
		return this.Condition<ICheckDungeonFinish>().Value;
	}

	public ICheckEntityIsVisibility ConditionAsICheckEntityIsVisibility()
	{
		return this.Condition<ICheckEntityIsVisibility>().Value;
	}

	public IComparePlayerMotionState ConditionAsIComparePlayerMotionState()
	{
		return this.Condition<IComparePlayerMotionState>().Value;
	}

	public IComparePlayerMotionState2 ConditionAsIComparePlayerMotionState2()
	{
		return this.Condition<IComparePlayerMotionState2>().Value;
	}

	public ICheckDataLayerCondition ConditionAsICheckDataLayerCondition()
	{
		return this.Condition<ICheckDataLayerCondition>().Value;
	}

	public ICheckHookLockPointCondition ConditionAsICheckHookLockPointCondition()
	{
		return this.Condition<ICheckHookLockPointCondition>().Value;
	}

	public ICheckPlayerSkillReadyCondition ConditionAsICheckPlayerSkillReadyCondition()
	{
		return this.Condition<ICheckPlayerSkillReadyCondition>().Value;
	}

	public ICheckPlayerUseSkillCondition ConditionAsICheckPlayerUseSkillCondition()
	{
		return this.Condition<ICheckPlayerUseSkillCondition>().Value;
	}

	public ICheckPlayerStateRestrictionCondition ConditionAsICheckPlayerStateRestrictionCondition()
	{
		return this.Condition<ICheckPlayerStateRestrictionCondition>().Value;
	}

	public ICheckLordGymFinishCondition ConditionAsICheckLordGymFinishCondition()
	{
		return this.Condition<ICheckLordGymFinishCondition>().Value;
	}

	public ICheckCalabashDevelopRewardCondition ConditionAsICheckCalabashDevelopRewardCondition()
	{
		return this.Condition<ICheckCalabashDevelopRewardCondition>().Value;
	}

	public ICompareFishingPrestigeLevelCondition ConditionAsICompareFishingPrestigeLevelCondition()
	{
		return this.Condition<ICompareFishingPrestigeLevelCondition>().Value;
	}

	public ICheckCertainFishingItemCount ConditionAsICheckCertainFishingItemCount()
	{
		return this.Condition<ICheckCertainFishingItemCount>().Value;
	}

	public ICompleteCertainFishingEntrust ConditionAsICompleteCertainFishingEntrust()
	{
		return this.Condition<ICompleteCertainFishingEntrust>().Value;
	}

	public ICompareFishingBoatState ConditionAsICompareFishingBoatState()
	{
		return this.Condition<ICompareFishingBoatState>().Value;
	}

	public ICheckJigsawInfoCondition ConditionAsICheckJigsawInfoCondition()
	{
		return this.Condition<ICheckJigsawInfoCondition>().Value;
	}

	public ICheckGameplayTagCondition ConditionAsICheckGameplayTagCondition()
	{
		return this.Condition<ICheckGameplayTagCondition>().Value;
	}

	public ICheckFormationRoleInfoCondition ConditionAsICheckFormationRoleInfoCondition()
	{
		return this.Condition<ICheckFormationRoleInfoCondition>().Value;
	}

	public ICheckTargetAttributeCondition ConditionAsICheckTargetAttributeCondition()
	{
		return this.Condition<ICheckTargetAttributeCondition>().Value;
	}

	public ICheckRogueAbilitySelectCondition ConditionAsICheckRogueAbilitySelectCondition()
	{
		return this.Condition<ICheckRogueAbilitySelectCondition>().Value;
	}

	public ICheckDirectionCondition ConditionAsICheckDirectionCondition()
	{
		return this.Condition<ICheckDirectionCondition>().Value;
	}

	public ICheckSceneItemDirectionCondition ConditionAsICheckSceneItemDirectionCondition()
	{
		return this.Condition<ICheckSceneItemDirectionCondition>().Value;
	}

	public ICheckPlayerFaceToCondition ConditionAsICheckPlayerFaceToCondition()
	{
		return this.Condition<ICheckPlayerFaceToCondition>().Value;
	}

	public ICheckPlayerCanJoinActivityCondition ConditionAsICheckPlayerCanJoinActivityCondition()
	{
		return this.Condition<ICheckPlayerCanJoinActivityCondition>().Value;
	}

	public ICheckSystemStateCondition ConditionAsICheckSystemStateCondition()
	{
		return this.Condition<ICheckSystemStateCondition>().Value;
	}

	public ICheckInRangeCondition ConditionAsICheckInRangeCondition()
	{
		return this.Condition<ICheckInRangeCondition>().Value;
	}

	public ICheckInRangeProperlyCondition ConditionAsICheckInRangeProperlyCondition()
	{
		return this.Condition<ICheckInRangeProperlyCondition>().Value;
	}

	public ICheckEntityLockedCondition ConditionAsICheckEntityLockedCondition()
	{
		return this.Condition<ICheckEntityLockedCondition>().Value;
	}

	public ICompareTeammateDieCondition ConditionAsICompareTeammateDieCondition()
	{
		return this.Condition<ICompareTeammateDieCondition>().Value;
	}

	public IListenEntitySelfEventCondition ConditionAsIListenEntitySelfEventCondition()
	{
		return this.Condition<IListenEntitySelfEventCondition>().Value;
	}

	public ICheckEntityDistanceCondition ConditionAsICheckEntityDistanceCondition()
	{
		return this.Condition<ICheckEntityDistanceCondition>().Value;
	}

	public ICheckEntityHasSceneItemAttributeTag ConditionAsICheckEntityHasSceneItemAttributeTag()
	{
		return this.Condition<ICheckEntityHasSceneItemAttributeTag>().Value;
	}

	public IListenEntityThroughPortal ConditionAsIListenEntityThroughPortal()
	{
		return this.Condition<IListenEntityThroughPortal>().Value;
	}

	public ICheckTeleControlState ConditionAsICheckTeleControlState()
	{
		return this.Condition<ICheckTeleControlState>().Value;
	}

	public ICustomJsonCondition ConditionAsICustomJsonCondition()
	{
		return this.Condition<ICustomJsonCondition>().Value;
	}

	public ICheckChessWinner ConditionAsICheckChessWinner()
	{
		return this.Condition<ICheckChessWinner>().Value;
	}

	public ICheckVehicleCondition ConditionAsICheckVehicleCondition()
	{
		return this.Condition<ICheckVehicleCondition>().Value;
	}

	public ICheckMechState ConditionAsICheckMechState()
	{
		return this.Condition<ICheckMechState>().Value;
	}

	public ICheckExploreSkillState ConditionAsICheckExploreSkillState()
	{
		return this.Condition<ICheckExploreSkillState>().Value;
	}

	public ICompareAlertValue ConditionAsICompareAlertValue()
	{
		return this.Condition<ICompareAlertValue>().Value;
	}

	public ICheckEntityGravityDirection ConditionAsICheckEntityGravityDirection()
	{
		return this.Condition<ICheckEntityGravityDirection>().Value;
	}

	public ICheckCollectAnimalParts ConditionAsICheckCollectAnimalParts()
	{
		return this.Condition<ICheckCollectAnimalParts>().Value;
	}

	public ICheckPreloadComplete ConditionAsICheckPreloadComplete()
	{
		return this.Condition<ICheckPreloadComplete>().Value;
	}

	public ICheckFinishLoading ConditionAsICheckFinishLoading()
	{
		return this.Condition<ICheckFinishLoading>().Value;
	}

	public ICheckFishingPointHasFish ConditionAsICheckFishingPointHasFish()
	{
		return this.Condition<ICheckFishingPointHasFish>().Value;
	}

	public ICheckFishingCageFillingRatio ConditionAsICheckFishingCageFillingRatio()
	{
		return this.Condition<ICheckFishingCageFillingRatio>().Value;
	}

	public ICompareFishingTechLevel ConditionAsICompareFishingTechLevel()
	{
		return this.Condition<ICompareFishingTechLevel>().Value;
	}

	public ICheckGuestCharacter ConditionAsICheckGuestCharacter()
	{
		return this.Condition<ICheckGuestCharacter>().Value;
	}

	public ICheckSubLevelState ConditionAsICheckSubLevelState()
	{
		return this.Condition<ICheckSubLevelState>().Value;
	}

	public IComparePlayerNumInDungeon ConditionAsIComparePlayerNumInDungeon()
	{
		return this.Condition<IComparePlayerNumInDungeon>().Value;
	}

	public ICheckAlertAreaEnabled ConditionAsICheckAlertAreaEnabled()
	{
		return this.Condition<ICheckAlertAreaEnabled>().Value;
	}

	public ICheckClientEvent ConditionAsICheckClientEvent()
	{
		return this.Condition<ICheckClientEvent>().Value;
	}

	public ICheckIsGramophonePlayingMusic ConditionAsICheckIsGramophonePlayingMusic()
	{
		return this.Condition<ICheckIsGramophonePlayingMusic>().Value;
	}

	public ICheckEntityReward ConditionAsICheckEntityReward()
	{
		return this.Condition<ICheckEntityReward>().Value;
	}

	public ICheckDungeonHasSaveConfig ConditionAsICheckDungeonHasSaveConfig()
	{
		return this.Condition<ICheckDungeonHasSaveConfig>().Value;
	}

	public ICheckSystemEventBvb ConditionAsICheckSystemEventBvb()
	{
		return this.Condition<ICheckSystemEventBvb>().Value;
	}

	public ICheckDangoCultivationProgress ConditionAsICheckDangoCultivationProgress()
	{
		return this.Condition<ICheckDangoCultivationProgress>().Value;
	}

	public ICheckPlayerMoraleLevelRange ConditionAsICheckPlayerMoraleLevelRange()
	{
		return this.Condition<ICheckPlayerMoraleLevelRange>().Value;
	}

	public ICheckIsGlobalTimeScaleEnabled ConditionAsICheckIsGlobalTimeScaleEnabled()
	{
		return this.Condition<ICheckIsGlobalTimeScaleEnabled>().Value;
	}

	public ISaveConfigEnterMethod ConditionAsISaveConfigEnterMethod()
	{
		return this.Condition<ISaveConfigEnterMethod>().Value;
	}

	public ICheckIsEntityTimeScaleEnabled ConditionAsICheckIsEntityTimeScaleEnabled()
	{
		return this.Condition<ICheckIsEntityTimeScaleEnabled>().Value;
	}

	public ICheckIsCharacterHoldingHands ConditionAsICheckIsCharacterHoldingHands()
	{
		return this.Condition<ICheckIsCharacterHoldingHands>().Value;
	}

	public ICheckIsTrackingCurrentQuest ConditionAsICheckIsTrackingCurrentQuest()
	{
		return this.Condition<ICheckIsTrackingCurrentQuest>().Value;
	}

	public ICheckIsTrackingQuest ConditionAsICheckIsTrackingQuest()
	{
		return this.Condition<ICheckIsTrackingQuest>().Value;
	}

	public ICheckMusicEvent ConditionAsICheckMusicEvent()
	{
		return this.Condition<ICheckMusicEvent>().Value;
	}

	public ICompareGameDifficulty ConditionAsICompareGameDifficulty()
	{
		return this.Condition<ICompareGameDifficulty>().Value;
	}

	public ICheckPhotographCameraParam ConditionAsICheckPhotographCameraParam()
	{
		return this.Condition<ICheckPhotographCameraParam>().Value;
	}

	public ICheckEntityHasBuff ConditionAsICheckEntityHasBuff()
	{
		return this.Condition<ICheckEntityHasBuff>().Value;
	}

	public ICheckEntityBuffStack ConditionAsICheckEntityBuffStack()
	{
		return this.Condition<ICheckEntityBuffStack>().Value;
	}

	public ICheckAvailableSunSpiritCount ConditionAsICheckAvailableSunSpiritCount()
	{
		return this.Condition<ICheckAvailableSunSpiritCount>().Value;
	}

	public ICheckPlayerEnterClientTriggerDir ConditionAsICheckPlayerEnterClientTriggerDir()
	{
		return this.Condition<ICheckPlayerEnterClientTriggerDir>().Value;
	}

	public ICheckPlayerRelativeDistance ConditionAsICheckPlayerRelativeDistance()
	{
		return this.Condition<ICheckPlayerRelativeDistance>().Value;
	}

	public ICheckPlayerRelativeAngle ConditionAsICheckPlayerRelativeAngle()
	{
		return this.Condition<ICheckPlayerRelativeAngle>().Value;
	}

	public ICheckHonamiStoryGetItem ConditionAsICheckHonamiStoryGetItem()
	{
		return this.Condition<ICheckHonamiStoryGetItem>().Value;
	}

	public ICheckHonamiStoryEquipItem ConditionAsICheckHonamiStoryEquipItem()
	{
		return this.Condition<ICheckHonamiStoryEquipItem>().Value;
	}

	public ICheckHonamiStoryActivateTalent ConditionAsICheckHonamiStoryActivateTalent()
	{
		return this.Condition<ICheckHonamiStoryActivateTalent>().Value;
	}

	public ICheckHonamiStoryUnlockSlot ConditionAsICheckHonamiStoryUnlockSlot()
	{
		return this.Condition<ICheckHonamiStoryUnlockSlot>().Value;
	}

	public ICheckHonamiStoryLifeSupportLevel ConditionAsICheckHonamiStoryLifeSupportLevel()
	{
		return this.Condition<ICheckHonamiStoryLifeSupportLevel>().Value;
	}

	public ICheckHonamiStoryTowerComplete ConditionAsICheckHonamiStoryTowerComplete()
	{
		return this.Condition<ICheckHonamiStoryTowerComplete>().Value;
	}

	public ICheckHonamiStoryPlayerCorruptedLevel ConditionAsICheckHonamiStoryPlayerCorruptedLevel()
	{
		return this.Condition<ICheckHonamiStoryPlayerCorruptedLevel>().Value;
	}

	public ICheckHonamiStoryUnlockMascot ConditionAsICheckHonamiStoryUnlockMascot()
	{
		return this.Condition<ICheckHonamiStoryUnlockMascot>().Value;
	}

	public ICheckHonamiStoryChestOpenTime ConditionAsICheckHonamiStoryChestOpenTime()
	{
		return this.Condition<ICheckHonamiStoryChestOpenTime>().Value;
	}

	public ICheckHonamiStorySuccessfulEvacuation ConditionAsICheckHonamiStorySuccessfulEvacuation()
	{
		return this.Condition<ICheckHonamiStorySuccessfulEvacuation>().Value;
	}

	public ICheckBvbChallengeState ConditionAsICheckBvbChallengeState()
	{
		return this.Condition<ICheckBvbChallengeState>().Value;
	}

	public ICheckBvbActivityRank ConditionAsICheckBvbActivityRank()
	{
		return this.Condition<ICheckBvbActivityRank>().Value;
	}

	public ICheckDiceGameChallengeState ConditionAsICheckDiceGameChallengeState()
	{
		return this.Condition<ICheckDiceGameChallengeState>().Value;
	}

	public ICompareDiceGameRankLevel ConditionAsICompareDiceGameRankLevel()
	{
		return this.Condition<ICompareDiceGameRankLevel>().Value;
	}

	public ICheckCollectedSunSpiritCount ConditionAsICheckCollectedSunSpiritCount()
	{
		return this.Condition<ICheckCollectedSunSpiritCount>().Value;
	}

	public ICheckTargetSunSpiritCollected ConditionAsICheckTargetSunSpiritCollected()
	{
		return this.Condition<ICheckTargetSunSpiritCollected>().Value;
	}

	public ICheckPlayerIsInDeadEyeProcess ConditionAsICheckPlayerIsInDeadEyeProcess()
	{
		return this.Condition<ICheckPlayerIsInDeadEyeProcess>().Value;
	}

	public ICheckEntitySelfDirection ConditionAsICheckEntitySelfDirection()
	{
		return this.Condition<ICheckEntitySelfDirection>().Value;
	}

	public ICheckDollGrabItemComboAchievedInOnceDelivery ConditionAsICheckDollGrabItemComboAchievedInOnceDelivery()
	{
		return this.Condition<ICheckDollGrabItemComboAchievedInOnceDelivery>().Value;
	}

	public ICheckDollGrabShowcaseItemComboAchieved ConditionAsICheckDollGrabShowcaseItemComboAchieved()
	{
		return this.Condition<ICheckDollGrabShowcaseItemComboAchieved>().Value;
	}

	public ICheckRoverRogueAbilitySelectCondition ConditionAsICheckRoverRogueAbilitySelectCondition()
	{
		return this.Condition<ICheckRoverRogueAbilitySelectCondition>().Value;
	}

	public ICheckDarkTidePoisonCircleShrinkFinished ConditionAsICheckDarkTidePoisonCircleShrinkFinished()
	{
		return this.Condition<ICheckDarkTidePoisonCircleShrinkFinished>().Value;
	}

	public ICheckDarkTideCurrentStage ConditionAsICheckDarkTideCurrentStage()
	{
		return this.Condition<ICheckDarkTideCurrentStage>().Value;
	}

	public ICheckDollGrabMachineFinished ConditionAsICheckDollGrabMachineFinished()
	{
		return this.Condition<ICheckDollGrabMachineFinished>().Value;
	}

	public ICheckTrafficBlocked ConditionAsICheckTrafficBlocked()
	{
		return this.Condition<ICheckTrafficBlocked>().Value;
	}

	public ICheckDrinksPreferenceLevel ConditionAsICheckDrinksPreferenceLevel()
	{
		return this.Condition<ICheckDrinksPreferenceLevel>().Value;
	}

	public ICheckPlayerIsInMotorcycleCruise ConditionAsICheckPlayerIsInMotorcycleCruise()
	{
		return this.Condition<ICheckPlayerIsInMotorcycleCruise>().Value;
	}

	public ICheckPlayerIsControlledByAi ConditionAsICheckPlayerIsControlledByAi()
	{
		return this.Condition<ICheckPlayerIsControlledByAi>().Value;
	}

	public ICheckTetrisEndlessScore ConditionAsICheckTetrisEndlessScore()
	{
		return this.Condition<ICheckTetrisEndlessScore>().Value;
	}

	public ICheckDartLevelComplete ConditionAsICheckDartLevelComplete()
	{
		return this.Condition<ICheckDartLevelComplete>().Value;
	}

	public ICheckAtlasUnlocked ConditionAsICheckAtlasUnlocked()
	{
		return this.Condition<ICheckAtlasUnlocked>().Value;
	}

	public ICheckSheriffUnlockEnding ConditionAsICheckSheriffUnlockEnding()
	{
		return this.Condition<ICheckSheriffUnlockEnding>().Value;
	}

	public ICheckIsInDragActorPlay ConditionAsICheckIsInDragActorPlay()
	{
		return this.Condition<ICheckIsInDragActorPlay>().Value;
	}

	public ICheckIsInDollGrabGamePlay ConditionAsICheckIsInDollGrabGamePlay()
	{
		return this.Condition<ICheckIsInDollGrabGamePlay>().Value;
	}

	public ICheckIsInDartGameplay ConditionAsICheckIsInDartGameplay()
	{
		return this.Condition<ICheckIsInDartGameplay>().Value;
	}

	public ICheckIsInRideFlyingCarGameplay ConditionAsICheckIsInRideFlyingCarGameplay()
	{
		return this.Condition<ICheckIsInRideFlyingCarGameplay>().Value;
	}

	public ICheckEntityPrefabPerformanceType ConditionAsICheckEntityPrefabPerformanceType()
	{
		return this.Condition<ICheckEntityPrefabPerformanceType>().Value;
	}

	public ICheckIsSupportedWalking ConditionAsICheckIsSupportedWalking()
	{
		return this.Condition<ICheckIsSupportedWalking>().Value;
	}

	public ICheckGiantStableValue ConditionAsICheckGiantStableValue()
	{
		return this.Condition<ICheckGiantStableValue>().Value;
	}

	public ICheckGiantTotalProgressCanActivateNode ConditionAsICheckGiantTotalProgressCanActivateNode()
	{
		return this.Condition<ICheckGiantTotalProgressCanActivateNode>().Value;
	}

	public ICheckGiantTotalProgressInteractActivatedNode ConditionAsICheckGiantTotalProgressInteractActivatedNode()
	{
		return this.Condition<ICheckGiantTotalProgressInteractActivatedNode>().Value;
	}

	public ICheckGiantRegionCultivationTriggeredUpgradeLevel ConditionAsICheckGiantRegionCultivationTriggeredUpgradeLevel()
	{
		return this.Condition<ICheckGiantRegionCultivationTriggeredUpgradeLevel>().Value;
	}

	public ICheckElementalBoxState ConditionAsICheckElementalBoxState()
	{
		return this.Condition<ICheckElementalBoxState>().Value;
	}

	public ICheckIsTargetHoldElementalBox ConditionAsICheckIsTargetHoldElementalBox()
	{
		return this.Condition<ICheckIsTargetHoldElementalBox>().Value;
	}

	public ICheckElementalEffectActive ConditionAsICheckElementalEffectActive()
	{
		return this.Condition<ICheckElementalEffectActive>().Value;
	}

	public ICheckElementalWaterBoxStagnationSeq ConditionAsICheckElementalWaterBoxStagnationSeq()
	{
		return this.Condition<ICheckElementalWaterBoxStagnationSeq>().Value;
	}

	public ICompareSeasonAndWeather ConditionAsICompareSeasonAndWeather()
	{
		return this.Condition<ICompareSeasonAndWeather>().Value;
	}

	public ICheckIsSpecialWeatherUnlocked ConditionAsICheckIsSpecialWeatherUnlocked()
	{
		return this.Condition<ICheckIsSpecialWeatherUnlocked>().Value;
	}

	public ICheckCollectiblesDetectionAllowed ConditionAsICheckCollectiblesDetectionAllowed()
	{
		return this.Condition<ICheckCollectiblesDetectionAllowed>().Value;
	}

	public static Offset<ICommonBtOverrideConditionInfo> CreateICommonBtOverrideConditionInfo(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType Type = ECommonBtPlaceholderTargetType.Action, ICondition2_Union Condition_type = ICondition2_Union.NONE, int ConditionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCondition(builder, ConditionOffset);
		AddConditionType(builder, Condition_type);
		AddType(builder, Type);
		return EndICommonBtOverrideConditionInfo(builder);
	}

	public static void StartICommonBtOverrideConditionInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionType(FlatBufferBuilder builder, ICondition2_Union conditionType)
	{
		builder.AddByte(1, (byte)conditionType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, int conditionOffset)
	{
		builder.AddOffset(2, conditionOffset, 0);
	}

	public static Offset<ICommonBtOverrideConditionInfo> EndICommonBtOverrideConditionInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtOverrideConditionInfo>(builder.EndTable());
	}

	public ICommonBtOverrideConditionInfoT UnPack()
	{
		ICommonBtOverrideConditionInfoT commonBtOverrideConditionInfoT = new ICommonBtOverrideConditionInfoT();
		UnPackTo(commonBtOverrideConditionInfoT);
		return commonBtOverrideConditionInfoT;
	}

	public void UnPackTo(ICommonBtOverrideConditionInfoT _o)
	{
		_o.Type = Type;
		_o.Condition = new ICondition2_UnionUnion();
		_o.Condition.Type = ConditionType;
		switch (ConditionType)
		{
		case ICondition2_Union.ICondition2:
			_o.Condition.Value = (this.Condition<ICondition2>().HasValue ? this.Condition<ICondition2>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareVarCondition:
			_o.Condition.Value = (this.Condition<ICompareVarCondition>().HasValue ? this.Condition<ICompareVarCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IQuestStateEqualCondition:
			_o.Condition.Value = (this.Condition<IQuestStateEqualCondition>().HasValue ? this.Condition<IQuestStateEqualCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareExploreLevelCondition:
			_o.Condition.Value = (this.Condition<ICompareExploreLevelCondition>().HasValue ? this.Condition<ICompareExploreLevelCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareCalabashLevelCondition:
			_o.Condition.Value = (this.Condition<ICompareCalabashLevelCondition>().HasValue ? this.Condition<ICompareCalabashLevelCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareLiftCondition:
			_o.Condition.Value = (this.Condition<ICompareLiftCondition>().HasValue ? this.Condition<ICompareLiftCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareEntityStateCondition:
			_o.Condition.Value = (this.Condition<ICompareEntityStateCondition>().HasValue ? this.Condition<ICompareEntityStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareNpcPerformStateCondition:
			_o.Condition.Value = (this.Condition<ICompareNpcPerformStateCondition>().HasValue ? this.Condition<ICompareNpcPerformStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTreasureBeenClaimedCondition:
			_o.Condition.Value = (this.Condition<ICheckTreasureBeenClaimedCondition>().HasValue ? this.Condition<ICheckTreasureBeenClaimedCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareEntityGroupStateCondition:
			_o.Condition.Value = (this.Condition<ICompareEntityGroupStateCondition>().HasValue ? this.Condition<ICompareEntityGroupStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareEntitySelfStateCondition:
			_o.Condition.Value = (this.Condition<ICompareEntitySelfStateCondition>().HasValue ? this.Condition<ICompareEntitySelfStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareLevelPlayRewardStateCondition:
			_o.Condition.Value = (this.Condition<ICompareLevelPlayRewardStateCondition>().HasValue ? this.Condition<ICompareLevelPlayRewardStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IHourToHourCondition:
			_o.Condition.Value = (this.Condition<IHourToHourCondition>().HasValue ? this.Condition<IHourToHourCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IRangeSphere:
			_o.Condition.Value = (this.Condition<IRangeSphere>().HasValue ? this.Condition<IRangeSphere>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckItems:
			_o.Condition.Value = (this.Condition<ICheckItems>().HasValue ? this.Condition<ICheckItems>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IHasBuff:
			_o.Condition.Value = (this.Condition<IHasBuff>().HasValue ? this.Condition<IHasBuff>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSystemFunction:
			_o.Condition.Value = (this.Condition<ICheckSystemFunction>().HasValue ? this.Condition<ICheckSystemFunction>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckAiState:
			_o.Condition.Value = (this.Condition<ICheckAiState>().HasValue ? this.Condition<ICheckAiState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareDungeonId:
			_o.Condition.Value = (this.Condition<ICompareDungeonId>().HasValue ? this.Condition<ICompareDungeonId>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareTimePeriod:
			_o.Condition.Value = (this.Condition<ICompareTimePeriod>().HasValue ? this.Condition<ICompareTimePeriod>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareWeather:
			_o.Condition.Value = (this.Condition<ICompareWeather>().HasValue ? this.Condition<ICompareWeather>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckLevelPlayState:
			_o.Condition.Value = (this.Condition<ICheckLevelPlayState>().HasValue ? this.Condition<ICheckLevelPlayState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckLevelPlayCompleteNumber:
			_o.Condition.Value = (this.Condition<ICheckLevelPlayCompleteNumber>().HasValue ? this.Condition<ICheckLevelPlayCompleteNumber>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckLevelPlayChildQuestFinished:
			_o.Condition.Value = (this.Condition<ICheckLevelPlayChildQuestFinished>().HasValue ? this.Condition<ICheckLevelPlayChildQuestFinished>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCurrentRole:
			_o.Condition.Value = (this.Condition<ICheckCurrentRole>().HasValue ? this.Condition<ICheckCurrentRole>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerGender:
			_o.Condition.Value = (this.Condition<ICheckPlayerGender>().HasValue ? this.Condition<ICheckPlayerGender>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckInCombat:
			_o.Condition.Value = (this.Condition<ICheckInCombat>().HasValue ? this.Condition<ICheckInCombat>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHasFollowShooter:
			_o.Condition.Value = (this.Condition<ICheckHasFollowShooter>().HasValue ? this.Condition<ICheckHasFollowShooter>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckFollowShooterActive:
			_o.Condition.Value = (this.Condition<ICheckFollowShooterActive>().HasValue ? this.Condition<ICheckFollowShooterActive>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckChildQuestFinished:
			_o.Condition.Value = (this.Condition<ICheckChildQuestFinished>().HasValue ? this.Condition<ICheckChildQuestFinished>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSyncLevelPlayCompleteNumber:
			_o.Condition.Value = (this.Condition<ICheckSyncLevelPlayCompleteNumber>().HasValue ? this.Condition<ICheckSyncLevelPlayCompleteNumber>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCrossSceneSyncKillMonsterFinished:
			_o.Condition.Value = (this.Condition<ICheckCrossSceneSyncKillMonsterFinished>().HasValue ? this.Condition<ICheckCrossSceneSyncKillMonsterFinished>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckNodeStatus:
			_o.Condition.Value = (this.Condition<ICheckNodeStatus>().HasValue ? this.Condition<ICheckNodeStatus>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckChildQuestStatus:
			_o.Condition.Value = (this.Condition<ICheckChildQuestStatus>().HasValue ? this.Condition<ICheckChildQuestStatus>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntitiesExist:
			_o.Condition.Value = (this.Condition<ICheckEntitiesExist>().HasValue ? this.Condition<ICheckEntitiesExist>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerPosition:
			_o.Condition.Value = (this.Condition<ICheckPlayerPosition>().HasValue ? this.Condition<ICheckPlayerPosition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityPosition:
			_o.Condition.Value = (this.Condition<ICheckEntityPosition>().HasValue ? this.Condition<ICheckEntityPosition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDungeonFinish:
			_o.Condition.Value = (this.Condition<ICheckDungeonFinish>().HasValue ? this.Condition<ICheckDungeonFinish>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityIsVisibility:
			_o.Condition.Value = (this.Condition<ICheckEntityIsVisibility>().HasValue ? this.Condition<ICheckEntityIsVisibility>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IComparePlayerMotionState:
			_o.Condition.Value = (this.Condition<IComparePlayerMotionState>().HasValue ? this.Condition<IComparePlayerMotionState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IComparePlayerMotionState2:
			_o.Condition.Value = (this.Condition<IComparePlayerMotionState2>().HasValue ? this.Condition<IComparePlayerMotionState2>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDataLayerCondition:
			_o.Condition.Value = (this.Condition<ICheckDataLayerCondition>().HasValue ? this.Condition<ICheckDataLayerCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHookLockPointCondition:
			_o.Condition.Value = (this.Condition<ICheckHookLockPointCondition>().HasValue ? this.Condition<ICheckHookLockPointCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerSkillReadyCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerSkillReadyCondition>().HasValue ? this.Condition<ICheckPlayerSkillReadyCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerUseSkillCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerUseSkillCondition>().HasValue ? this.Condition<ICheckPlayerUseSkillCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerStateRestrictionCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerStateRestrictionCondition>().HasValue ? this.Condition<ICheckPlayerStateRestrictionCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckLordGymFinishCondition:
			_o.Condition.Value = (this.Condition<ICheckLordGymFinishCondition>().HasValue ? this.Condition<ICheckLordGymFinishCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCalabashDevelopRewardCondition:
			_o.Condition.Value = (this.Condition<ICheckCalabashDevelopRewardCondition>().HasValue ? this.Condition<ICheckCalabashDevelopRewardCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareFishingPrestigeLevelCondition:
			_o.Condition.Value = (this.Condition<ICompareFishingPrestigeLevelCondition>().HasValue ? this.Condition<ICompareFishingPrestigeLevelCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCertainFishingItemCount:
			_o.Condition.Value = (this.Condition<ICheckCertainFishingItemCount>().HasValue ? this.Condition<ICheckCertainFishingItemCount>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompleteCertainFishingEntrust:
			_o.Condition.Value = (this.Condition<ICompleteCertainFishingEntrust>().HasValue ? this.Condition<ICompleteCertainFishingEntrust>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareFishingBoatState:
			_o.Condition.Value = (this.Condition<ICompareFishingBoatState>().HasValue ? this.Condition<ICompareFishingBoatState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckJigsawInfoCondition:
			_o.Condition.Value = (this.Condition<ICheckJigsawInfoCondition>().HasValue ? this.Condition<ICheckJigsawInfoCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGameplayTagCondition:
			_o.Condition.Value = (this.Condition<ICheckGameplayTagCondition>().HasValue ? this.Condition<ICheckGameplayTagCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckFormationRoleInfoCondition:
			_o.Condition.Value = (this.Condition<ICheckFormationRoleInfoCondition>().HasValue ? this.Condition<ICheckFormationRoleInfoCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTargetAttributeCondition:
			_o.Condition.Value = (this.Condition<ICheckTargetAttributeCondition>().HasValue ? this.Condition<ICheckTargetAttributeCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckRogueAbilitySelectCondition:
			_o.Condition.Value = (this.Condition<ICheckRogueAbilitySelectCondition>().HasValue ? this.Condition<ICheckRogueAbilitySelectCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDirectionCondition:
			_o.Condition.Value = (this.Condition<ICheckDirectionCondition>().HasValue ? this.Condition<ICheckDirectionCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSceneItemDirectionCondition:
			_o.Condition.Value = (this.Condition<ICheckSceneItemDirectionCondition>().HasValue ? this.Condition<ICheckSceneItemDirectionCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerFaceToCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerFaceToCondition>().HasValue ? this.Condition<ICheckPlayerFaceToCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerCanJoinActivityCondition:
			_o.Condition.Value = (this.Condition<ICheckPlayerCanJoinActivityCondition>().HasValue ? this.Condition<ICheckPlayerCanJoinActivityCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSystemStateCondition:
			_o.Condition.Value = (this.Condition<ICheckSystemStateCondition>().HasValue ? this.Condition<ICheckSystemStateCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckInRangeCondition:
			_o.Condition.Value = (this.Condition<ICheckInRangeCondition>().HasValue ? this.Condition<ICheckInRangeCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckInRangeProperlyCondition:
			_o.Condition.Value = (this.Condition<ICheckInRangeProperlyCondition>().HasValue ? this.Condition<ICheckInRangeProperlyCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityLockedCondition:
			_o.Condition.Value = (this.Condition<ICheckEntityLockedCondition>().HasValue ? this.Condition<ICheckEntityLockedCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareTeammateDieCondition:
			_o.Condition.Value = (this.Condition<ICompareTeammateDieCondition>().HasValue ? this.Condition<ICompareTeammateDieCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IListenEntitySelfEventCondition:
			_o.Condition.Value = (this.Condition<IListenEntitySelfEventCondition>().HasValue ? this.Condition<IListenEntitySelfEventCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityDistanceCondition:
			_o.Condition.Value = (this.Condition<ICheckEntityDistanceCondition>().HasValue ? this.Condition<ICheckEntityDistanceCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityHasSceneItemAttributeTag:
			_o.Condition.Value = (this.Condition<ICheckEntityHasSceneItemAttributeTag>().HasValue ? this.Condition<ICheckEntityHasSceneItemAttributeTag>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IListenEntityThroughPortal:
			_o.Condition.Value = (this.Condition<IListenEntityThroughPortal>().HasValue ? this.Condition<IListenEntityThroughPortal>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTeleControlState:
			_o.Condition.Value = (this.Condition<ICheckTeleControlState>().HasValue ? this.Condition<ICheckTeleControlState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICustomJsonCondition:
			_o.Condition.Value = (this.Condition<ICustomJsonCondition>().HasValue ? this.Condition<ICustomJsonCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckChessWinner:
			_o.Condition.Value = (this.Condition<ICheckChessWinner>().HasValue ? this.Condition<ICheckChessWinner>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckVehicleCondition:
			_o.Condition.Value = (this.Condition<ICheckVehicleCondition>().HasValue ? this.Condition<ICheckVehicleCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckMechState:
			_o.Condition.Value = (this.Condition<ICheckMechState>().HasValue ? this.Condition<ICheckMechState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckExploreSkillState:
			_o.Condition.Value = (this.Condition<ICheckExploreSkillState>().HasValue ? this.Condition<ICheckExploreSkillState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareAlertValue:
			_o.Condition.Value = (this.Condition<ICompareAlertValue>().HasValue ? this.Condition<ICompareAlertValue>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityGravityDirection:
			_o.Condition.Value = (this.Condition<ICheckEntityGravityDirection>().HasValue ? this.Condition<ICheckEntityGravityDirection>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCollectAnimalParts:
			_o.Condition.Value = (this.Condition<ICheckCollectAnimalParts>().HasValue ? this.Condition<ICheckCollectAnimalParts>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPreloadComplete:
			_o.Condition.Value = (this.Condition<ICheckPreloadComplete>().HasValue ? this.Condition<ICheckPreloadComplete>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckFinishLoading:
			_o.Condition.Value = (this.Condition<ICheckFinishLoading>().HasValue ? this.Condition<ICheckFinishLoading>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckFishingPointHasFish:
			_o.Condition.Value = (this.Condition<ICheckFishingPointHasFish>().HasValue ? this.Condition<ICheckFishingPointHasFish>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckFishingCageFillingRatio:
			_o.Condition.Value = (this.Condition<ICheckFishingCageFillingRatio>().HasValue ? this.Condition<ICheckFishingCageFillingRatio>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareFishingTechLevel:
			_o.Condition.Value = (this.Condition<ICompareFishingTechLevel>().HasValue ? this.Condition<ICompareFishingTechLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGuestCharacter:
			_o.Condition.Value = (this.Condition<ICheckGuestCharacter>().HasValue ? this.Condition<ICheckGuestCharacter>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSubLevelState:
			_o.Condition.Value = (this.Condition<ICheckSubLevelState>().HasValue ? this.Condition<ICheckSubLevelState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.IComparePlayerNumInDungeon:
			_o.Condition.Value = (this.Condition<IComparePlayerNumInDungeon>().HasValue ? this.Condition<IComparePlayerNumInDungeon>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckAlertAreaEnabled:
			_o.Condition.Value = (this.Condition<ICheckAlertAreaEnabled>().HasValue ? this.Condition<ICheckAlertAreaEnabled>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckClientEvent:
			_o.Condition.Value = (this.Condition<ICheckClientEvent>().HasValue ? this.Condition<ICheckClientEvent>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsGramophonePlayingMusic:
			_o.Condition.Value = (this.Condition<ICheckIsGramophonePlayingMusic>().HasValue ? this.Condition<ICheckIsGramophonePlayingMusic>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityReward:
			_o.Condition.Value = (this.Condition<ICheckEntityReward>().HasValue ? this.Condition<ICheckEntityReward>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDungeonHasSaveConfig:
			_o.Condition.Value = (this.Condition<ICheckDungeonHasSaveConfig>().HasValue ? this.Condition<ICheckDungeonHasSaveConfig>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSystemEventBvb:
			_o.Condition.Value = (this.Condition<ICheckSystemEventBvb>().HasValue ? this.Condition<ICheckSystemEventBvb>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDangoCultivationProgress:
			_o.Condition.Value = (this.Condition<ICheckDangoCultivationProgress>().HasValue ? this.Condition<ICheckDangoCultivationProgress>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerMoraleLevelRange:
			_o.Condition.Value = (this.Condition<ICheckPlayerMoraleLevelRange>().HasValue ? this.Condition<ICheckPlayerMoraleLevelRange>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsGlobalTimeScaleEnabled:
			_o.Condition.Value = (this.Condition<ICheckIsGlobalTimeScaleEnabled>().HasValue ? this.Condition<ICheckIsGlobalTimeScaleEnabled>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ISaveConfigEnterMethod:
			_o.Condition.Value = (this.Condition<ISaveConfigEnterMethod>().HasValue ? this.Condition<ISaveConfigEnterMethod>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsEntityTimeScaleEnabled:
			_o.Condition.Value = (this.Condition<ICheckIsEntityTimeScaleEnabled>().HasValue ? this.Condition<ICheckIsEntityTimeScaleEnabled>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsCharacterHoldingHands:
			_o.Condition.Value = (this.Condition<ICheckIsCharacterHoldingHands>().HasValue ? this.Condition<ICheckIsCharacterHoldingHands>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsTrackingCurrentQuest:
			_o.Condition.Value = (this.Condition<ICheckIsTrackingCurrentQuest>().HasValue ? this.Condition<ICheckIsTrackingCurrentQuest>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsTrackingQuest:
			_o.Condition.Value = (this.Condition<ICheckIsTrackingQuest>().HasValue ? this.Condition<ICheckIsTrackingQuest>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckMusicEvent:
			_o.Condition.Value = (this.Condition<ICheckMusicEvent>().HasValue ? this.Condition<ICheckMusicEvent>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareGameDifficulty:
			_o.Condition.Value = (this.Condition<ICompareGameDifficulty>().HasValue ? this.Condition<ICompareGameDifficulty>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPhotographCameraParam:
			_o.Condition.Value = (this.Condition<ICheckPhotographCameraParam>().HasValue ? this.Condition<ICheckPhotographCameraParam>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityHasBuff:
			_o.Condition.Value = (this.Condition<ICheckEntityHasBuff>().HasValue ? this.Condition<ICheckEntityHasBuff>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityBuffStack:
			_o.Condition.Value = (this.Condition<ICheckEntityBuffStack>().HasValue ? this.Condition<ICheckEntityBuffStack>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckAvailableSunSpiritCount:
			_o.Condition.Value = (this.Condition<ICheckAvailableSunSpiritCount>().HasValue ? this.Condition<ICheckAvailableSunSpiritCount>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerEnterClientTriggerDir:
			_o.Condition.Value = (this.Condition<ICheckPlayerEnterClientTriggerDir>().HasValue ? this.Condition<ICheckPlayerEnterClientTriggerDir>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerRelativeDistance:
			_o.Condition.Value = (this.Condition<ICheckPlayerRelativeDistance>().HasValue ? this.Condition<ICheckPlayerRelativeDistance>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerRelativeAngle:
			_o.Condition.Value = (this.Condition<ICheckPlayerRelativeAngle>().HasValue ? this.Condition<ICheckPlayerRelativeAngle>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryGetItem:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryGetItem>().HasValue ? this.Condition<ICheckHonamiStoryGetItem>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryEquipItem:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryEquipItem>().HasValue ? this.Condition<ICheckHonamiStoryEquipItem>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryActivateTalent:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryActivateTalent>().HasValue ? this.Condition<ICheckHonamiStoryActivateTalent>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryUnlockSlot:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryUnlockSlot>().HasValue ? this.Condition<ICheckHonamiStoryUnlockSlot>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryLifeSupportLevel:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryLifeSupportLevel>().HasValue ? this.Condition<ICheckHonamiStoryLifeSupportLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryTowerComplete:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryTowerComplete>().HasValue ? this.Condition<ICheckHonamiStoryTowerComplete>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryPlayerCorruptedLevel:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryPlayerCorruptedLevel>().HasValue ? this.Condition<ICheckHonamiStoryPlayerCorruptedLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryUnlockMascot:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryUnlockMascot>().HasValue ? this.Condition<ICheckHonamiStoryUnlockMascot>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStoryChestOpenTime:
			_o.Condition.Value = (this.Condition<ICheckHonamiStoryChestOpenTime>().HasValue ? this.Condition<ICheckHonamiStoryChestOpenTime>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckHonamiStorySuccessfulEvacuation:
			_o.Condition.Value = (this.Condition<ICheckHonamiStorySuccessfulEvacuation>().HasValue ? this.Condition<ICheckHonamiStorySuccessfulEvacuation>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckBvbChallengeState:
			_o.Condition.Value = (this.Condition<ICheckBvbChallengeState>().HasValue ? this.Condition<ICheckBvbChallengeState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckBvbActivityRank:
			_o.Condition.Value = (this.Condition<ICheckBvbActivityRank>().HasValue ? this.Condition<ICheckBvbActivityRank>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDiceGameChallengeState:
			_o.Condition.Value = (this.Condition<ICheckDiceGameChallengeState>().HasValue ? this.Condition<ICheckDiceGameChallengeState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareDiceGameRankLevel:
			_o.Condition.Value = (this.Condition<ICompareDiceGameRankLevel>().HasValue ? this.Condition<ICompareDiceGameRankLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCollectedSunSpiritCount:
			_o.Condition.Value = (this.Condition<ICheckCollectedSunSpiritCount>().HasValue ? this.Condition<ICheckCollectedSunSpiritCount>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTargetSunSpiritCollected:
			_o.Condition.Value = (this.Condition<ICheckTargetSunSpiritCollected>().HasValue ? this.Condition<ICheckTargetSunSpiritCollected>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerIsInDeadEyeProcess:
			_o.Condition.Value = (this.Condition<ICheckPlayerIsInDeadEyeProcess>().HasValue ? this.Condition<ICheckPlayerIsInDeadEyeProcess>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntitySelfDirection:
			_o.Condition.Value = (this.Condition<ICheckEntitySelfDirection>().HasValue ? this.Condition<ICheckEntitySelfDirection>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDollGrabItemComboAchievedInOnceDelivery:
			_o.Condition.Value = (this.Condition<ICheckDollGrabItemComboAchievedInOnceDelivery>().HasValue ? this.Condition<ICheckDollGrabItemComboAchievedInOnceDelivery>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDollGrabShowcaseItemComboAchieved:
			_o.Condition.Value = (this.Condition<ICheckDollGrabShowcaseItemComboAchieved>().HasValue ? this.Condition<ICheckDollGrabShowcaseItemComboAchieved>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckRoverRogueAbilitySelectCondition:
			_o.Condition.Value = (this.Condition<ICheckRoverRogueAbilitySelectCondition>().HasValue ? this.Condition<ICheckRoverRogueAbilitySelectCondition>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDarkTidePoisonCircleShrinkFinished:
			_o.Condition.Value = (this.Condition<ICheckDarkTidePoisonCircleShrinkFinished>().HasValue ? this.Condition<ICheckDarkTidePoisonCircleShrinkFinished>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDarkTideCurrentStage:
			_o.Condition.Value = (this.Condition<ICheckDarkTideCurrentStage>().HasValue ? this.Condition<ICheckDarkTideCurrentStage>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDollGrabMachineFinished:
			_o.Condition.Value = (this.Condition<ICheckDollGrabMachineFinished>().HasValue ? this.Condition<ICheckDollGrabMachineFinished>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTrafficBlocked:
			_o.Condition.Value = (this.Condition<ICheckTrafficBlocked>().HasValue ? this.Condition<ICheckTrafficBlocked>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDrinksPreferenceLevel:
			_o.Condition.Value = (this.Condition<ICheckDrinksPreferenceLevel>().HasValue ? this.Condition<ICheckDrinksPreferenceLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerIsInMotorcycleCruise:
			_o.Condition.Value = (this.Condition<ICheckPlayerIsInMotorcycleCruise>().HasValue ? this.Condition<ICheckPlayerIsInMotorcycleCruise>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckPlayerIsControlledByAi:
			_o.Condition.Value = (this.Condition<ICheckPlayerIsControlledByAi>().HasValue ? this.Condition<ICheckPlayerIsControlledByAi>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckTetrisEndlessScore:
			_o.Condition.Value = (this.Condition<ICheckTetrisEndlessScore>().HasValue ? this.Condition<ICheckTetrisEndlessScore>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckDartLevelComplete:
			_o.Condition.Value = (this.Condition<ICheckDartLevelComplete>().HasValue ? this.Condition<ICheckDartLevelComplete>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckAtlasUnlocked:
			_o.Condition.Value = (this.Condition<ICheckAtlasUnlocked>().HasValue ? this.Condition<ICheckAtlasUnlocked>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckSheriffUnlockEnding:
			_o.Condition.Value = (this.Condition<ICheckSheriffUnlockEnding>().HasValue ? this.Condition<ICheckSheriffUnlockEnding>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsInDragActorPlay:
			_o.Condition.Value = (this.Condition<ICheckIsInDragActorPlay>().HasValue ? this.Condition<ICheckIsInDragActorPlay>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsInDollGrabGamePlay:
			_o.Condition.Value = (this.Condition<ICheckIsInDollGrabGamePlay>().HasValue ? this.Condition<ICheckIsInDollGrabGamePlay>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsInDartGameplay:
			_o.Condition.Value = (this.Condition<ICheckIsInDartGameplay>().HasValue ? this.Condition<ICheckIsInDartGameplay>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsInRideFlyingCarGameplay:
			_o.Condition.Value = (this.Condition<ICheckIsInRideFlyingCarGameplay>().HasValue ? this.Condition<ICheckIsInRideFlyingCarGameplay>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckEntityPrefabPerformanceType:
			_o.Condition.Value = (this.Condition<ICheckEntityPrefabPerformanceType>().HasValue ? this.Condition<ICheckEntityPrefabPerformanceType>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsSupportedWalking:
			_o.Condition.Value = (this.Condition<ICheckIsSupportedWalking>().HasValue ? this.Condition<ICheckIsSupportedWalking>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGiantStableValue:
			_o.Condition.Value = (this.Condition<ICheckGiantStableValue>().HasValue ? this.Condition<ICheckGiantStableValue>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGiantTotalProgressCanActivateNode:
			_o.Condition.Value = (this.Condition<ICheckGiantTotalProgressCanActivateNode>().HasValue ? this.Condition<ICheckGiantTotalProgressCanActivateNode>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGiantTotalProgressInteractActivatedNode:
			_o.Condition.Value = (this.Condition<ICheckGiantTotalProgressInteractActivatedNode>().HasValue ? this.Condition<ICheckGiantTotalProgressInteractActivatedNode>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckGiantRegionCultivationTriggeredUpgradeLevel:
			_o.Condition.Value = (this.Condition<ICheckGiantRegionCultivationTriggeredUpgradeLevel>().HasValue ? this.Condition<ICheckGiantRegionCultivationTriggeredUpgradeLevel>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckElementalBoxState:
			_o.Condition.Value = (this.Condition<ICheckElementalBoxState>().HasValue ? this.Condition<ICheckElementalBoxState>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsTargetHoldElementalBox:
			_o.Condition.Value = (this.Condition<ICheckIsTargetHoldElementalBox>().HasValue ? this.Condition<ICheckIsTargetHoldElementalBox>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckElementalEffectActive:
			_o.Condition.Value = (this.Condition<ICheckElementalEffectActive>().HasValue ? this.Condition<ICheckElementalEffectActive>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckElementalWaterBoxStagnationSeq:
			_o.Condition.Value = (this.Condition<ICheckElementalWaterBoxStagnationSeq>().HasValue ? this.Condition<ICheckElementalWaterBoxStagnationSeq>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICompareSeasonAndWeather:
			_o.Condition.Value = (this.Condition<ICompareSeasonAndWeather>().HasValue ? this.Condition<ICompareSeasonAndWeather>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckIsSpecialWeatherUnlocked:
			_o.Condition.Value = (this.Condition<ICheckIsSpecialWeatherUnlocked>().HasValue ? this.Condition<ICheckIsSpecialWeatherUnlocked>().Value.UnPack() : null);
			break;
		case ICondition2_Union.ICheckCollectiblesDetectionAllowed:
			_o.Condition.Value = (this.Condition<ICheckCollectiblesDetectionAllowed>().HasValue ? this.Condition<ICheckCollectiblesDetectionAllowed>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICommonBtOverrideConditionInfo> Pack(FlatBufferBuilder builder, ICommonBtOverrideConditionInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		ICondition2_Union condition_type = ((_o.Condition != null) ? _o.Condition.Type : ICondition2_Union.NONE);
		int conditionOffset = ((_o.Condition != null) ? ICondition2_UnionUnion.Pack(builder, _o.Condition) : 0);
		return CreateICommonBtOverrideConditionInfo(builder, _o.Type, condition_type, conditionOffset);
	}
}
