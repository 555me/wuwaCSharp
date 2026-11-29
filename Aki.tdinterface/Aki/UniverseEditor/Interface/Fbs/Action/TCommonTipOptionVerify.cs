using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TCommonTipOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCommonTipOption)typeId switch
		{
			TCommonTipOption.IBadBuKingChallengeTip => IBadBuKingChallengeTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IBlackCatWarning => IBlackCatWarningVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipChallengeCondition => ICommonTipChallengeConditionVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipChallengeFail => ICommonTipChallengeFailVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipChallengeSuccess => ICommonTipChallengeSuccessVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipEnterInRange => ICommonTipEnterInRangeVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipFirstComplete => ICommonTipFirstCompleteVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipGeneralFloatingTip => ICommonTipGeneralFloatingTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipId => ICommonTipIdVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipMissionComplete => ICommonTipMissionCompleteVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipMissionCompleteNew => ICommonTipMissionCompleteNewVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipPrepareCountdown => ICommonTipPrepareCountdownVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipReachChallenge => ICommonTipReachChallengeVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ICommonTipTriggerDelegation => ICommonTipTriggerDelegationVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IDreamlessWarning => IDreamlessWarningVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IFlipperTip => IFlipperTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IFrequencyDetectionTip => IFrequencyDetectionTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IGreatSwordChallenge => IGreatSwordChallengeVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IMoraleAreaTip => IMoraleAreaTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.INightmareLordTip => INightmareLordTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.INightmareSpawnPointTip => INightmareSpawnPointTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IPhotographicTip => IPhotographicTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IPunishReport => IPunishReportVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IRedNameMonsterTip => IRedNameMonsterTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IRemainStarWarning => IRemainStarWarningVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IRoleTowerStrongEnemyWarning => IRoleTowerStrongEnemyWarningVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ISheriffCashSettlement => ISheriffCashSettlementVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ISheriffCriminalArrested => ISheriffCriminalArrestedVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ISheriffStartTrack => ISheriffStartTrackVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ISlashAndTowerTip => ISlashAndTowerTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ISwordIntentTip => ISwordIntentTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ITeachAutoShowEnd => ITeachAutoShowEndVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ITeachAutoShowStart => ITeachAutoShowStartVerify.Verify(verifier, tablePos), 
			TCommonTipOption.ITrapDefenseTip => ITrapDefenseTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IVisionSettlementHardTip => IVisionSettlementHardTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IVisionSettlementTip => IVisionSettlementTipVerify.Verify(verifier, tablePos), 
			TCommonTipOption.IWhiteCatWarning => IWhiteCatWarningVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
