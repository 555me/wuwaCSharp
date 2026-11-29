using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICondition2_UnionUnion
{
	public ICondition2_Union Type { get; set; }

	public object Value { get; set; }

	public ICondition2_UnionUnion()
	{
		Type = ICondition2_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICondition2T AsICondition2()
	{
		return As<ICondition2T>();
	}

	public static ICondition2_UnionUnion FromICondition2(ICondition2T _icondition2)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICondition2,
			Value = _icondition2
		};
	}

	public ICompareVarConditionT AsICompareVarCondition()
	{
		return As<ICompareVarConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareVarCondition(ICompareVarConditionT _icomparevarcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareVarCondition,
			Value = _icomparevarcondition
		};
	}

	public IQuestStateEqualConditionT AsIQuestStateEqualCondition()
	{
		return As<IQuestStateEqualConditionT>();
	}

	public static ICondition2_UnionUnion FromIQuestStateEqualCondition(IQuestStateEqualConditionT _iqueststateequalcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IQuestStateEqualCondition,
			Value = _iqueststateequalcondition
		};
	}

	public ICompareExploreLevelConditionT AsICompareExploreLevelCondition()
	{
		return As<ICompareExploreLevelConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareExploreLevelCondition(ICompareExploreLevelConditionT _icompareexplorelevelcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareExploreLevelCondition,
			Value = _icompareexplorelevelcondition
		};
	}

	public ICompareCalabashLevelConditionT AsICompareCalabashLevelCondition()
	{
		return As<ICompareCalabashLevelConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareCalabashLevelCondition(ICompareCalabashLevelConditionT _icomparecalabashlevelcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareCalabashLevelCondition,
			Value = _icomparecalabashlevelcondition
		};
	}

	public ICompareLiftConditionT AsICompareLiftCondition()
	{
		return As<ICompareLiftConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareLiftCondition(ICompareLiftConditionT _icompareliftcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareLiftCondition,
			Value = _icompareliftcondition
		};
	}

	public ICompareEntityStateConditionT AsICompareEntityStateCondition()
	{
		return As<ICompareEntityStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareEntityStateCondition(ICompareEntityStateConditionT _icompareentitystatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareEntityStateCondition,
			Value = _icompareentitystatecondition
		};
	}

	public ICompareNpcPerformStateConditionT AsICompareNpcPerformStateCondition()
	{
		return As<ICompareNpcPerformStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareNpcPerformStateCondition(ICompareNpcPerformStateConditionT _icomparenpcperformstatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareNpcPerformStateCondition,
			Value = _icomparenpcperformstatecondition
		};
	}

	public ICheckTreasureBeenClaimedConditionT AsICheckTreasureBeenClaimedCondition()
	{
		return As<ICheckTreasureBeenClaimedConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckTreasureBeenClaimedCondition(ICheckTreasureBeenClaimedConditionT _ichecktreasurebeenclaimedcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTreasureBeenClaimedCondition,
			Value = _ichecktreasurebeenclaimedcondition
		};
	}

	public ICompareEntityGroupStateConditionT AsICompareEntityGroupStateCondition()
	{
		return As<ICompareEntityGroupStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareEntityGroupStateCondition(ICompareEntityGroupStateConditionT _icompareentitygroupstatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareEntityGroupStateCondition,
			Value = _icompareentitygroupstatecondition
		};
	}

	public ICompareEntitySelfStateConditionT AsICompareEntitySelfStateCondition()
	{
		return As<ICompareEntitySelfStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareEntitySelfStateCondition(ICompareEntitySelfStateConditionT _icompareentityselfstatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareEntitySelfStateCondition,
			Value = _icompareentityselfstatecondition
		};
	}

	public ICompareLevelPlayRewardStateConditionT AsICompareLevelPlayRewardStateCondition()
	{
		return As<ICompareLevelPlayRewardStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareLevelPlayRewardStateCondition(ICompareLevelPlayRewardStateConditionT _icomparelevelplayrewardstatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareLevelPlayRewardStateCondition,
			Value = _icomparelevelplayrewardstatecondition
		};
	}

	public IHourToHourConditionT AsIHourToHourCondition()
	{
		return As<IHourToHourConditionT>();
	}

	public static ICondition2_UnionUnion FromIHourToHourCondition(IHourToHourConditionT _ihourtohourcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IHourToHourCondition,
			Value = _ihourtohourcondition
		};
	}

	public IRangeSphereT AsIRangeSphere()
	{
		return As<IRangeSphereT>();
	}

	public static ICondition2_UnionUnion FromIRangeSphere(IRangeSphereT _irangesphere)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IRangeSphere,
			Value = _irangesphere
		};
	}

	public ICheckItemsT AsICheckItems()
	{
		return As<ICheckItemsT>();
	}

	public static ICondition2_UnionUnion FromICheckItems(ICheckItemsT _icheckitems)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckItems,
			Value = _icheckitems
		};
	}

	public IHasBuffT AsIHasBuff()
	{
		return As<IHasBuffT>();
	}

	public static ICondition2_UnionUnion FromIHasBuff(IHasBuffT _ihasbuff)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IHasBuff,
			Value = _ihasbuff
		};
	}

	public ICheckSystemFunctionT AsICheckSystemFunction()
	{
		return As<ICheckSystemFunctionT>();
	}

	public static ICondition2_UnionUnion FromICheckSystemFunction(ICheckSystemFunctionT _ichecksystemfunction)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSystemFunction,
			Value = _ichecksystemfunction
		};
	}

	public ICheckAiStateT AsICheckAiState()
	{
		return As<ICheckAiStateT>();
	}

	public static ICondition2_UnionUnion FromICheckAiState(ICheckAiStateT _icheckaistate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckAiState,
			Value = _icheckaistate
		};
	}

	public ICompareDungeonIdT AsICompareDungeonId()
	{
		return As<ICompareDungeonIdT>();
	}

	public static ICondition2_UnionUnion FromICompareDungeonId(ICompareDungeonIdT _icomparedungeonid)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareDungeonId,
			Value = _icomparedungeonid
		};
	}

	public ICompareTimePeriodT AsICompareTimePeriod()
	{
		return As<ICompareTimePeriodT>();
	}

	public static ICondition2_UnionUnion FromICompareTimePeriod(ICompareTimePeriodT _icomparetimeperiod)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareTimePeriod,
			Value = _icomparetimeperiod
		};
	}

	public ICompareWeatherT AsICompareWeather()
	{
		return As<ICompareWeatherT>();
	}

	public static ICondition2_UnionUnion FromICompareWeather(ICompareWeatherT _icompareweather)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareWeather,
			Value = _icompareweather
		};
	}

	public ICheckLevelPlayStateT AsICheckLevelPlayState()
	{
		return As<ICheckLevelPlayStateT>();
	}

	public static ICondition2_UnionUnion FromICheckLevelPlayState(ICheckLevelPlayStateT _ichecklevelplaystate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckLevelPlayState,
			Value = _ichecklevelplaystate
		};
	}

	public ICheckLevelPlayCompleteNumberT AsICheckLevelPlayCompleteNumber()
	{
		return As<ICheckLevelPlayCompleteNumberT>();
	}

	public static ICondition2_UnionUnion FromICheckLevelPlayCompleteNumber(ICheckLevelPlayCompleteNumberT _ichecklevelplaycompletenumber)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckLevelPlayCompleteNumber,
			Value = _ichecklevelplaycompletenumber
		};
	}

	public ICheckLevelPlayChildQuestFinishedT AsICheckLevelPlayChildQuestFinished()
	{
		return As<ICheckLevelPlayChildQuestFinishedT>();
	}

	public static ICondition2_UnionUnion FromICheckLevelPlayChildQuestFinished(ICheckLevelPlayChildQuestFinishedT _ichecklevelplaychildquestfinished)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckLevelPlayChildQuestFinished,
			Value = _ichecklevelplaychildquestfinished
		};
	}

	public ICheckCurrentRoleT AsICheckCurrentRole()
	{
		return As<ICheckCurrentRoleT>();
	}

	public static ICondition2_UnionUnion FromICheckCurrentRole(ICheckCurrentRoleT _icheckcurrentrole)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCurrentRole,
			Value = _icheckcurrentrole
		};
	}

	public ICheckPlayerGenderT AsICheckPlayerGender()
	{
		return As<ICheckPlayerGenderT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerGender(ICheckPlayerGenderT _icheckplayergender)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerGender,
			Value = _icheckplayergender
		};
	}

	public ICheckInCombatT AsICheckInCombat()
	{
		return As<ICheckInCombatT>();
	}

	public static ICondition2_UnionUnion FromICheckInCombat(ICheckInCombatT _icheckincombat)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckInCombat,
			Value = _icheckincombat
		};
	}

	public ICheckHasFollowShooterT AsICheckHasFollowShooter()
	{
		return As<ICheckHasFollowShooterT>();
	}

	public static ICondition2_UnionUnion FromICheckHasFollowShooter(ICheckHasFollowShooterT _icheckhasfollowshooter)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHasFollowShooter,
			Value = _icheckhasfollowshooter
		};
	}

	public ICheckFollowShooterActiveT AsICheckFollowShooterActive()
	{
		return As<ICheckFollowShooterActiveT>();
	}

	public static ICondition2_UnionUnion FromICheckFollowShooterActive(ICheckFollowShooterActiveT _icheckfollowshooteractive)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckFollowShooterActive,
			Value = _icheckfollowshooteractive
		};
	}

	public ICheckChildQuestFinishedT AsICheckChildQuestFinished()
	{
		return As<ICheckChildQuestFinishedT>();
	}

	public static ICondition2_UnionUnion FromICheckChildQuestFinished(ICheckChildQuestFinishedT _icheckchildquestfinished)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckChildQuestFinished,
			Value = _icheckchildquestfinished
		};
	}

	public ICheckSyncLevelPlayCompleteNumberT AsICheckSyncLevelPlayCompleteNumber()
	{
		return As<ICheckSyncLevelPlayCompleteNumberT>();
	}

	public static ICondition2_UnionUnion FromICheckSyncLevelPlayCompleteNumber(ICheckSyncLevelPlayCompleteNumberT _ichecksynclevelplaycompletenumber)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSyncLevelPlayCompleteNumber,
			Value = _ichecksynclevelplaycompletenumber
		};
	}

	public ICheckCrossSceneSyncKillMonsterFinishedT AsICheckCrossSceneSyncKillMonsterFinished()
	{
		return As<ICheckCrossSceneSyncKillMonsterFinishedT>();
	}

	public static ICondition2_UnionUnion FromICheckCrossSceneSyncKillMonsterFinished(ICheckCrossSceneSyncKillMonsterFinishedT _icheckcrossscenesynckillmonsterfinished)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCrossSceneSyncKillMonsterFinished,
			Value = _icheckcrossscenesynckillmonsterfinished
		};
	}

	public ICheckNodeStatusT AsICheckNodeStatus()
	{
		return As<ICheckNodeStatusT>();
	}

	public static ICondition2_UnionUnion FromICheckNodeStatus(ICheckNodeStatusT _ichecknodestatus)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckNodeStatus,
			Value = _ichecknodestatus
		};
	}

	public ICheckChildQuestStatusT AsICheckChildQuestStatus()
	{
		return As<ICheckChildQuestStatusT>();
	}

	public static ICondition2_UnionUnion FromICheckChildQuestStatus(ICheckChildQuestStatusT _icheckchildqueststatus)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckChildQuestStatus,
			Value = _icheckchildqueststatus
		};
	}

	public ICheckEntitiesExistT AsICheckEntitiesExist()
	{
		return As<ICheckEntitiesExistT>();
	}

	public static ICondition2_UnionUnion FromICheckEntitiesExist(ICheckEntitiesExistT _icheckentitiesexist)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntitiesExist,
			Value = _icheckentitiesexist
		};
	}

	public ICheckPlayerPositionT AsICheckPlayerPosition()
	{
		return As<ICheckPlayerPositionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerPosition(ICheckPlayerPositionT _icheckplayerposition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerPosition,
			Value = _icheckplayerposition
		};
	}

	public ICheckEntityPositionT AsICheckEntityPosition()
	{
		return As<ICheckEntityPositionT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityPosition(ICheckEntityPositionT _icheckentityposition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityPosition,
			Value = _icheckentityposition
		};
	}

	public ICheckDungeonFinishT AsICheckDungeonFinish()
	{
		return As<ICheckDungeonFinishT>();
	}

	public static ICondition2_UnionUnion FromICheckDungeonFinish(ICheckDungeonFinishT _icheckdungeonfinish)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDungeonFinish,
			Value = _icheckdungeonfinish
		};
	}

	public ICheckEntityIsVisibilityT AsICheckEntityIsVisibility()
	{
		return As<ICheckEntityIsVisibilityT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityIsVisibility(ICheckEntityIsVisibilityT _icheckentityisvisibility)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityIsVisibility,
			Value = _icheckentityisvisibility
		};
	}

	public IComparePlayerMotionStateT AsIComparePlayerMotionState()
	{
		return As<IComparePlayerMotionStateT>();
	}

	public static ICondition2_UnionUnion FromIComparePlayerMotionState(IComparePlayerMotionStateT _icompareplayermotionstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IComparePlayerMotionState,
			Value = _icompareplayermotionstate
		};
	}

	public IComparePlayerMotionState2T AsIComparePlayerMotionState2()
	{
		return As<IComparePlayerMotionState2T>();
	}

	public static ICondition2_UnionUnion FromIComparePlayerMotionState2(IComparePlayerMotionState2T _icompareplayermotionstate2)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IComparePlayerMotionState2,
			Value = _icompareplayermotionstate2
		};
	}

	public ICheckDataLayerConditionT AsICheckDataLayerCondition()
	{
		return As<ICheckDataLayerConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckDataLayerCondition(ICheckDataLayerConditionT _icheckdatalayercondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDataLayerCondition,
			Value = _icheckdatalayercondition
		};
	}

	public ICheckHookLockPointConditionT AsICheckHookLockPointCondition()
	{
		return As<ICheckHookLockPointConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckHookLockPointCondition(ICheckHookLockPointConditionT _icheckhooklockpointcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHookLockPointCondition,
			Value = _icheckhooklockpointcondition
		};
	}

	public ICheckPlayerSkillReadyConditionT AsICheckPlayerSkillReadyCondition()
	{
		return As<ICheckPlayerSkillReadyConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerSkillReadyCondition(ICheckPlayerSkillReadyConditionT _icheckplayerskillreadycondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerSkillReadyCondition,
			Value = _icheckplayerskillreadycondition
		};
	}

	public ICheckPlayerUseSkillConditionT AsICheckPlayerUseSkillCondition()
	{
		return As<ICheckPlayerUseSkillConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerUseSkillCondition(ICheckPlayerUseSkillConditionT _icheckplayeruseskillcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerUseSkillCondition,
			Value = _icheckplayeruseskillcondition
		};
	}

	public ICheckPlayerStateRestrictionConditionT AsICheckPlayerStateRestrictionCondition()
	{
		return As<ICheckPlayerStateRestrictionConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerStateRestrictionCondition(ICheckPlayerStateRestrictionConditionT _icheckplayerstaterestrictioncondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerStateRestrictionCondition,
			Value = _icheckplayerstaterestrictioncondition
		};
	}

	public ICheckLordGymFinishConditionT AsICheckLordGymFinishCondition()
	{
		return As<ICheckLordGymFinishConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckLordGymFinishCondition(ICheckLordGymFinishConditionT _ichecklordgymfinishcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckLordGymFinishCondition,
			Value = _ichecklordgymfinishcondition
		};
	}

	public ICheckCalabashDevelopRewardConditionT AsICheckCalabashDevelopRewardCondition()
	{
		return As<ICheckCalabashDevelopRewardConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckCalabashDevelopRewardCondition(ICheckCalabashDevelopRewardConditionT _icheckcalabashdeveloprewardcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCalabashDevelopRewardCondition,
			Value = _icheckcalabashdeveloprewardcondition
		};
	}

	public ICompareFishingPrestigeLevelConditionT AsICompareFishingPrestigeLevelCondition()
	{
		return As<ICompareFishingPrestigeLevelConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareFishingPrestigeLevelCondition(ICompareFishingPrestigeLevelConditionT _icomparefishingprestigelevelcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareFishingPrestigeLevelCondition,
			Value = _icomparefishingprestigelevelcondition
		};
	}

	public ICheckCertainFishingItemCountT AsICheckCertainFishingItemCount()
	{
		return As<ICheckCertainFishingItemCountT>();
	}

	public static ICondition2_UnionUnion FromICheckCertainFishingItemCount(ICheckCertainFishingItemCountT _icheckcertainfishingitemcount)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCertainFishingItemCount,
			Value = _icheckcertainfishingitemcount
		};
	}

	public ICompleteCertainFishingEntrustT AsICompleteCertainFishingEntrust()
	{
		return As<ICompleteCertainFishingEntrustT>();
	}

	public static ICondition2_UnionUnion FromICompleteCertainFishingEntrust(ICompleteCertainFishingEntrustT _icompletecertainfishingentrust)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompleteCertainFishingEntrust,
			Value = _icompletecertainfishingentrust
		};
	}

	public ICompareFishingBoatStateT AsICompareFishingBoatState()
	{
		return As<ICompareFishingBoatStateT>();
	}

	public static ICondition2_UnionUnion FromICompareFishingBoatState(ICompareFishingBoatStateT _icomparefishingboatstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareFishingBoatState,
			Value = _icomparefishingboatstate
		};
	}

	public ICheckJigsawInfoConditionT AsICheckJigsawInfoCondition()
	{
		return As<ICheckJigsawInfoConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckJigsawInfoCondition(ICheckJigsawInfoConditionT _icheckjigsawinfocondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckJigsawInfoCondition,
			Value = _icheckjigsawinfocondition
		};
	}

	public ICheckGameplayTagConditionT AsICheckGameplayTagCondition()
	{
		return As<ICheckGameplayTagConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckGameplayTagCondition(ICheckGameplayTagConditionT _icheckgameplaytagcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGameplayTagCondition,
			Value = _icheckgameplaytagcondition
		};
	}

	public ICheckFormationRoleInfoConditionT AsICheckFormationRoleInfoCondition()
	{
		return As<ICheckFormationRoleInfoConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckFormationRoleInfoCondition(ICheckFormationRoleInfoConditionT _icheckformationroleinfocondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckFormationRoleInfoCondition,
			Value = _icheckformationroleinfocondition
		};
	}

	public ICheckTargetAttributeConditionT AsICheckTargetAttributeCondition()
	{
		return As<ICheckTargetAttributeConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckTargetAttributeCondition(ICheckTargetAttributeConditionT _ichecktargetattributecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTargetAttributeCondition,
			Value = _ichecktargetattributecondition
		};
	}

	public ICheckRogueAbilitySelectConditionT AsICheckRogueAbilitySelectCondition()
	{
		return As<ICheckRogueAbilitySelectConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckRogueAbilitySelectCondition(ICheckRogueAbilitySelectConditionT _icheckrogueabilityselectcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckRogueAbilitySelectCondition,
			Value = _icheckrogueabilityselectcondition
		};
	}

	public ICheckDirectionConditionT AsICheckDirectionCondition()
	{
		return As<ICheckDirectionConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckDirectionCondition(ICheckDirectionConditionT _icheckdirectioncondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDirectionCondition,
			Value = _icheckdirectioncondition
		};
	}

	public ICheckSceneItemDirectionConditionT AsICheckSceneItemDirectionCondition()
	{
		return As<ICheckSceneItemDirectionConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckSceneItemDirectionCondition(ICheckSceneItemDirectionConditionT _ichecksceneitemdirectioncondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSceneItemDirectionCondition,
			Value = _ichecksceneitemdirectioncondition
		};
	}

	public ICheckPlayerFaceToConditionT AsICheckPlayerFaceToCondition()
	{
		return As<ICheckPlayerFaceToConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerFaceToCondition(ICheckPlayerFaceToConditionT _icheckplayerfacetocondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerFaceToCondition,
			Value = _icheckplayerfacetocondition
		};
	}

	public ICheckPlayerCanJoinActivityConditionT AsICheckPlayerCanJoinActivityCondition()
	{
		return As<ICheckPlayerCanJoinActivityConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerCanJoinActivityCondition(ICheckPlayerCanJoinActivityConditionT _icheckplayercanjoinactivitycondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerCanJoinActivityCondition,
			Value = _icheckplayercanjoinactivitycondition
		};
	}

	public ICheckSystemStateConditionT AsICheckSystemStateCondition()
	{
		return As<ICheckSystemStateConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckSystemStateCondition(ICheckSystemStateConditionT _ichecksystemstatecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSystemStateCondition,
			Value = _ichecksystemstatecondition
		};
	}

	public ICheckInRangeConditionT AsICheckInRangeCondition()
	{
		return As<ICheckInRangeConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckInRangeCondition(ICheckInRangeConditionT _icheckinrangecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckInRangeCondition,
			Value = _icheckinrangecondition
		};
	}

	public ICheckInRangeProperlyConditionT AsICheckInRangeProperlyCondition()
	{
		return As<ICheckInRangeProperlyConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckInRangeProperlyCondition(ICheckInRangeProperlyConditionT _icheckinrangeproperlycondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckInRangeProperlyCondition,
			Value = _icheckinrangeproperlycondition
		};
	}

	public ICheckEntityLockedConditionT AsICheckEntityLockedCondition()
	{
		return As<ICheckEntityLockedConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityLockedCondition(ICheckEntityLockedConditionT _icheckentitylockedcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityLockedCondition,
			Value = _icheckentitylockedcondition
		};
	}

	public ICompareTeammateDieConditionT AsICompareTeammateDieCondition()
	{
		return As<ICompareTeammateDieConditionT>();
	}

	public static ICondition2_UnionUnion FromICompareTeammateDieCondition(ICompareTeammateDieConditionT _icompareteammatediecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareTeammateDieCondition,
			Value = _icompareteammatediecondition
		};
	}

	public IListenEntitySelfEventConditionT AsIListenEntitySelfEventCondition()
	{
		return As<IListenEntitySelfEventConditionT>();
	}

	public static ICondition2_UnionUnion FromIListenEntitySelfEventCondition(IListenEntitySelfEventConditionT _ilistenentityselfeventcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IListenEntitySelfEventCondition,
			Value = _ilistenentityselfeventcondition
		};
	}

	public ICheckEntityDistanceConditionT AsICheckEntityDistanceCondition()
	{
		return As<ICheckEntityDistanceConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityDistanceCondition(ICheckEntityDistanceConditionT _icheckentitydistancecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityDistanceCondition,
			Value = _icheckentitydistancecondition
		};
	}

	public ICheckEntityHasSceneItemAttributeTagT AsICheckEntityHasSceneItemAttributeTag()
	{
		return As<ICheckEntityHasSceneItemAttributeTagT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityHasSceneItemAttributeTag(ICheckEntityHasSceneItemAttributeTagT _icheckentityhassceneitemattributetag)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityHasSceneItemAttributeTag,
			Value = _icheckentityhassceneitemattributetag
		};
	}

	public IListenEntityThroughPortalT AsIListenEntityThroughPortal()
	{
		return As<IListenEntityThroughPortalT>();
	}

	public static ICondition2_UnionUnion FromIListenEntityThroughPortal(IListenEntityThroughPortalT _ilistenentitythroughportal)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IListenEntityThroughPortal,
			Value = _ilistenentitythroughportal
		};
	}

	public ICheckTeleControlStateT AsICheckTeleControlState()
	{
		return As<ICheckTeleControlStateT>();
	}

	public static ICondition2_UnionUnion FromICheckTeleControlState(ICheckTeleControlStateT _ichecktelecontrolstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTeleControlState,
			Value = _ichecktelecontrolstate
		};
	}

	public ICustomJsonConditionT AsICustomJsonCondition()
	{
		return As<ICustomJsonConditionT>();
	}

	public static ICondition2_UnionUnion FromICustomJsonCondition(ICustomJsonConditionT _icustomjsoncondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICustomJsonCondition,
			Value = _icustomjsoncondition
		};
	}

	public ICheckChessWinnerT AsICheckChessWinner()
	{
		return As<ICheckChessWinnerT>();
	}

	public static ICondition2_UnionUnion FromICheckChessWinner(ICheckChessWinnerT _icheckchesswinner)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckChessWinner,
			Value = _icheckchesswinner
		};
	}

	public ICheckVehicleConditionT AsICheckVehicleCondition()
	{
		return As<ICheckVehicleConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckVehicleCondition(ICheckVehicleConditionT _icheckvehiclecondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckVehicleCondition,
			Value = _icheckvehiclecondition
		};
	}

	public ICheckMechStateT AsICheckMechState()
	{
		return As<ICheckMechStateT>();
	}

	public static ICondition2_UnionUnion FromICheckMechState(ICheckMechStateT _icheckmechstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckMechState,
			Value = _icheckmechstate
		};
	}

	public ICheckExploreSkillStateT AsICheckExploreSkillState()
	{
		return As<ICheckExploreSkillStateT>();
	}

	public static ICondition2_UnionUnion FromICheckExploreSkillState(ICheckExploreSkillStateT _icheckexploreskillstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckExploreSkillState,
			Value = _icheckexploreskillstate
		};
	}

	public ICompareAlertValueT AsICompareAlertValue()
	{
		return As<ICompareAlertValueT>();
	}

	public static ICondition2_UnionUnion FromICompareAlertValue(ICompareAlertValueT _icomparealertvalue)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareAlertValue,
			Value = _icomparealertvalue
		};
	}

	public ICheckEntityGravityDirectionT AsICheckEntityGravityDirection()
	{
		return As<ICheckEntityGravityDirectionT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityGravityDirection(ICheckEntityGravityDirectionT _icheckentitygravitydirection)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityGravityDirection,
			Value = _icheckentitygravitydirection
		};
	}

	public ICheckCollectAnimalPartsT AsICheckCollectAnimalParts()
	{
		return As<ICheckCollectAnimalPartsT>();
	}

	public static ICondition2_UnionUnion FromICheckCollectAnimalParts(ICheckCollectAnimalPartsT _icheckcollectanimalparts)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCollectAnimalParts,
			Value = _icheckcollectanimalparts
		};
	}

	public ICheckPreloadCompleteT AsICheckPreloadComplete()
	{
		return As<ICheckPreloadCompleteT>();
	}

	public static ICondition2_UnionUnion FromICheckPreloadComplete(ICheckPreloadCompleteT _icheckpreloadcomplete)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPreloadComplete,
			Value = _icheckpreloadcomplete
		};
	}

	public ICheckFinishLoadingT AsICheckFinishLoading()
	{
		return As<ICheckFinishLoadingT>();
	}

	public static ICondition2_UnionUnion FromICheckFinishLoading(ICheckFinishLoadingT _icheckfinishloading)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckFinishLoading,
			Value = _icheckfinishloading
		};
	}

	public ICheckFishingPointHasFishT AsICheckFishingPointHasFish()
	{
		return As<ICheckFishingPointHasFishT>();
	}

	public static ICondition2_UnionUnion FromICheckFishingPointHasFish(ICheckFishingPointHasFishT _icheckfishingpointhasfish)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckFishingPointHasFish,
			Value = _icheckfishingpointhasfish
		};
	}

	public ICheckFishingCageFillingRatioT AsICheckFishingCageFillingRatio()
	{
		return As<ICheckFishingCageFillingRatioT>();
	}

	public static ICondition2_UnionUnion FromICheckFishingCageFillingRatio(ICheckFishingCageFillingRatioT _icheckfishingcagefillingratio)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckFishingCageFillingRatio,
			Value = _icheckfishingcagefillingratio
		};
	}

	public ICompareFishingTechLevelT AsICompareFishingTechLevel()
	{
		return As<ICompareFishingTechLevelT>();
	}

	public static ICondition2_UnionUnion FromICompareFishingTechLevel(ICompareFishingTechLevelT _icomparefishingtechlevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareFishingTechLevel,
			Value = _icomparefishingtechlevel
		};
	}

	public ICheckGuestCharacterT AsICheckGuestCharacter()
	{
		return As<ICheckGuestCharacterT>();
	}

	public static ICondition2_UnionUnion FromICheckGuestCharacter(ICheckGuestCharacterT _icheckguestcharacter)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGuestCharacter,
			Value = _icheckguestcharacter
		};
	}

	public ICheckSubLevelStateT AsICheckSubLevelState()
	{
		return As<ICheckSubLevelStateT>();
	}

	public static ICondition2_UnionUnion FromICheckSubLevelState(ICheckSubLevelStateT _ichecksublevelstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSubLevelState,
			Value = _ichecksublevelstate
		};
	}

	public IComparePlayerNumInDungeonT AsIComparePlayerNumInDungeon()
	{
		return As<IComparePlayerNumInDungeonT>();
	}

	public static ICondition2_UnionUnion FromIComparePlayerNumInDungeon(IComparePlayerNumInDungeonT _icompareplayernumindungeon)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.IComparePlayerNumInDungeon,
			Value = _icompareplayernumindungeon
		};
	}

	public ICheckAlertAreaEnabledT AsICheckAlertAreaEnabled()
	{
		return As<ICheckAlertAreaEnabledT>();
	}

	public static ICondition2_UnionUnion FromICheckAlertAreaEnabled(ICheckAlertAreaEnabledT _icheckalertareaenabled)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckAlertAreaEnabled,
			Value = _icheckalertareaenabled
		};
	}

	public ICheckClientEventT AsICheckClientEvent()
	{
		return As<ICheckClientEventT>();
	}

	public static ICondition2_UnionUnion FromICheckClientEvent(ICheckClientEventT _icheckclientevent)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckClientEvent,
			Value = _icheckclientevent
		};
	}

	public ICheckIsGramophonePlayingMusicT AsICheckIsGramophonePlayingMusic()
	{
		return As<ICheckIsGramophonePlayingMusicT>();
	}

	public static ICondition2_UnionUnion FromICheckIsGramophonePlayingMusic(ICheckIsGramophonePlayingMusicT _icheckisgramophoneplayingmusic)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsGramophonePlayingMusic,
			Value = _icheckisgramophoneplayingmusic
		};
	}

	public ICheckEntityRewardT AsICheckEntityReward()
	{
		return As<ICheckEntityRewardT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityReward(ICheckEntityRewardT _icheckentityreward)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityReward,
			Value = _icheckentityreward
		};
	}

	public ICheckDungeonHasSaveConfigT AsICheckDungeonHasSaveConfig()
	{
		return As<ICheckDungeonHasSaveConfigT>();
	}

	public static ICondition2_UnionUnion FromICheckDungeonHasSaveConfig(ICheckDungeonHasSaveConfigT _icheckdungeonhassaveconfig)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDungeonHasSaveConfig,
			Value = _icheckdungeonhassaveconfig
		};
	}

	public ICheckSystemEventBvbT AsICheckSystemEventBvb()
	{
		return As<ICheckSystemEventBvbT>();
	}

	public static ICondition2_UnionUnion FromICheckSystemEventBvb(ICheckSystemEventBvbT _ichecksystemeventbvb)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSystemEventBvb,
			Value = _ichecksystemeventbvb
		};
	}

	public ICheckDangoCultivationProgressT AsICheckDangoCultivationProgress()
	{
		return As<ICheckDangoCultivationProgressT>();
	}

	public static ICondition2_UnionUnion FromICheckDangoCultivationProgress(ICheckDangoCultivationProgressT _icheckdangocultivationprogress)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDangoCultivationProgress,
			Value = _icheckdangocultivationprogress
		};
	}

	public ICheckPlayerMoraleLevelRangeT AsICheckPlayerMoraleLevelRange()
	{
		return As<ICheckPlayerMoraleLevelRangeT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerMoraleLevelRange(ICheckPlayerMoraleLevelRangeT _icheckplayermoralelevelrange)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerMoraleLevelRange,
			Value = _icheckplayermoralelevelrange
		};
	}

	public ICheckIsGlobalTimeScaleEnabledT AsICheckIsGlobalTimeScaleEnabled()
	{
		return As<ICheckIsGlobalTimeScaleEnabledT>();
	}

	public static ICondition2_UnionUnion FromICheckIsGlobalTimeScaleEnabled(ICheckIsGlobalTimeScaleEnabledT _icheckisglobaltimescaleenabled)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsGlobalTimeScaleEnabled,
			Value = _icheckisglobaltimescaleenabled
		};
	}

	public ISaveConfigEnterMethodT AsISaveConfigEnterMethod()
	{
		return As<ISaveConfigEnterMethodT>();
	}

	public static ICondition2_UnionUnion FromISaveConfigEnterMethod(ISaveConfigEnterMethodT _isaveconfigentermethod)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ISaveConfigEnterMethod,
			Value = _isaveconfigentermethod
		};
	}

	public ICheckIsEntityTimeScaleEnabledT AsICheckIsEntityTimeScaleEnabled()
	{
		return As<ICheckIsEntityTimeScaleEnabledT>();
	}

	public static ICondition2_UnionUnion FromICheckIsEntityTimeScaleEnabled(ICheckIsEntityTimeScaleEnabledT _icheckisentitytimescaleenabled)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsEntityTimeScaleEnabled,
			Value = _icheckisentitytimescaleenabled
		};
	}

	public ICheckIsCharacterHoldingHandsT AsICheckIsCharacterHoldingHands()
	{
		return As<ICheckIsCharacterHoldingHandsT>();
	}

	public static ICondition2_UnionUnion FromICheckIsCharacterHoldingHands(ICheckIsCharacterHoldingHandsT _icheckischaracterholdinghands)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsCharacterHoldingHands,
			Value = _icheckischaracterholdinghands
		};
	}

	public ICheckIsTrackingCurrentQuestT AsICheckIsTrackingCurrentQuest()
	{
		return As<ICheckIsTrackingCurrentQuestT>();
	}

	public static ICondition2_UnionUnion FromICheckIsTrackingCurrentQuest(ICheckIsTrackingCurrentQuestT _icheckistrackingcurrentquest)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsTrackingCurrentQuest,
			Value = _icheckistrackingcurrentquest
		};
	}

	public ICheckIsTrackingQuestT AsICheckIsTrackingQuest()
	{
		return As<ICheckIsTrackingQuestT>();
	}

	public static ICondition2_UnionUnion FromICheckIsTrackingQuest(ICheckIsTrackingQuestT _icheckistrackingquest)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsTrackingQuest,
			Value = _icheckistrackingquest
		};
	}

	public ICheckMusicEventT AsICheckMusicEvent()
	{
		return As<ICheckMusicEventT>();
	}

	public static ICondition2_UnionUnion FromICheckMusicEvent(ICheckMusicEventT _icheckmusicevent)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckMusicEvent,
			Value = _icheckmusicevent
		};
	}

	public ICompareGameDifficultyT AsICompareGameDifficulty()
	{
		return As<ICompareGameDifficultyT>();
	}

	public static ICondition2_UnionUnion FromICompareGameDifficulty(ICompareGameDifficultyT _icomparegamedifficulty)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareGameDifficulty,
			Value = _icomparegamedifficulty
		};
	}

	public ICheckPhotographCameraParamT AsICheckPhotographCameraParam()
	{
		return As<ICheckPhotographCameraParamT>();
	}

	public static ICondition2_UnionUnion FromICheckPhotographCameraParam(ICheckPhotographCameraParamT _icheckphotographcameraparam)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPhotographCameraParam,
			Value = _icheckphotographcameraparam
		};
	}

	public ICheckEntityHasBuffT AsICheckEntityHasBuff()
	{
		return As<ICheckEntityHasBuffT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityHasBuff(ICheckEntityHasBuffT _icheckentityhasbuff)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityHasBuff,
			Value = _icheckentityhasbuff
		};
	}

	public ICheckEntityBuffStackT AsICheckEntityBuffStack()
	{
		return As<ICheckEntityBuffStackT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityBuffStack(ICheckEntityBuffStackT _icheckentitybuffstack)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityBuffStack,
			Value = _icheckentitybuffstack
		};
	}

	public ICheckAvailableSunSpiritCountT AsICheckAvailableSunSpiritCount()
	{
		return As<ICheckAvailableSunSpiritCountT>();
	}

	public static ICondition2_UnionUnion FromICheckAvailableSunSpiritCount(ICheckAvailableSunSpiritCountT _icheckavailablesunspiritcount)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckAvailableSunSpiritCount,
			Value = _icheckavailablesunspiritcount
		};
	}

	public ICheckPlayerEnterClientTriggerDirT AsICheckPlayerEnterClientTriggerDir()
	{
		return As<ICheckPlayerEnterClientTriggerDirT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerEnterClientTriggerDir(ICheckPlayerEnterClientTriggerDirT _icheckplayerenterclienttriggerdir)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerEnterClientTriggerDir,
			Value = _icheckplayerenterclienttriggerdir
		};
	}

	public ICheckPlayerRelativeDistanceT AsICheckPlayerRelativeDistance()
	{
		return As<ICheckPlayerRelativeDistanceT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerRelativeDistance(ICheckPlayerRelativeDistanceT _icheckplayerrelativedistance)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerRelativeDistance,
			Value = _icheckplayerrelativedistance
		};
	}

	public ICheckPlayerRelativeAngleT AsICheckPlayerRelativeAngle()
	{
		return As<ICheckPlayerRelativeAngleT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerRelativeAngle(ICheckPlayerRelativeAngleT _icheckplayerrelativeangle)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerRelativeAngle,
			Value = _icheckplayerrelativeangle
		};
	}

	public ICheckHonamiStoryGetItemT AsICheckHonamiStoryGetItem()
	{
		return As<ICheckHonamiStoryGetItemT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryGetItem(ICheckHonamiStoryGetItemT _icheckhonamistorygetitem)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryGetItem,
			Value = _icheckhonamistorygetitem
		};
	}

	public ICheckHonamiStoryEquipItemT AsICheckHonamiStoryEquipItem()
	{
		return As<ICheckHonamiStoryEquipItemT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryEquipItem(ICheckHonamiStoryEquipItemT _icheckhonamistoryequipitem)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryEquipItem,
			Value = _icheckhonamistoryequipitem
		};
	}

	public ICheckHonamiStoryActivateTalentT AsICheckHonamiStoryActivateTalent()
	{
		return As<ICheckHonamiStoryActivateTalentT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryActivateTalent(ICheckHonamiStoryActivateTalentT _icheckhonamistoryactivatetalent)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryActivateTalent,
			Value = _icheckhonamistoryactivatetalent
		};
	}

	public ICheckHonamiStoryUnlockSlotT AsICheckHonamiStoryUnlockSlot()
	{
		return As<ICheckHonamiStoryUnlockSlotT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryUnlockSlot(ICheckHonamiStoryUnlockSlotT _icheckhonamistoryunlockslot)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryUnlockSlot,
			Value = _icheckhonamistoryunlockslot
		};
	}

	public ICheckHonamiStoryLifeSupportLevelT AsICheckHonamiStoryLifeSupportLevel()
	{
		return As<ICheckHonamiStoryLifeSupportLevelT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryLifeSupportLevel(ICheckHonamiStoryLifeSupportLevelT _icheckhonamistorylifesupportlevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryLifeSupportLevel,
			Value = _icheckhonamistorylifesupportlevel
		};
	}

	public ICheckHonamiStoryTowerCompleteT AsICheckHonamiStoryTowerComplete()
	{
		return As<ICheckHonamiStoryTowerCompleteT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryTowerComplete(ICheckHonamiStoryTowerCompleteT _icheckhonamistorytowercomplete)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryTowerComplete,
			Value = _icheckhonamistorytowercomplete
		};
	}

	public ICheckHonamiStoryPlayerCorruptedLevelT AsICheckHonamiStoryPlayerCorruptedLevel()
	{
		return As<ICheckHonamiStoryPlayerCorruptedLevelT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryPlayerCorruptedLevel(ICheckHonamiStoryPlayerCorruptedLevelT _icheckhonamistoryplayercorruptedlevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryPlayerCorruptedLevel,
			Value = _icheckhonamistoryplayercorruptedlevel
		};
	}

	public ICheckHonamiStoryUnlockMascotT AsICheckHonamiStoryUnlockMascot()
	{
		return As<ICheckHonamiStoryUnlockMascotT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryUnlockMascot(ICheckHonamiStoryUnlockMascotT _icheckhonamistoryunlockmascot)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryUnlockMascot,
			Value = _icheckhonamistoryunlockmascot
		};
	}

	public ICheckHonamiStoryChestOpenTimeT AsICheckHonamiStoryChestOpenTime()
	{
		return As<ICheckHonamiStoryChestOpenTimeT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStoryChestOpenTime(ICheckHonamiStoryChestOpenTimeT _icheckhonamistorychestopentime)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStoryChestOpenTime,
			Value = _icheckhonamistorychestopentime
		};
	}

	public ICheckHonamiStorySuccessfulEvacuationT AsICheckHonamiStorySuccessfulEvacuation()
	{
		return As<ICheckHonamiStorySuccessfulEvacuationT>();
	}

	public static ICondition2_UnionUnion FromICheckHonamiStorySuccessfulEvacuation(ICheckHonamiStorySuccessfulEvacuationT _icheckhonamistorysuccessfulevacuation)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckHonamiStorySuccessfulEvacuation,
			Value = _icheckhonamistorysuccessfulevacuation
		};
	}

	public ICheckBvbChallengeStateT AsICheckBvbChallengeState()
	{
		return As<ICheckBvbChallengeStateT>();
	}

	public static ICondition2_UnionUnion FromICheckBvbChallengeState(ICheckBvbChallengeStateT _icheckbvbchallengestate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckBvbChallengeState,
			Value = _icheckbvbchallengestate
		};
	}

	public ICheckBvbActivityRankT AsICheckBvbActivityRank()
	{
		return As<ICheckBvbActivityRankT>();
	}

	public static ICondition2_UnionUnion FromICheckBvbActivityRank(ICheckBvbActivityRankT _icheckbvbactivityrank)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckBvbActivityRank,
			Value = _icheckbvbactivityrank
		};
	}

	public ICheckDiceGameChallengeStateT AsICheckDiceGameChallengeState()
	{
		return As<ICheckDiceGameChallengeStateT>();
	}

	public static ICondition2_UnionUnion FromICheckDiceGameChallengeState(ICheckDiceGameChallengeStateT _icheckdicegamechallengestate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDiceGameChallengeState,
			Value = _icheckdicegamechallengestate
		};
	}

	public ICompareDiceGameRankLevelT AsICompareDiceGameRankLevel()
	{
		return As<ICompareDiceGameRankLevelT>();
	}

	public static ICondition2_UnionUnion FromICompareDiceGameRankLevel(ICompareDiceGameRankLevelT _icomparedicegameranklevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareDiceGameRankLevel,
			Value = _icomparedicegameranklevel
		};
	}

	public ICheckCollectedSunSpiritCountT AsICheckCollectedSunSpiritCount()
	{
		return As<ICheckCollectedSunSpiritCountT>();
	}

	public static ICondition2_UnionUnion FromICheckCollectedSunSpiritCount(ICheckCollectedSunSpiritCountT _icheckcollectedsunspiritcount)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCollectedSunSpiritCount,
			Value = _icheckcollectedsunspiritcount
		};
	}

	public ICheckTargetSunSpiritCollectedT AsICheckTargetSunSpiritCollected()
	{
		return As<ICheckTargetSunSpiritCollectedT>();
	}

	public static ICondition2_UnionUnion FromICheckTargetSunSpiritCollected(ICheckTargetSunSpiritCollectedT _ichecktargetsunspiritcollected)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTargetSunSpiritCollected,
			Value = _ichecktargetsunspiritcollected
		};
	}

	public ICheckPlayerIsInDeadEyeProcessT AsICheckPlayerIsInDeadEyeProcess()
	{
		return As<ICheckPlayerIsInDeadEyeProcessT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerIsInDeadEyeProcess(ICheckPlayerIsInDeadEyeProcessT _icheckplayerisindeadeyeprocess)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerIsInDeadEyeProcess,
			Value = _icheckplayerisindeadeyeprocess
		};
	}

	public ICheckEntitySelfDirectionT AsICheckEntitySelfDirection()
	{
		return As<ICheckEntitySelfDirectionT>();
	}

	public static ICondition2_UnionUnion FromICheckEntitySelfDirection(ICheckEntitySelfDirectionT _icheckentityselfdirection)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntitySelfDirection,
			Value = _icheckentityselfdirection
		};
	}

	public ICheckDollGrabItemComboAchievedInOnceDeliveryT AsICheckDollGrabItemComboAchievedInOnceDelivery()
	{
		return As<ICheckDollGrabItemComboAchievedInOnceDeliveryT>();
	}

	public static ICondition2_UnionUnion FromICheckDollGrabItemComboAchievedInOnceDelivery(ICheckDollGrabItemComboAchievedInOnceDeliveryT _icheckdollgrabitemcomboachievedinoncedelivery)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDollGrabItemComboAchievedInOnceDelivery,
			Value = _icheckdollgrabitemcomboachievedinoncedelivery
		};
	}

	public ICheckDollGrabShowcaseItemComboAchievedT AsICheckDollGrabShowcaseItemComboAchieved()
	{
		return As<ICheckDollGrabShowcaseItemComboAchievedT>();
	}

	public static ICondition2_UnionUnion FromICheckDollGrabShowcaseItemComboAchieved(ICheckDollGrabShowcaseItemComboAchievedT _icheckdollgrabshowcaseitemcomboachieved)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDollGrabShowcaseItemComboAchieved,
			Value = _icheckdollgrabshowcaseitemcomboachieved
		};
	}

	public ICheckRoverRogueAbilitySelectConditionT AsICheckRoverRogueAbilitySelectCondition()
	{
		return As<ICheckRoverRogueAbilitySelectConditionT>();
	}

	public static ICondition2_UnionUnion FromICheckRoverRogueAbilitySelectCondition(ICheckRoverRogueAbilitySelectConditionT _icheckroverrogueabilityselectcondition)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckRoverRogueAbilitySelectCondition,
			Value = _icheckroverrogueabilityselectcondition
		};
	}

	public ICheckDarkTidePoisonCircleShrinkFinishedT AsICheckDarkTidePoisonCircleShrinkFinished()
	{
		return As<ICheckDarkTidePoisonCircleShrinkFinishedT>();
	}

	public static ICondition2_UnionUnion FromICheckDarkTidePoisonCircleShrinkFinished(ICheckDarkTidePoisonCircleShrinkFinishedT _icheckdarktidepoisoncircleshrinkfinished)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDarkTidePoisonCircleShrinkFinished,
			Value = _icheckdarktidepoisoncircleshrinkfinished
		};
	}

	public ICheckDarkTideCurrentStageT AsICheckDarkTideCurrentStage()
	{
		return As<ICheckDarkTideCurrentStageT>();
	}

	public static ICondition2_UnionUnion FromICheckDarkTideCurrentStage(ICheckDarkTideCurrentStageT _icheckdarktidecurrentstage)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDarkTideCurrentStage,
			Value = _icheckdarktidecurrentstage
		};
	}

	public ICheckDollGrabMachineFinishedT AsICheckDollGrabMachineFinished()
	{
		return As<ICheckDollGrabMachineFinishedT>();
	}

	public static ICondition2_UnionUnion FromICheckDollGrabMachineFinished(ICheckDollGrabMachineFinishedT _icheckdollgrabmachinefinished)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDollGrabMachineFinished,
			Value = _icheckdollgrabmachinefinished
		};
	}

	public ICheckTrafficBlockedT AsICheckTrafficBlocked()
	{
		return As<ICheckTrafficBlockedT>();
	}

	public static ICondition2_UnionUnion FromICheckTrafficBlocked(ICheckTrafficBlockedT _ichecktrafficblocked)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTrafficBlocked,
			Value = _ichecktrafficblocked
		};
	}

	public ICheckDrinksPreferenceLevelT AsICheckDrinksPreferenceLevel()
	{
		return As<ICheckDrinksPreferenceLevelT>();
	}

	public static ICondition2_UnionUnion FromICheckDrinksPreferenceLevel(ICheckDrinksPreferenceLevelT _icheckdrinkspreferencelevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDrinksPreferenceLevel,
			Value = _icheckdrinkspreferencelevel
		};
	}

	public ICheckPlayerIsInMotorcycleCruiseT AsICheckPlayerIsInMotorcycleCruise()
	{
		return As<ICheckPlayerIsInMotorcycleCruiseT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerIsInMotorcycleCruise(ICheckPlayerIsInMotorcycleCruiseT _icheckplayerisinmotorcyclecruise)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerIsInMotorcycleCruise,
			Value = _icheckplayerisinmotorcyclecruise
		};
	}

	public ICheckPlayerIsControlledByAiT AsICheckPlayerIsControlledByAi()
	{
		return As<ICheckPlayerIsControlledByAiT>();
	}

	public static ICondition2_UnionUnion FromICheckPlayerIsControlledByAi(ICheckPlayerIsControlledByAiT _icheckplayeriscontrolledbyai)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckPlayerIsControlledByAi,
			Value = _icheckplayeriscontrolledbyai
		};
	}

	public ICheckTetrisEndlessScoreT AsICheckTetrisEndlessScore()
	{
		return As<ICheckTetrisEndlessScoreT>();
	}

	public static ICondition2_UnionUnion FromICheckTetrisEndlessScore(ICheckTetrisEndlessScoreT _ichecktetrisendlessscore)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckTetrisEndlessScore,
			Value = _ichecktetrisendlessscore
		};
	}

	public ICheckDartLevelCompleteT AsICheckDartLevelComplete()
	{
		return As<ICheckDartLevelCompleteT>();
	}

	public static ICondition2_UnionUnion FromICheckDartLevelComplete(ICheckDartLevelCompleteT _icheckdartlevelcomplete)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckDartLevelComplete,
			Value = _icheckdartlevelcomplete
		};
	}

	public ICheckAtlasUnlockedT AsICheckAtlasUnlocked()
	{
		return As<ICheckAtlasUnlockedT>();
	}

	public static ICondition2_UnionUnion FromICheckAtlasUnlocked(ICheckAtlasUnlockedT _icheckatlasunlocked)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckAtlasUnlocked,
			Value = _icheckatlasunlocked
		};
	}

	public ICheckSheriffUnlockEndingT AsICheckSheriffUnlockEnding()
	{
		return As<ICheckSheriffUnlockEndingT>();
	}

	public static ICondition2_UnionUnion FromICheckSheriffUnlockEnding(ICheckSheriffUnlockEndingT _ichecksheriffunlockending)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckSheriffUnlockEnding,
			Value = _ichecksheriffunlockending
		};
	}

	public ICheckIsInDragActorPlayT AsICheckIsInDragActorPlay()
	{
		return As<ICheckIsInDragActorPlayT>();
	}

	public static ICondition2_UnionUnion FromICheckIsInDragActorPlay(ICheckIsInDragActorPlayT _icheckisindragactorplay)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsInDragActorPlay,
			Value = _icheckisindragactorplay
		};
	}

	public ICheckIsInDollGrabGamePlayT AsICheckIsInDollGrabGamePlay()
	{
		return As<ICheckIsInDollGrabGamePlayT>();
	}

	public static ICondition2_UnionUnion FromICheckIsInDollGrabGamePlay(ICheckIsInDollGrabGamePlayT _icheckisindollgrabgameplay)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsInDollGrabGamePlay,
			Value = _icheckisindollgrabgameplay
		};
	}

	public ICheckIsInDartGameplayT AsICheckIsInDartGameplay()
	{
		return As<ICheckIsInDartGameplayT>();
	}

	public static ICondition2_UnionUnion FromICheckIsInDartGameplay(ICheckIsInDartGameplayT _icheckisindartgameplay)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsInDartGameplay,
			Value = _icheckisindartgameplay
		};
	}

	public ICheckIsInRideFlyingCarGameplayT AsICheckIsInRideFlyingCarGameplay()
	{
		return As<ICheckIsInRideFlyingCarGameplayT>();
	}

	public static ICondition2_UnionUnion FromICheckIsInRideFlyingCarGameplay(ICheckIsInRideFlyingCarGameplayT _icheckisinrideflyingcargameplay)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsInRideFlyingCarGameplay,
			Value = _icheckisinrideflyingcargameplay
		};
	}

	public ICheckEntityPrefabPerformanceTypeT AsICheckEntityPrefabPerformanceType()
	{
		return As<ICheckEntityPrefabPerformanceTypeT>();
	}

	public static ICondition2_UnionUnion FromICheckEntityPrefabPerformanceType(ICheckEntityPrefabPerformanceTypeT _icheckentityprefabperformancetype)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckEntityPrefabPerformanceType,
			Value = _icheckentityprefabperformancetype
		};
	}

	public ICheckIsSupportedWalkingT AsICheckIsSupportedWalking()
	{
		return As<ICheckIsSupportedWalkingT>();
	}

	public static ICondition2_UnionUnion FromICheckIsSupportedWalking(ICheckIsSupportedWalkingT _icheckissupportedwalking)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsSupportedWalking,
			Value = _icheckissupportedwalking
		};
	}

	public ICheckGiantStableValueT AsICheckGiantStableValue()
	{
		return As<ICheckGiantStableValueT>();
	}

	public static ICondition2_UnionUnion FromICheckGiantStableValue(ICheckGiantStableValueT _icheckgiantstablevalue)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGiantStableValue,
			Value = _icheckgiantstablevalue
		};
	}

	public ICheckGiantTotalProgressCanActivateNodeT AsICheckGiantTotalProgressCanActivateNode()
	{
		return As<ICheckGiantTotalProgressCanActivateNodeT>();
	}

	public static ICondition2_UnionUnion FromICheckGiantTotalProgressCanActivateNode(ICheckGiantTotalProgressCanActivateNodeT _icheckgianttotalprogresscanactivatenode)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGiantTotalProgressCanActivateNode,
			Value = _icheckgianttotalprogresscanactivatenode
		};
	}

	public ICheckGiantTotalProgressInteractActivatedNodeT AsICheckGiantTotalProgressInteractActivatedNode()
	{
		return As<ICheckGiantTotalProgressInteractActivatedNodeT>();
	}

	public static ICondition2_UnionUnion FromICheckGiantTotalProgressInteractActivatedNode(ICheckGiantTotalProgressInteractActivatedNodeT _icheckgianttotalprogressinteractactivatednode)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGiantTotalProgressInteractActivatedNode,
			Value = _icheckgianttotalprogressinteractactivatednode
		};
	}

	public ICheckGiantRegionCultivationTriggeredUpgradeLevelT AsICheckGiantRegionCultivationTriggeredUpgradeLevel()
	{
		return As<ICheckGiantRegionCultivationTriggeredUpgradeLevelT>();
	}

	public static ICondition2_UnionUnion FromICheckGiantRegionCultivationTriggeredUpgradeLevel(ICheckGiantRegionCultivationTriggeredUpgradeLevelT _icheckgiantregioncultivationtriggeredupgradelevel)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckGiantRegionCultivationTriggeredUpgradeLevel,
			Value = _icheckgiantregioncultivationtriggeredupgradelevel
		};
	}

	public ICheckElementalBoxStateT AsICheckElementalBoxState()
	{
		return As<ICheckElementalBoxStateT>();
	}

	public static ICondition2_UnionUnion FromICheckElementalBoxState(ICheckElementalBoxStateT _icheckelementalboxstate)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckElementalBoxState,
			Value = _icheckelementalboxstate
		};
	}

	public ICheckIsTargetHoldElementalBoxT AsICheckIsTargetHoldElementalBox()
	{
		return As<ICheckIsTargetHoldElementalBoxT>();
	}

	public static ICondition2_UnionUnion FromICheckIsTargetHoldElementalBox(ICheckIsTargetHoldElementalBoxT _icheckistargetholdelementalbox)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsTargetHoldElementalBox,
			Value = _icheckistargetholdelementalbox
		};
	}

	public ICheckElementalEffectActiveT AsICheckElementalEffectActive()
	{
		return As<ICheckElementalEffectActiveT>();
	}

	public static ICondition2_UnionUnion FromICheckElementalEffectActive(ICheckElementalEffectActiveT _icheckelementaleffectactive)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckElementalEffectActive,
			Value = _icheckelementaleffectactive
		};
	}

	public ICheckElementalWaterBoxStagnationSeqT AsICheckElementalWaterBoxStagnationSeq()
	{
		return As<ICheckElementalWaterBoxStagnationSeqT>();
	}

	public static ICondition2_UnionUnion FromICheckElementalWaterBoxStagnationSeq(ICheckElementalWaterBoxStagnationSeqT _icheckelementalwaterboxstagnationseq)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckElementalWaterBoxStagnationSeq,
			Value = _icheckelementalwaterboxstagnationseq
		};
	}

	public ICompareSeasonAndWeatherT AsICompareSeasonAndWeather()
	{
		return As<ICompareSeasonAndWeatherT>();
	}

	public static ICondition2_UnionUnion FromICompareSeasonAndWeather(ICompareSeasonAndWeatherT _icompareseasonandweather)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICompareSeasonAndWeather,
			Value = _icompareseasonandweather
		};
	}

	public ICheckIsSpecialWeatherUnlockedT AsICheckIsSpecialWeatherUnlocked()
	{
		return As<ICheckIsSpecialWeatherUnlockedT>();
	}

	public static ICondition2_UnionUnion FromICheckIsSpecialWeatherUnlocked(ICheckIsSpecialWeatherUnlockedT _icheckisspecialweatherunlocked)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckIsSpecialWeatherUnlocked,
			Value = _icheckisspecialweatherunlocked
		};
	}

	public ICheckCollectiblesDetectionAllowedT AsICheckCollectiblesDetectionAllowed()
	{
		return As<ICheckCollectiblesDetectionAllowedT>();
	}

	public static ICondition2_UnionUnion FromICheckCollectiblesDetectionAllowed(ICheckCollectiblesDetectionAllowedT _icheckcollectiblesdetectionallowed)
	{
		return new ICondition2_UnionUnion
		{
			Type = ICondition2_Union.ICheckCollectiblesDetectionAllowed,
			Value = _icheckcollectiblesdetectionallowed
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICondition2_UnionUnion _o)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICondition2_Union.ICondition2 => ICondition2.Pack(builder, _o.AsICondition2()).Value, 
			ICondition2_Union.ICompareVarCondition => ICompareVarCondition.Pack(builder, _o.AsICompareVarCondition()).Value, 
			ICondition2_Union.IQuestStateEqualCondition => IQuestStateEqualCondition.Pack(builder, _o.AsIQuestStateEqualCondition()).Value, 
			ICondition2_Union.ICompareExploreLevelCondition => ICompareExploreLevelCondition.Pack(builder, _o.AsICompareExploreLevelCondition()).Value, 
			ICondition2_Union.ICompareCalabashLevelCondition => ICompareCalabashLevelCondition.Pack(builder, _o.AsICompareCalabashLevelCondition()).Value, 
			ICondition2_Union.ICompareLiftCondition => ICompareLiftCondition.Pack(builder, _o.AsICompareLiftCondition()).Value, 
			ICondition2_Union.ICompareEntityStateCondition => ICompareEntityStateCondition.Pack(builder, _o.AsICompareEntityStateCondition()).Value, 
			ICondition2_Union.ICompareNpcPerformStateCondition => ICompareNpcPerformStateCondition.Pack(builder, _o.AsICompareNpcPerformStateCondition()).Value, 
			ICondition2_Union.ICheckTreasureBeenClaimedCondition => ICheckTreasureBeenClaimedCondition.Pack(builder, _o.AsICheckTreasureBeenClaimedCondition()).Value, 
			ICondition2_Union.ICompareEntityGroupStateCondition => ICompareEntityGroupStateCondition.Pack(builder, _o.AsICompareEntityGroupStateCondition()).Value, 
			ICondition2_Union.ICompareEntitySelfStateCondition => ICompareEntitySelfStateCondition.Pack(builder, _o.AsICompareEntitySelfStateCondition()).Value, 
			ICondition2_Union.ICompareLevelPlayRewardStateCondition => ICompareLevelPlayRewardStateCondition.Pack(builder, _o.AsICompareLevelPlayRewardStateCondition()).Value, 
			ICondition2_Union.IHourToHourCondition => IHourToHourCondition.Pack(builder, _o.AsIHourToHourCondition()).Value, 
			ICondition2_Union.IRangeSphere => IRangeSphere.Pack(builder, _o.AsIRangeSphere()).Value, 
			ICondition2_Union.ICheckItems => ICheckItems.Pack(builder, _o.AsICheckItems()).Value, 
			ICondition2_Union.IHasBuff => IHasBuff.Pack(builder, _o.AsIHasBuff()).Value, 
			ICondition2_Union.ICheckSystemFunction => ICheckSystemFunction.Pack(builder, _o.AsICheckSystemFunction()).Value, 
			ICondition2_Union.ICheckAiState => ICheckAiState.Pack(builder, _o.AsICheckAiState()).Value, 
			ICondition2_Union.ICompareDungeonId => ICompareDungeonId.Pack(builder, _o.AsICompareDungeonId()).Value, 
			ICondition2_Union.ICompareTimePeriod => ICompareTimePeriod.Pack(builder, _o.AsICompareTimePeriod()).Value, 
			ICondition2_Union.ICompareWeather => ICompareWeather.Pack(builder, _o.AsICompareWeather()).Value, 
			ICondition2_Union.ICheckLevelPlayState => ICheckLevelPlayState.Pack(builder, _o.AsICheckLevelPlayState()).Value, 
			ICondition2_Union.ICheckLevelPlayCompleteNumber => ICheckLevelPlayCompleteNumber.Pack(builder, _o.AsICheckLevelPlayCompleteNumber()).Value, 
			ICondition2_Union.ICheckLevelPlayChildQuestFinished => ICheckLevelPlayChildQuestFinished.Pack(builder, _o.AsICheckLevelPlayChildQuestFinished()).Value, 
			ICondition2_Union.ICheckCurrentRole => ICheckCurrentRole.Pack(builder, _o.AsICheckCurrentRole()).Value, 
			ICondition2_Union.ICheckPlayerGender => ICheckPlayerGender.Pack(builder, _o.AsICheckPlayerGender()).Value, 
			ICondition2_Union.ICheckInCombat => ICheckInCombat.Pack(builder, _o.AsICheckInCombat()).Value, 
			ICondition2_Union.ICheckHasFollowShooter => ICheckHasFollowShooter.Pack(builder, _o.AsICheckHasFollowShooter()).Value, 
			ICondition2_Union.ICheckFollowShooterActive => ICheckFollowShooterActive.Pack(builder, _o.AsICheckFollowShooterActive()).Value, 
			ICondition2_Union.ICheckChildQuestFinished => ICheckChildQuestFinished.Pack(builder, _o.AsICheckChildQuestFinished()).Value, 
			ICondition2_Union.ICheckSyncLevelPlayCompleteNumber => ICheckSyncLevelPlayCompleteNumber.Pack(builder, _o.AsICheckSyncLevelPlayCompleteNumber()).Value, 
			ICondition2_Union.ICheckCrossSceneSyncKillMonsterFinished => ICheckCrossSceneSyncKillMonsterFinished.Pack(builder, _o.AsICheckCrossSceneSyncKillMonsterFinished()).Value, 
			ICondition2_Union.ICheckNodeStatus => ICheckNodeStatus.Pack(builder, _o.AsICheckNodeStatus()).Value, 
			ICondition2_Union.ICheckChildQuestStatus => ICheckChildQuestStatus.Pack(builder, _o.AsICheckChildQuestStatus()).Value, 
			ICondition2_Union.ICheckEntitiesExist => ICheckEntitiesExist.Pack(builder, _o.AsICheckEntitiesExist()).Value, 
			ICondition2_Union.ICheckPlayerPosition => ICheckPlayerPosition.Pack(builder, _o.AsICheckPlayerPosition()).Value, 
			ICondition2_Union.ICheckEntityPosition => ICheckEntityPosition.Pack(builder, _o.AsICheckEntityPosition()).Value, 
			ICondition2_Union.ICheckDungeonFinish => ICheckDungeonFinish.Pack(builder, _o.AsICheckDungeonFinish()).Value, 
			ICondition2_Union.ICheckEntityIsVisibility => ICheckEntityIsVisibility.Pack(builder, _o.AsICheckEntityIsVisibility()).Value, 
			ICondition2_Union.IComparePlayerMotionState => IComparePlayerMotionState.Pack(builder, _o.AsIComparePlayerMotionState()).Value, 
			ICondition2_Union.IComparePlayerMotionState2 => IComparePlayerMotionState2.Pack(builder, _o.AsIComparePlayerMotionState2()).Value, 
			ICondition2_Union.ICheckDataLayerCondition => ICheckDataLayerCondition.Pack(builder, _o.AsICheckDataLayerCondition()).Value, 
			ICondition2_Union.ICheckHookLockPointCondition => ICheckHookLockPointCondition.Pack(builder, _o.AsICheckHookLockPointCondition()).Value, 
			ICondition2_Union.ICheckPlayerSkillReadyCondition => ICheckPlayerSkillReadyCondition.Pack(builder, _o.AsICheckPlayerSkillReadyCondition()).Value, 
			ICondition2_Union.ICheckPlayerUseSkillCondition => ICheckPlayerUseSkillCondition.Pack(builder, _o.AsICheckPlayerUseSkillCondition()).Value, 
			ICondition2_Union.ICheckPlayerStateRestrictionCondition => ICheckPlayerStateRestrictionCondition.Pack(builder, _o.AsICheckPlayerStateRestrictionCondition()).Value, 
			ICondition2_Union.ICheckLordGymFinishCondition => ICheckLordGymFinishCondition.Pack(builder, _o.AsICheckLordGymFinishCondition()).Value, 
			ICondition2_Union.ICheckCalabashDevelopRewardCondition => ICheckCalabashDevelopRewardCondition.Pack(builder, _o.AsICheckCalabashDevelopRewardCondition()).Value, 
			ICondition2_Union.ICompareFishingPrestigeLevelCondition => ICompareFishingPrestigeLevelCondition.Pack(builder, _o.AsICompareFishingPrestigeLevelCondition()).Value, 
			ICondition2_Union.ICheckCertainFishingItemCount => ICheckCertainFishingItemCount.Pack(builder, _o.AsICheckCertainFishingItemCount()).Value, 
			ICondition2_Union.ICompleteCertainFishingEntrust => ICompleteCertainFishingEntrust.Pack(builder, _o.AsICompleteCertainFishingEntrust()).Value, 
			ICondition2_Union.ICompareFishingBoatState => ICompareFishingBoatState.Pack(builder, _o.AsICompareFishingBoatState()).Value, 
			ICondition2_Union.ICheckJigsawInfoCondition => ICheckJigsawInfoCondition.Pack(builder, _o.AsICheckJigsawInfoCondition()).Value, 
			ICondition2_Union.ICheckGameplayTagCondition => ICheckGameplayTagCondition.Pack(builder, _o.AsICheckGameplayTagCondition()).Value, 
			ICondition2_Union.ICheckFormationRoleInfoCondition => ICheckFormationRoleInfoCondition.Pack(builder, _o.AsICheckFormationRoleInfoCondition()).Value, 
			ICondition2_Union.ICheckTargetAttributeCondition => ICheckTargetAttributeCondition.Pack(builder, _o.AsICheckTargetAttributeCondition()).Value, 
			ICondition2_Union.ICheckRogueAbilitySelectCondition => ICheckRogueAbilitySelectCondition.Pack(builder, _o.AsICheckRogueAbilitySelectCondition()).Value, 
			ICondition2_Union.ICheckDirectionCondition => ICheckDirectionCondition.Pack(builder, _o.AsICheckDirectionCondition()).Value, 
			ICondition2_Union.ICheckSceneItemDirectionCondition => ICheckSceneItemDirectionCondition.Pack(builder, _o.AsICheckSceneItemDirectionCondition()).Value, 
			ICondition2_Union.ICheckPlayerFaceToCondition => ICheckPlayerFaceToCondition.Pack(builder, _o.AsICheckPlayerFaceToCondition()).Value, 
			ICondition2_Union.ICheckPlayerCanJoinActivityCondition => ICheckPlayerCanJoinActivityCondition.Pack(builder, _o.AsICheckPlayerCanJoinActivityCondition()).Value, 
			ICondition2_Union.ICheckSystemStateCondition => ICheckSystemStateCondition.Pack(builder, _o.AsICheckSystemStateCondition()).Value, 
			ICondition2_Union.ICheckInRangeCondition => ICheckInRangeCondition.Pack(builder, _o.AsICheckInRangeCondition()).Value, 
			ICondition2_Union.ICheckInRangeProperlyCondition => ICheckInRangeProperlyCondition.Pack(builder, _o.AsICheckInRangeProperlyCondition()).Value, 
			ICondition2_Union.ICheckEntityLockedCondition => ICheckEntityLockedCondition.Pack(builder, _o.AsICheckEntityLockedCondition()).Value, 
			ICondition2_Union.ICompareTeammateDieCondition => ICompareTeammateDieCondition.Pack(builder, _o.AsICompareTeammateDieCondition()).Value, 
			ICondition2_Union.IListenEntitySelfEventCondition => IListenEntitySelfEventCondition.Pack(builder, _o.AsIListenEntitySelfEventCondition()).Value, 
			ICondition2_Union.ICheckEntityDistanceCondition => ICheckEntityDistanceCondition.Pack(builder, _o.AsICheckEntityDistanceCondition()).Value, 
			ICondition2_Union.ICheckEntityHasSceneItemAttributeTag => ICheckEntityHasSceneItemAttributeTag.Pack(builder, _o.AsICheckEntityHasSceneItemAttributeTag()).Value, 
			ICondition2_Union.IListenEntityThroughPortal => IListenEntityThroughPortal.Pack(builder, _o.AsIListenEntityThroughPortal()).Value, 
			ICondition2_Union.ICheckTeleControlState => ICheckTeleControlState.Pack(builder, _o.AsICheckTeleControlState()).Value, 
			ICondition2_Union.ICustomJsonCondition => ICustomJsonCondition.Pack(builder, _o.AsICustomJsonCondition()).Value, 
			ICondition2_Union.ICheckChessWinner => ICheckChessWinner.Pack(builder, _o.AsICheckChessWinner()).Value, 
			ICondition2_Union.ICheckVehicleCondition => ICheckVehicleCondition.Pack(builder, _o.AsICheckVehicleCondition()).Value, 
			ICondition2_Union.ICheckMechState => ICheckMechState.Pack(builder, _o.AsICheckMechState()).Value, 
			ICondition2_Union.ICheckExploreSkillState => ICheckExploreSkillState.Pack(builder, _o.AsICheckExploreSkillState()).Value, 
			ICondition2_Union.ICompareAlertValue => ICompareAlertValue.Pack(builder, _o.AsICompareAlertValue()).Value, 
			ICondition2_Union.ICheckEntityGravityDirection => ICheckEntityGravityDirection.Pack(builder, _o.AsICheckEntityGravityDirection()).Value, 
			ICondition2_Union.ICheckCollectAnimalParts => ICheckCollectAnimalParts.Pack(builder, _o.AsICheckCollectAnimalParts()).Value, 
			ICondition2_Union.ICheckPreloadComplete => ICheckPreloadComplete.Pack(builder, _o.AsICheckPreloadComplete()).Value, 
			ICondition2_Union.ICheckFinishLoading => ICheckFinishLoading.Pack(builder, _o.AsICheckFinishLoading()).Value, 
			ICondition2_Union.ICheckFishingPointHasFish => ICheckFishingPointHasFish.Pack(builder, _o.AsICheckFishingPointHasFish()).Value, 
			ICondition2_Union.ICheckFishingCageFillingRatio => ICheckFishingCageFillingRatio.Pack(builder, _o.AsICheckFishingCageFillingRatio()).Value, 
			ICondition2_Union.ICompareFishingTechLevel => ICompareFishingTechLevel.Pack(builder, _o.AsICompareFishingTechLevel()).Value, 
			ICondition2_Union.ICheckGuestCharacter => ICheckGuestCharacter.Pack(builder, _o.AsICheckGuestCharacter()).Value, 
			ICondition2_Union.ICheckSubLevelState => ICheckSubLevelState.Pack(builder, _o.AsICheckSubLevelState()).Value, 
			ICondition2_Union.IComparePlayerNumInDungeon => IComparePlayerNumInDungeon.Pack(builder, _o.AsIComparePlayerNumInDungeon()).Value, 
			ICondition2_Union.ICheckAlertAreaEnabled => ICheckAlertAreaEnabled.Pack(builder, _o.AsICheckAlertAreaEnabled()).Value, 
			ICondition2_Union.ICheckClientEvent => ICheckClientEvent.Pack(builder, _o.AsICheckClientEvent()).Value, 
			ICondition2_Union.ICheckIsGramophonePlayingMusic => ICheckIsGramophonePlayingMusic.Pack(builder, _o.AsICheckIsGramophonePlayingMusic()).Value, 
			ICondition2_Union.ICheckEntityReward => ICheckEntityReward.Pack(builder, _o.AsICheckEntityReward()).Value, 
			ICondition2_Union.ICheckDungeonHasSaveConfig => ICheckDungeonHasSaveConfig.Pack(builder, _o.AsICheckDungeonHasSaveConfig()).Value, 
			ICondition2_Union.ICheckSystemEventBvb => ICheckSystemEventBvb.Pack(builder, _o.AsICheckSystemEventBvb()).Value, 
			ICondition2_Union.ICheckDangoCultivationProgress => ICheckDangoCultivationProgress.Pack(builder, _o.AsICheckDangoCultivationProgress()).Value, 
			ICondition2_Union.ICheckPlayerMoraleLevelRange => ICheckPlayerMoraleLevelRange.Pack(builder, _o.AsICheckPlayerMoraleLevelRange()).Value, 
			ICondition2_Union.ICheckIsGlobalTimeScaleEnabled => ICheckIsGlobalTimeScaleEnabled.Pack(builder, _o.AsICheckIsGlobalTimeScaleEnabled()).Value, 
			ICondition2_Union.ISaveConfigEnterMethod => ISaveConfigEnterMethod.Pack(builder, _o.AsISaveConfigEnterMethod()).Value, 
			ICondition2_Union.ICheckIsEntityTimeScaleEnabled => ICheckIsEntityTimeScaleEnabled.Pack(builder, _o.AsICheckIsEntityTimeScaleEnabled()).Value, 
			ICondition2_Union.ICheckIsCharacterHoldingHands => ICheckIsCharacterHoldingHands.Pack(builder, _o.AsICheckIsCharacterHoldingHands()).Value, 
			ICondition2_Union.ICheckIsTrackingCurrentQuest => ICheckIsTrackingCurrentQuest.Pack(builder, _o.AsICheckIsTrackingCurrentQuest()).Value, 
			ICondition2_Union.ICheckIsTrackingQuest => ICheckIsTrackingQuest.Pack(builder, _o.AsICheckIsTrackingQuest()).Value, 
			ICondition2_Union.ICheckMusicEvent => ICheckMusicEvent.Pack(builder, _o.AsICheckMusicEvent()).Value, 
			ICondition2_Union.ICompareGameDifficulty => ICompareGameDifficulty.Pack(builder, _o.AsICompareGameDifficulty()).Value, 
			ICondition2_Union.ICheckPhotographCameraParam => ICheckPhotographCameraParam.Pack(builder, _o.AsICheckPhotographCameraParam()).Value, 
			ICondition2_Union.ICheckEntityHasBuff => ICheckEntityHasBuff.Pack(builder, _o.AsICheckEntityHasBuff()).Value, 
			ICondition2_Union.ICheckEntityBuffStack => ICheckEntityBuffStack.Pack(builder, _o.AsICheckEntityBuffStack()).Value, 
			ICondition2_Union.ICheckAvailableSunSpiritCount => ICheckAvailableSunSpiritCount.Pack(builder, _o.AsICheckAvailableSunSpiritCount()).Value, 
			ICondition2_Union.ICheckPlayerEnterClientTriggerDir => ICheckPlayerEnterClientTriggerDir.Pack(builder, _o.AsICheckPlayerEnterClientTriggerDir()).Value, 
			ICondition2_Union.ICheckPlayerRelativeDistance => ICheckPlayerRelativeDistance.Pack(builder, _o.AsICheckPlayerRelativeDistance()).Value, 
			ICondition2_Union.ICheckPlayerRelativeAngle => ICheckPlayerRelativeAngle.Pack(builder, _o.AsICheckPlayerRelativeAngle()).Value, 
			ICondition2_Union.ICheckHonamiStoryGetItem => ICheckHonamiStoryGetItem.Pack(builder, _o.AsICheckHonamiStoryGetItem()).Value, 
			ICondition2_Union.ICheckHonamiStoryEquipItem => ICheckHonamiStoryEquipItem.Pack(builder, _o.AsICheckHonamiStoryEquipItem()).Value, 
			ICondition2_Union.ICheckHonamiStoryActivateTalent => ICheckHonamiStoryActivateTalent.Pack(builder, _o.AsICheckHonamiStoryActivateTalent()).Value, 
			ICondition2_Union.ICheckHonamiStoryUnlockSlot => ICheckHonamiStoryUnlockSlot.Pack(builder, _o.AsICheckHonamiStoryUnlockSlot()).Value, 
			ICondition2_Union.ICheckHonamiStoryLifeSupportLevel => ICheckHonamiStoryLifeSupportLevel.Pack(builder, _o.AsICheckHonamiStoryLifeSupportLevel()).Value, 
			ICondition2_Union.ICheckHonamiStoryTowerComplete => ICheckHonamiStoryTowerComplete.Pack(builder, _o.AsICheckHonamiStoryTowerComplete()).Value, 
			ICondition2_Union.ICheckHonamiStoryPlayerCorruptedLevel => ICheckHonamiStoryPlayerCorruptedLevel.Pack(builder, _o.AsICheckHonamiStoryPlayerCorruptedLevel()).Value, 
			ICondition2_Union.ICheckHonamiStoryUnlockMascot => ICheckHonamiStoryUnlockMascot.Pack(builder, _o.AsICheckHonamiStoryUnlockMascot()).Value, 
			ICondition2_Union.ICheckHonamiStoryChestOpenTime => ICheckHonamiStoryChestOpenTime.Pack(builder, _o.AsICheckHonamiStoryChestOpenTime()).Value, 
			ICondition2_Union.ICheckHonamiStorySuccessfulEvacuation => ICheckHonamiStorySuccessfulEvacuation.Pack(builder, _o.AsICheckHonamiStorySuccessfulEvacuation()).Value, 
			ICondition2_Union.ICheckBvbChallengeState => ICheckBvbChallengeState.Pack(builder, _o.AsICheckBvbChallengeState()).Value, 
			ICondition2_Union.ICheckBvbActivityRank => ICheckBvbActivityRank.Pack(builder, _o.AsICheckBvbActivityRank()).Value, 
			ICondition2_Union.ICheckDiceGameChallengeState => ICheckDiceGameChallengeState.Pack(builder, _o.AsICheckDiceGameChallengeState()).Value, 
			ICondition2_Union.ICompareDiceGameRankLevel => ICompareDiceGameRankLevel.Pack(builder, _o.AsICompareDiceGameRankLevel()).Value, 
			ICondition2_Union.ICheckCollectedSunSpiritCount => ICheckCollectedSunSpiritCount.Pack(builder, _o.AsICheckCollectedSunSpiritCount()).Value, 
			ICondition2_Union.ICheckTargetSunSpiritCollected => ICheckTargetSunSpiritCollected.Pack(builder, _o.AsICheckTargetSunSpiritCollected()).Value, 
			ICondition2_Union.ICheckPlayerIsInDeadEyeProcess => ICheckPlayerIsInDeadEyeProcess.Pack(builder, _o.AsICheckPlayerIsInDeadEyeProcess()).Value, 
			ICondition2_Union.ICheckEntitySelfDirection => ICheckEntitySelfDirection.Pack(builder, _o.AsICheckEntitySelfDirection()).Value, 
			ICondition2_Union.ICheckDollGrabItemComboAchievedInOnceDelivery => ICheckDollGrabItemComboAchievedInOnceDelivery.Pack(builder, _o.AsICheckDollGrabItemComboAchievedInOnceDelivery()).Value, 
			ICondition2_Union.ICheckDollGrabShowcaseItemComboAchieved => ICheckDollGrabShowcaseItemComboAchieved.Pack(builder, _o.AsICheckDollGrabShowcaseItemComboAchieved()).Value, 
			ICondition2_Union.ICheckRoverRogueAbilitySelectCondition => ICheckRoverRogueAbilitySelectCondition.Pack(builder, _o.AsICheckRoverRogueAbilitySelectCondition()).Value, 
			ICondition2_Union.ICheckDarkTidePoisonCircleShrinkFinished => ICheckDarkTidePoisonCircleShrinkFinished.Pack(builder, _o.AsICheckDarkTidePoisonCircleShrinkFinished()).Value, 
			ICondition2_Union.ICheckDarkTideCurrentStage => ICheckDarkTideCurrentStage.Pack(builder, _o.AsICheckDarkTideCurrentStage()).Value, 
			ICondition2_Union.ICheckDollGrabMachineFinished => ICheckDollGrabMachineFinished.Pack(builder, _o.AsICheckDollGrabMachineFinished()).Value, 
			ICondition2_Union.ICheckTrafficBlocked => ICheckTrafficBlocked.Pack(builder, _o.AsICheckTrafficBlocked()).Value, 
			ICondition2_Union.ICheckDrinksPreferenceLevel => ICheckDrinksPreferenceLevel.Pack(builder, _o.AsICheckDrinksPreferenceLevel()).Value, 
			ICondition2_Union.ICheckPlayerIsInMotorcycleCruise => ICheckPlayerIsInMotorcycleCruise.Pack(builder, _o.AsICheckPlayerIsInMotorcycleCruise()).Value, 
			ICondition2_Union.ICheckPlayerIsControlledByAi => ICheckPlayerIsControlledByAi.Pack(builder, _o.AsICheckPlayerIsControlledByAi()).Value, 
			ICondition2_Union.ICheckTetrisEndlessScore => ICheckTetrisEndlessScore.Pack(builder, _o.AsICheckTetrisEndlessScore()).Value, 
			ICondition2_Union.ICheckDartLevelComplete => ICheckDartLevelComplete.Pack(builder, _o.AsICheckDartLevelComplete()).Value, 
			ICondition2_Union.ICheckAtlasUnlocked => ICheckAtlasUnlocked.Pack(builder, _o.AsICheckAtlasUnlocked()).Value, 
			ICondition2_Union.ICheckSheriffUnlockEnding => ICheckSheriffUnlockEnding.Pack(builder, _o.AsICheckSheriffUnlockEnding()).Value, 
			ICondition2_Union.ICheckIsInDragActorPlay => ICheckIsInDragActorPlay.Pack(builder, _o.AsICheckIsInDragActorPlay()).Value, 
			ICondition2_Union.ICheckIsInDollGrabGamePlay => ICheckIsInDollGrabGamePlay.Pack(builder, _o.AsICheckIsInDollGrabGamePlay()).Value, 
			ICondition2_Union.ICheckIsInDartGameplay => ICheckIsInDartGameplay.Pack(builder, _o.AsICheckIsInDartGameplay()).Value, 
			ICondition2_Union.ICheckIsInRideFlyingCarGameplay => ICheckIsInRideFlyingCarGameplay.Pack(builder, _o.AsICheckIsInRideFlyingCarGameplay()).Value, 
			ICondition2_Union.ICheckEntityPrefabPerformanceType => ICheckEntityPrefabPerformanceType.Pack(builder, _o.AsICheckEntityPrefabPerformanceType()).Value, 
			ICondition2_Union.ICheckIsSupportedWalking => ICheckIsSupportedWalking.Pack(builder, _o.AsICheckIsSupportedWalking()).Value, 
			ICondition2_Union.ICheckGiantStableValue => ICheckGiantStableValue.Pack(builder, _o.AsICheckGiantStableValue()).Value, 
			ICondition2_Union.ICheckGiantTotalProgressCanActivateNode => ICheckGiantTotalProgressCanActivateNode.Pack(builder, _o.AsICheckGiantTotalProgressCanActivateNode()).Value, 
			ICondition2_Union.ICheckGiantTotalProgressInteractActivatedNode => ICheckGiantTotalProgressInteractActivatedNode.Pack(builder, _o.AsICheckGiantTotalProgressInteractActivatedNode()).Value, 
			ICondition2_Union.ICheckGiantRegionCultivationTriggeredUpgradeLevel => ICheckGiantRegionCultivationTriggeredUpgradeLevel.Pack(builder, _o.AsICheckGiantRegionCultivationTriggeredUpgradeLevel()).Value, 
			ICondition2_Union.ICheckElementalBoxState => ICheckElementalBoxState.Pack(builder, _o.AsICheckElementalBoxState()).Value, 
			ICondition2_Union.ICheckIsTargetHoldElementalBox => ICheckIsTargetHoldElementalBox.Pack(builder, _o.AsICheckIsTargetHoldElementalBox()).Value, 
			ICondition2_Union.ICheckElementalEffectActive => ICheckElementalEffectActive.Pack(builder, _o.AsICheckElementalEffectActive()).Value, 
			ICondition2_Union.ICheckElementalWaterBoxStagnationSeq => ICheckElementalWaterBoxStagnationSeq.Pack(builder, _o.AsICheckElementalWaterBoxStagnationSeq()).Value, 
			ICondition2_Union.ICompareSeasonAndWeather => ICompareSeasonAndWeather.Pack(builder, _o.AsICompareSeasonAndWeather()).Value, 
			ICondition2_Union.ICheckIsSpecialWeatherUnlocked => ICheckIsSpecialWeatherUnlocked.Pack(builder, _o.AsICheckIsSpecialWeatherUnlocked()).Value, 
			ICondition2_Union.ICheckCollectiblesDetectionAllowed => ICheckCollectiblesDetectionAllowed.Pack(builder, _o.AsICheckCollectiblesDetectionAllowed()).Value, 
			_ => 0, 
		};
	}
}
