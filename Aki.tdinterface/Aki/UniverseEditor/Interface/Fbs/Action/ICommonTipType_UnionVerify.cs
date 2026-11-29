using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICommonTipType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICommonTipType_Union)typeId switch
		{
			ICommonTipType_Union.ICommonTipType => ICommonTipTypeVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipChallengeCondition => ICommonTipChallengeConditionVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipChallengeSuccess => ICommonTipChallengeSuccessVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipChallengeFail => ICommonTipChallengeFailVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipReachChallenge => ICommonTipReachChallengeVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipTriggerDelegation => ICommonTipTriggerDelegationVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipMissionComplete => ICommonTipMissionCompleteVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipMissionCompleteNew => ICommonTipMissionCompleteNewVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipGeneralFloatingTip => ICommonTipGeneralFloatingTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipId => ICommonTipIdVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipPrepareCountdown => ICommonTipPrepareCountdownVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipEnterInRange => ICommonTipEnterInRangeVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ICommonTipFirstComplete => ICommonTipFirstCompleteVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IRemainStarWarning => IRemainStarWarningVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ISlashAndTowerTip => ISlashAndTowerTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IDreamlessWarning => IDreamlessWarningVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IBlackCatWarning => IBlackCatWarningVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IWhiteCatWarning => IWhiteCatWarningVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IBadBuKingChallengeTip => IBadBuKingChallengeTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IPunishReport => IPunishReportVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IMoraleAreaTip => IMoraleAreaTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.INightmareLordTip => INightmareLordTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.INightmareSpawnPointTip => INightmareSpawnPointTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IGreatSwordChallenge => IGreatSwordChallengeVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ITrapDefenseTip => ITrapDefenseTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IPhotographicTip => IPhotographicTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IVisionSettlementTip => IVisionSettlementTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IVisionSettlementHardTip => IVisionSettlementHardTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IFlipperTip => IFlipperTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ISheriffStartTrack => ISheriffStartTrackVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ISheriffCriminalArrested => ISheriffCriminalArrestedVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ISheriffCashSettlement => ISheriffCashSettlementVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ISwordIntentTip => ISwordIntentTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IRedNameMonsterTip => IRedNameMonsterTipVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IRoleTowerStrongEnemyWarning => IRoleTowerStrongEnemyWarningVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ITeachAutoShowStart => ITeachAutoShowStartVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.ITeachAutoShowEnd => ITeachAutoShowEndVerify.Verify(verifier, tablePos), 
			ICommonTipType_Union.IFrequencyDetectionTip => IFrequencyDetectionTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
