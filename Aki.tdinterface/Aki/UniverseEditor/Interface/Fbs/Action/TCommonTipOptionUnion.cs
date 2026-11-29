using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCommonTipOptionUnion
{
	public TCommonTipOption Type { get; set; }

	public object Value { get; set; }

	public TCommonTipOptionUnion()
	{
		Type = TCommonTipOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBadBuKingChallengeTipT AsIBadBuKingChallengeTip()
	{
		return As<IBadBuKingChallengeTipT>();
	}

	public static TCommonTipOptionUnion FromIBadBuKingChallengeTip(IBadBuKingChallengeTipT _ibadbukingchallengetip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IBadBuKingChallengeTip,
			Value = _ibadbukingchallengetip
		};
	}

	public IBlackCatWarningT AsIBlackCatWarning()
	{
		return As<IBlackCatWarningT>();
	}

	public static TCommonTipOptionUnion FromIBlackCatWarning(IBlackCatWarningT _iblackcatwarning)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IBlackCatWarning,
			Value = _iblackcatwarning
		};
	}

	public ICommonTipChallengeConditionT AsICommonTipChallengeCondition()
	{
		return As<ICommonTipChallengeConditionT>();
	}

	public static TCommonTipOptionUnion FromICommonTipChallengeCondition(ICommonTipChallengeConditionT _icommontipchallengecondition)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipChallengeCondition,
			Value = _icommontipchallengecondition
		};
	}

	public ICommonTipChallengeFailT AsICommonTipChallengeFail()
	{
		return As<ICommonTipChallengeFailT>();
	}

	public static TCommonTipOptionUnion FromICommonTipChallengeFail(ICommonTipChallengeFailT _icommontipchallengefail)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipChallengeFail,
			Value = _icommontipchallengefail
		};
	}

	public ICommonTipChallengeSuccessT AsICommonTipChallengeSuccess()
	{
		return As<ICommonTipChallengeSuccessT>();
	}

	public static TCommonTipOptionUnion FromICommonTipChallengeSuccess(ICommonTipChallengeSuccessT _icommontipchallengesuccess)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipChallengeSuccess,
			Value = _icommontipchallengesuccess
		};
	}

	public ICommonTipEnterInRangeT AsICommonTipEnterInRange()
	{
		return As<ICommonTipEnterInRangeT>();
	}

	public static TCommonTipOptionUnion FromICommonTipEnterInRange(ICommonTipEnterInRangeT _icommontipenterinrange)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipEnterInRange,
			Value = _icommontipenterinrange
		};
	}

	public ICommonTipFirstCompleteT AsICommonTipFirstComplete()
	{
		return As<ICommonTipFirstCompleteT>();
	}

	public static TCommonTipOptionUnion FromICommonTipFirstComplete(ICommonTipFirstCompleteT _icommontipfirstcomplete)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipFirstComplete,
			Value = _icommontipfirstcomplete
		};
	}

	public ICommonTipGeneralFloatingTipT AsICommonTipGeneralFloatingTip()
	{
		return As<ICommonTipGeneralFloatingTipT>();
	}

	public static TCommonTipOptionUnion FromICommonTipGeneralFloatingTip(ICommonTipGeneralFloatingTipT _icommontipgeneralfloatingtip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipGeneralFloatingTip,
			Value = _icommontipgeneralfloatingtip
		};
	}

	public ICommonTipIdT AsICommonTipId()
	{
		return As<ICommonTipIdT>();
	}

	public static TCommonTipOptionUnion FromICommonTipId(ICommonTipIdT _icommontipid)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipId,
			Value = _icommontipid
		};
	}

	public ICommonTipMissionCompleteT AsICommonTipMissionComplete()
	{
		return As<ICommonTipMissionCompleteT>();
	}

	public static TCommonTipOptionUnion FromICommonTipMissionComplete(ICommonTipMissionCompleteT _icommontipmissioncomplete)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipMissionComplete,
			Value = _icommontipmissioncomplete
		};
	}

	public ICommonTipMissionCompleteNewT AsICommonTipMissionCompleteNew()
	{
		return As<ICommonTipMissionCompleteNewT>();
	}

	public static TCommonTipOptionUnion FromICommonTipMissionCompleteNew(ICommonTipMissionCompleteNewT _icommontipmissioncompletenew)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipMissionCompleteNew,
			Value = _icommontipmissioncompletenew
		};
	}

	public ICommonTipPrepareCountdownT AsICommonTipPrepareCountdown()
	{
		return As<ICommonTipPrepareCountdownT>();
	}

	public static TCommonTipOptionUnion FromICommonTipPrepareCountdown(ICommonTipPrepareCountdownT _icommontippreparecountdown)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipPrepareCountdown,
			Value = _icommontippreparecountdown
		};
	}

	public ICommonTipReachChallengeT AsICommonTipReachChallenge()
	{
		return As<ICommonTipReachChallengeT>();
	}

	public static TCommonTipOptionUnion FromICommonTipReachChallenge(ICommonTipReachChallengeT _icommontipreachchallenge)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipReachChallenge,
			Value = _icommontipreachchallenge
		};
	}

	public ICommonTipTriggerDelegationT AsICommonTipTriggerDelegation()
	{
		return As<ICommonTipTriggerDelegationT>();
	}

	public static TCommonTipOptionUnion FromICommonTipTriggerDelegation(ICommonTipTriggerDelegationT _icommontiptriggerdelegation)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ICommonTipTriggerDelegation,
			Value = _icommontiptriggerdelegation
		};
	}

	public IDreamlessWarningT AsIDreamlessWarning()
	{
		return As<IDreamlessWarningT>();
	}

	public static TCommonTipOptionUnion FromIDreamlessWarning(IDreamlessWarningT _idreamlesswarning)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IDreamlessWarning,
			Value = _idreamlesswarning
		};
	}

	public IFlipperTipT AsIFlipperTip()
	{
		return As<IFlipperTipT>();
	}

	public static TCommonTipOptionUnion FromIFlipperTip(IFlipperTipT _iflippertip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IFlipperTip,
			Value = _iflippertip
		};
	}

	public IFrequencyDetectionTipT AsIFrequencyDetectionTip()
	{
		return As<IFrequencyDetectionTipT>();
	}

	public static TCommonTipOptionUnion FromIFrequencyDetectionTip(IFrequencyDetectionTipT _ifrequencydetectiontip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IFrequencyDetectionTip,
			Value = _ifrequencydetectiontip
		};
	}

	public IGreatSwordChallengeT AsIGreatSwordChallenge()
	{
		return As<IGreatSwordChallengeT>();
	}

	public static TCommonTipOptionUnion FromIGreatSwordChallenge(IGreatSwordChallengeT _igreatswordchallenge)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IGreatSwordChallenge,
			Value = _igreatswordchallenge
		};
	}

	public IMoraleAreaTipT AsIMoraleAreaTip()
	{
		return As<IMoraleAreaTipT>();
	}

	public static TCommonTipOptionUnion FromIMoraleAreaTip(IMoraleAreaTipT _imoraleareatip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IMoraleAreaTip,
			Value = _imoraleareatip
		};
	}

	public INightmareLordTipT AsINightmareLordTip()
	{
		return As<INightmareLordTipT>();
	}

	public static TCommonTipOptionUnion FromINightmareLordTip(INightmareLordTipT _inightmarelordtip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.INightmareLordTip,
			Value = _inightmarelordtip
		};
	}

	public INightmareSpawnPointTipT AsINightmareSpawnPointTip()
	{
		return As<INightmareSpawnPointTipT>();
	}

	public static TCommonTipOptionUnion FromINightmareSpawnPointTip(INightmareSpawnPointTipT _inightmarespawnpointtip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.INightmareSpawnPointTip,
			Value = _inightmarespawnpointtip
		};
	}

	public IPhotographicTipT AsIPhotographicTip()
	{
		return As<IPhotographicTipT>();
	}

	public static TCommonTipOptionUnion FromIPhotographicTip(IPhotographicTipT _iphotographictip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IPhotographicTip,
			Value = _iphotographictip
		};
	}

	public IPunishReportT AsIPunishReport()
	{
		return As<IPunishReportT>();
	}

	public static TCommonTipOptionUnion FromIPunishReport(IPunishReportT _ipunishreport)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IPunishReport,
			Value = _ipunishreport
		};
	}

	public IRedNameMonsterTipT AsIRedNameMonsterTip()
	{
		return As<IRedNameMonsterTipT>();
	}

	public static TCommonTipOptionUnion FromIRedNameMonsterTip(IRedNameMonsterTipT _irednamemonstertip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IRedNameMonsterTip,
			Value = _irednamemonstertip
		};
	}

	public IRemainStarWarningT AsIRemainStarWarning()
	{
		return As<IRemainStarWarningT>();
	}

	public static TCommonTipOptionUnion FromIRemainStarWarning(IRemainStarWarningT _iremainstarwarning)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IRemainStarWarning,
			Value = _iremainstarwarning
		};
	}

	public IRoleTowerStrongEnemyWarningT AsIRoleTowerStrongEnemyWarning()
	{
		return As<IRoleTowerStrongEnemyWarningT>();
	}

	public static TCommonTipOptionUnion FromIRoleTowerStrongEnemyWarning(IRoleTowerStrongEnemyWarningT _iroletowerstrongenemywarning)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IRoleTowerStrongEnemyWarning,
			Value = _iroletowerstrongenemywarning
		};
	}

	public ISheriffCashSettlementT AsISheriffCashSettlement()
	{
		return As<ISheriffCashSettlementT>();
	}

	public static TCommonTipOptionUnion FromISheriffCashSettlement(ISheriffCashSettlementT _isheriffcashsettlement)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ISheriffCashSettlement,
			Value = _isheriffcashsettlement
		};
	}

	public ISheriffCriminalArrestedT AsISheriffCriminalArrested()
	{
		return As<ISheriffCriminalArrestedT>();
	}

	public static TCommonTipOptionUnion FromISheriffCriminalArrested(ISheriffCriminalArrestedT _isheriffcriminalarrested)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ISheriffCriminalArrested,
			Value = _isheriffcriminalarrested
		};
	}

	public ISheriffStartTrackT AsISheriffStartTrack()
	{
		return As<ISheriffStartTrackT>();
	}

	public static TCommonTipOptionUnion FromISheriffStartTrack(ISheriffStartTrackT _isheriffstarttrack)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ISheriffStartTrack,
			Value = _isheriffstarttrack
		};
	}

	public ISlashAndTowerTipT AsISlashAndTowerTip()
	{
		return As<ISlashAndTowerTipT>();
	}

	public static TCommonTipOptionUnion FromISlashAndTowerTip(ISlashAndTowerTipT _islashandtowertip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ISlashAndTowerTip,
			Value = _islashandtowertip
		};
	}

	public ISwordIntentTipT AsISwordIntentTip()
	{
		return As<ISwordIntentTipT>();
	}

	public static TCommonTipOptionUnion FromISwordIntentTip(ISwordIntentTipT _iswordintenttip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ISwordIntentTip,
			Value = _iswordintenttip
		};
	}

	public ITeachAutoShowEndT AsITeachAutoShowEnd()
	{
		return As<ITeachAutoShowEndT>();
	}

	public static TCommonTipOptionUnion FromITeachAutoShowEnd(ITeachAutoShowEndT _iteachautoshowend)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ITeachAutoShowEnd,
			Value = _iteachautoshowend
		};
	}

	public ITeachAutoShowStartT AsITeachAutoShowStart()
	{
		return As<ITeachAutoShowStartT>();
	}

	public static TCommonTipOptionUnion FromITeachAutoShowStart(ITeachAutoShowStartT _iteachautoshowstart)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ITeachAutoShowStart,
			Value = _iteachautoshowstart
		};
	}

	public ITrapDefenseTipT AsITrapDefenseTip()
	{
		return As<ITrapDefenseTipT>();
	}

	public static TCommonTipOptionUnion FromITrapDefenseTip(ITrapDefenseTipT _itrapdefensetip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.ITrapDefenseTip,
			Value = _itrapdefensetip
		};
	}

	public IVisionSettlementHardTipT AsIVisionSettlementHardTip()
	{
		return As<IVisionSettlementHardTipT>();
	}

	public static TCommonTipOptionUnion FromIVisionSettlementHardTip(IVisionSettlementHardTipT _ivisionsettlementhardtip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IVisionSettlementHardTip,
			Value = _ivisionsettlementhardtip
		};
	}

	public IVisionSettlementTipT AsIVisionSettlementTip()
	{
		return As<IVisionSettlementTipT>();
	}

	public static TCommonTipOptionUnion FromIVisionSettlementTip(IVisionSettlementTipT _ivisionsettlementtip)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IVisionSettlementTip,
			Value = _ivisionsettlementtip
		};
	}

	public IWhiteCatWarningT AsIWhiteCatWarning()
	{
		return As<IWhiteCatWarningT>();
	}

	public static TCommonTipOptionUnion FromIWhiteCatWarning(IWhiteCatWarningT _iwhitecatwarning)
	{
		return new TCommonTipOptionUnion
		{
			Type = TCommonTipOption.IWhiteCatWarning,
			Value = _iwhitecatwarning
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCommonTipOptionUnion _o)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCommonTipOption.IBadBuKingChallengeTip => IBadBuKingChallengeTip.Pack(builder, _o.AsIBadBuKingChallengeTip()).Value, 
			TCommonTipOption.IBlackCatWarning => IBlackCatWarning.Pack(builder, _o.AsIBlackCatWarning()).Value, 
			TCommonTipOption.ICommonTipChallengeCondition => ICommonTipChallengeCondition.Pack(builder, _o.AsICommonTipChallengeCondition()).Value, 
			TCommonTipOption.ICommonTipChallengeFail => ICommonTipChallengeFail.Pack(builder, _o.AsICommonTipChallengeFail()).Value, 
			TCommonTipOption.ICommonTipChallengeSuccess => ICommonTipChallengeSuccess.Pack(builder, _o.AsICommonTipChallengeSuccess()).Value, 
			TCommonTipOption.ICommonTipEnterInRange => ICommonTipEnterInRange.Pack(builder, _o.AsICommonTipEnterInRange()).Value, 
			TCommonTipOption.ICommonTipFirstComplete => ICommonTipFirstComplete.Pack(builder, _o.AsICommonTipFirstComplete()).Value, 
			TCommonTipOption.ICommonTipGeneralFloatingTip => ICommonTipGeneralFloatingTip.Pack(builder, _o.AsICommonTipGeneralFloatingTip()).Value, 
			TCommonTipOption.ICommonTipId => ICommonTipId.Pack(builder, _o.AsICommonTipId()).Value, 
			TCommonTipOption.ICommonTipMissionComplete => ICommonTipMissionComplete.Pack(builder, _o.AsICommonTipMissionComplete()).Value, 
			TCommonTipOption.ICommonTipMissionCompleteNew => ICommonTipMissionCompleteNew.Pack(builder, _o.AsICommonTipMissionCompleteNew()).Value, 
			TCommonTipOption.ICommonTipPrepareCountdown => ICommonTipPrepareCountdown.Pack(builder, _o.AsICommonTipPrepareCountdown()).Value, 
			TCommonTipOption.ICommonTipReachChallenge => ICommonTipReachChallenge.Pack(builder, _o.AsICommonTipReachChallenge()).Value, 
			TCommonTipOption.ICommonTipTriggerDelegation => ICommonTipTriggerDelegation.Pack(builder, _o.AsICommonTipTriggerDelegation()).Value, 
			TCommonTipOption.IDreamlessWarning => IDreamlessWarning.Pack(builder, _o.AsIDreamlessWarning()).Value, 
			TCommonTipOption.IFlipperTip => IFlipperTip.Pack(builder, _o.AsIFlipperTip()).Value, 
			TCommonTipOption.IFrequencyDetectionTip => IFrequencyDetectionTip.Pack(builder, _o.AsIFrequencyDetectionTip()).Value, 
			TCommonTipOption.IGreatSwordChallenge => IGreatSwordChallenge.Pack(builder, _o.AsIGreatSwordChallenge()).Value, 
			TCommonTipOption.IMoraleAreaTip => IMoraleAreaTip.Pack(builder, _o.AsIMoraleAreaTip()).Value, 
			TCommonTipOption.INightmareLordTip => INightmareLordTip.Pack(builder, _o.AsINightmareLordTip()).Value, 
			TCommonTipOption.INightmareSpawnPointTip => INightmareSpawnPointTip.Pack(builder, _o.AsINightmareSpawnPointTip()).Value, 
			TCommonTipOption.IPhotographicTip => IPhotographicTip.Pack(builder, _o.AsIPhotographicTip()).Value, 
			TCommonTipOption.IPunishReport => IPunishReport.Pack(builder, _o.AsIPunishReport()).Value, 
			TCommonTipOption.IRedNameMonsterTip => IRedNameMonsterTip.Pack(builder, _o.AsIRedNameMonsterTip()).Value, 
			TCommonTipOption.IRemainStarWarning => IRemainStarWarning.Pack(builder, _o.AsIRemainStarWarning()).Value, 
			TCommonTipOption.IRoleTowerStrongEnemyWarning => IRoleTowerStrongEnemyWarning.Pack(builder, _o.AsIRoleTowerStrongEnemyWarning()).Value, 
			TCommonTipOption.ISheriffCashSettlement => ISheriffCashSettlement.Pack(builder, _o.AsISheriffCashSettlement()).Value, 
			TCommonTipOption.ISheriffCriminalArrested => ISheriffCriminalArrested.Pack(builder, _o.AsISheriffCriminalArrested()).Value, 
			TCommonTipOption.ISheriffStartTrack => ISheriffStartTrack.Pack(builder, _o.AsISheriffStartTrack()).Value, 
			TCommonTipOption.ISlashAndTowerTip => ISlashAndTowerTip.Pack(builder, _o.AsISlashAndTowerTip()).Value, 
			TCommonTipOption.ISwordIntentTip => ISwordIntentTip.Pack(builder, _o.AsISwordIntentTip()).Value, 
			TCommonTipOption.ITeachAutoShowEnd => ITeachAutoShowEnd.Pack(builder, _o.AsITeachAutoShowEnd()).Value, 
			TCommonTipOption.ITeachAutoShowStart => ITeachAutoShowStart.Pack(builder, _o.AsITeachAutoShowStart()).Value, 
			TCommonTipOption.ITrapDefenseTip => ITrapDefenseTip.Pack(builder, _o.AsITrapDefenseTip()).Value, 
			TCommonTipOption.IVisionSettlementHardTip => IVisionSettlementHardTip.Pack(builder, _o.AsIVisionSettlementHardTip()).Value, 
			TCommonTipOption.IVisionSettlementTip => IVisionSettlementTip.Pack(builder, _o.AsIVisionSettlementTip()).Value, 
			TCommonTipOption.IWhiteCatWarning => IWhiteCatWarning.Pack(builder, _o.AsIWhiteCatWarning()).Value, 
			_ => 0, 
		};
	}
}
