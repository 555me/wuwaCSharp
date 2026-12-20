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

	public ICheckTargetLockedCondition ConditionAsICheckTargetLockedCondition()
	{
		return this.Condition<ICheckTargetLockedCondition>().Value;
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

	public ICheckIsInFrequencyPaint ConditionAsICheckIsInFrequencyPaint()
	{
		return this.Condition<ICheckIsInFrequencyPaint>().Value;
	}

	public ICheckIsInRideFlyingCarGameplay ConditionAsICheckIsInRideFlyingCarGameplay()
	{
		return this.Condition<ICheckIsInRideFlyingCarGameplay>().Value;
	}

	public ICheckIsSurfingActivityGameplayFinished ConditionAsICheckIsSurfingActivityGameplayFinished()
	{
		return this.Condition<ICheckIsSurfingActivityGameplayFinished>().Value;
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

	public ICheckIsInFrequencyManifest ConditionAsICheckIsInFrequencyManifest()
	{
		return this.Condition<ICheckIsInFrequencyManifest>().Value;
	}
}
