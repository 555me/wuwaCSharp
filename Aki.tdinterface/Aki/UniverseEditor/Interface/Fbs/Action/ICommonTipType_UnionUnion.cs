using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipType_UnionUnion
{
	public ICommonTipType_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonTipType_UnionUnion()
	{
		Type = ICommonTipType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonTipTypeT AsICommonTipType()
	{
		return As<ICommonTipTypeT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipType(ICommonTipTypeT _icommontiptype)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipType,
			Value = _icommontiptype
		};
	}

	public ICommonTipChallengeConditionT AsICommonTipChallengeCondition()
	{
		return As<ICommonTipChallengeConditionT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipChallengeCondition(ICommonTipChallengeConditionT _icommontipchallengecondition)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipChallengeCondition,
			Value = _icommontipchallengecondition
		};
	}

	public ICommonTipChallengeSuccessT AsICommonTipChallengeSuccess()
	{
		return As<ICommonTipChallengeSuccessT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipChallengeSuccess(ICommonTipChallengeSuccessT _icommontipchallengesuccess)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipChallengeSuccess,
			Value = _icommontipchallengesuccess
		};
	}

	public ICommonTipChallengeFailT AsICommonTipChallengeFail()
	{
		return As<ICommonTipChallengeFailT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipChallengeFail(ICommonTipChallengeFailT _icommontipchallengefail)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipChallengeFail,
			Value = _icommontipchallengefail
		};
	}

	public ICommonTipReachChallengeT AsICommonTipReachChallenge()
	{
		return As<ICommonTipReachChallengeT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipReachChallenge(ICommonTipReachChallengeT _icommontipreachchallenge)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipReachChallenge,
			Value = _icommontipreachchallenge
		};
	}

	public ICommonTipTriggerDelegationT AsICommonTipTriggerDelegation()
	{
		return As<ICommonTipTriggerDelegationT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipTriggerDelegation(ICommonTipTriggerDelegationT _icommontiptriggerdelegation)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipTriggerDelegation,
			Value = _icommontiptriggerdelegation
		};
	}

	public ICommonTipMissionCompleteT AsICommonTipMissionComplete()
	{
		return As<ICommonTipMissionCompleteT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipMissionComplete(ICommonTipMissionCompleteT _icommontipmissioncomplete)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipMissionComplete,
			Value = _icommontipmissioncomplete
		};
	}

	public ICommonTipMissionCompleteNewT AsICommonTipMissionCompleteNew()
	{
		return As<ICommonTipMissionCompleteNewT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipMissionCompleteNew(ICommonTipMissionCompleteNewT _icommontipmissioncompletenew)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipMissionCompleteNew,
			Value = _icommontipmissioncompletenew
		};
	}

	public ICommonTipGeneralFloatingTipT AsICommonTipGeneralFloatingTip()
	{
		return As<ICommonTipGeneralFloatingTipT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipGeneralFloatingTip(ICommonTipGeneralFloatingTipT _icommontipgeneralfloatingtip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipGeneralFloatingTip,
			Value = _icommontipgeneralfloatingtip
		};
	}

	public ICommonTipIdT AsICommonTipId()
	{
		return As<ICommonTipIdT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipId(ICommonTipIdT _icommontipid)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipId,
			Value = _icommontipid
		};
	}

	public ICommonTipPrepareCountdownT AsICommonTipPrepareCountdown()
	{
		return As<ICommonTipPrepareCountdownT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipPrepareCountdown(ICommonTipPrepareCountdownT _icommontippreparecountdown)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipPrepareCountdown,
			Value = _icommontippreparecountdown
		};
	}

	public ICommonTipEnterInRangeT AsICommonTipEnterInRange()
	{
		return As<ICommonTipEnterInRangeT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipEnterInRange(ICommonTipEnterInRangeT _icommontipenterinrange)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipEnterInRange,
			Value = _icommontipenterinrange
		};
	}

	public ICommonTipFirstCompleteT AsICommonTipFirstComplete()
	{
		return As<ICommonTipFirstCompleteT>();
	}

	public static ICommonTipType_UnionUnion FromICommonTipFirstComplete(ICommonTipFirstCompleteT _icommontipfirstcomplete)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ICommonTipFirstComplete,
			Value = _icommontipfirstcomplete
		};
	}

	public IRemainStarWarningT AsIRemainStarWarning()
	{
		return As<IRemainStarWarningT>();
	}

	public static ICommonTipType_UnionUnion FromIRemainStarWarning(IRemainStarWarningT _iremainstarwarning)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IRemainStarWarning,
			Value = _iremainstarwarning
		};
	}

	public ISlashAndTowerTipT AsISlashAndTowerTip()
	{
		return As<ISlashAndTowerTipT>();
	}

	public static ICommonTipType_UnionUnion FromISlashAndTowerTip(ISlashAndTowerTipT _islashandtowertip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ISlashAndTowerTip,
			Value = _islashandtowertip
		};
	}

	public IDreamlessWarningT AsIDreamlessWarning()
	{
		return As<IDreamlessWarningT>();
	}

	public static ICommonTipType_UnionUnion FromIDreamlessWarning(IDreamlessWarningT _idreamlesswarning)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IDreamlessWarning,
			Value = _idreamlesswarning
		};
	}

	public IBlackCatWarningT AsIBlackCatWarning()
	{
		return As<IBlackCatWarningT>();
	}

	public static ICommonTipType_UnionUnion FromIBlackCatWarning(IBlackCatWarningT _iblackcatwarning)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IBlackCatWarning,
			Value = _iblackcatwarning
		};
	}

	public IWhiteCatWarningT AsIWhiteCatWarning()
	{
		return As<IWhiteCatWarningT>();
	}

	public static ICommonTipType_UnionUnion FromIWhiteCatWarning(IWhiteCatWarningT _iwhitecatwarning)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IWhiteCatWarning,
			Value = _iwhitecatwarning
		};
	}

	public IBadBuKingChallengeTipT AsIBadBuKingChallengeTip()
	{
		return As<IBadBuKingChallengeTipT>();
	}

	public static ICommonTipType_UnionUnion FromIBadBuKingChallengeTip(IBadBuKingChallengeTipT _ibadbukingchallengetip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IBadBuKingChallengeTip,
			Value = _ibadbukingchallengetip
		};
	}

	public IPunishReportT AsIPunishReport()
	{
		return As<IPunishReportT>();
	}

	public static ICommonTipType_UnionUnion FromIPunishReport(IPunishReportT _ipunishreport)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IPunishReport,
			Value = _ipunishreport
		};
	}

	public IMoraleAreaTipT AsIMoraleAreaTip()
	{
		return As<IMoraleAreaTipT>();
	}

	public static ICommonTipType_UnionUnion FromIMoraleAreaTip(IMoraleAreaTipT _imoraleareatip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IMoraleAreaTip,
			Value = _imoraleareatip
		};
	}

	public INightmareLordTipT AsINightmareLordTip()
	{
		return As<INightmareLordTipT>();
	}

	public static ICommonTipType_UnionUnion FromINightmareLordTip(INightmareLordTipT _inightmarelordtip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.INightmareLordTip,
			Value = _inightmarelordtip
		};
	}

	public INightmareSpawnPointTipT AsINightmareSpawnPointTip()
	{
		return As<INightmareSpawnPointTipT>();
	}

	public static ICommonTipType_UnionUnion FromINightmareSpawnPointTip(INightmareSpawnPointTipT _inightmarespawnpointtip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.INightmareSpawnPointTip,
			Value = _inightmarespawnpointtip
		};
	}

	public IGreatSwordChallengeT AsIGreatSwordChallenge()
	{
		return As<IGreatSwordChallengeT>();
	}

	public static ICommonTipType_UnionUnion FromIGreatSwordChallenge(IGreatSwordChallengeT _igreatswordchallenge)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IGreatSwordChallenge,
			Value = _igreatswordchallenge
		};
	}

	public ITrapDefenseTipT AsITrapDefenseTip()
	{
		return As<ITrapDefenseTipT>();
	}

	public static ICommonTipType_UnionUnion FromITrapDefenseTip(ITrapDefenseTipT _itrapdefensetip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ITrapDefenseTip,
			Value = _itrapdefensetip
		};
	}

	public IPhotographicTipT AsIPhotographicTip()
	{
		return As<IPhotographicTipT>();
	}

	public static ICommonTipType_UnionUnion FromIPhotographicTip(IPhotographicTipT _iphotographictip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IPhotographicTip,
			Value = _iphotographictip
		};
	}

	public IVisionSettlementTipT AsIVisionSettlementTip()
	{
		return As<IVisionSettlementTipT>();
	}

	public static ICommonTipType_UnionUnion FromIVisionSettlementTip(IVisionSettlementTipT _ivisionsettlementtip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IVisionSettlementTip,
			Value = _ivisionsettlementtip
		};
	}

	public IVisionSettlementHardTipT AsIVisionSettlementHardTip()
	{
		return As<IVisionSettlementHardTipT>();
	}

	public static ICommonTipType_UnionUnion FromIVisionSettlementHardTip(IVisionSettlementHardTipT _ivisionsettlementhardtip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IVisionSettlementHardTip,
			Value = _ivisionsettlementhardtip
		};
	}

	public IFlipperTipT AsIFlipperTip()
	{
		return As<IFlipperTipT>();
	}

	public static ICommonTipType_UnionUnion FromIFlipperTip(IFlipperTipT _iflippertip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IFlipperTip,
			Value = _iflippertip
		};
	}

	public ISheriffStartTrackT AsISheriffStartTrack()
	{
		return As<ISheriffStartTrackT>();
	}

	public static ICommonTipType_UnionUnion FromISheriffStartTrack(ISheriffStartTrackT _isheriffstarttrack)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ISheriffStartTrack,
			Value = _isheriffstarttrack
		};
	}

	public ISheriffCriminalArrestedT AsISheriffCriminalArrested()
	{
		return As<ISheriffCriminalArrestedT>();
	}

	public static ICommonTipType_UnionUnion FromISheriffCriminalArrested(ISheriffCriminalArrestedT _isheriffcriminalarrested)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ISheriffCriminalArrested,
			Value = _isheriffcriminalarrested
		};
	}

	public ISheriffCashSettlementT AsISheriffCashSettlement()
	{
		return As<ISheriffCashSettlementT>();
	}

	public static ICommonTipType_UnionUnion FromISheriffCashSettlement(ISheriffCashSettlementT _isheriffcashsettlement)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ISheriffCashSettlement,
			Value = _isheriffcashsettlement
		};
	}

	public ISwordIntentTipT AsISwordIntentTip()
	{
		return As<ISwordIntentTipT>();
	}

	public static ICommonTipType_UnionUnion FromISwordIntentTip(ISwordIntentTipT _iswordintenttip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ISwordIntentTip,
			Value = _iswordintenttip
		};
	}

	public IRedNameMonsterTipT AsIRedNameMonsterTip()
	{
		return As<IRedNameMonsterTipT>();
	}

	public static ICommonTipType_UnionUnion FromIRedNameMonsterTip(IRedNameMonsterTipT _irednamemonstertip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IRedNameMonsterTip,
			Value = _irednamemonstertip
		};
	}

	public IRoleTowerStrongEnemyWarningT AsIRoleTowerStrongEnemyWarning()
	{
		return As<IRoleTowerStrongEnemyWarningT>();
	}

	public static ICommonTipType_UnionUnion FromIRoleTowerStrongEnemyWarning(IRoleTowerStrongEnemyWarningT _iroletowerstrongenemywarning)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IRoleTowerStrongEnemyWarning,
			Value = _iroletowerstrongenemywarning
		};
	}

	public ITeachAutoShowStartT AsITeachAutoShowStart()
	{
		return As<ITeachAutoShowStartT>();
	}

	public static ICommonTipType_UnionUnion FromITeachAutoShowStart(ITeachAutoShowStartT _iteachautoshowstart)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ITeachAutoShowStart,
			Value = _iteachautoshowstart
		};
	}

	public ITeachAutoShowEndT AsITeachAutoShowEnd()
	{
		return As<ITeachAutoShowEndT>();
	}

	public static ICommonTipType_UnionUnion FromITeachAutoShowEnd(ITeachAutoShowEndT _iteachautoshowend)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.ITeachAutoShowEnd,
			Value = _iteachautoshowend
		};
	}

	public IFrequencyDetectionTipT AsIFrequencyDetectionTip()
	{
		return As<IFrequencyDetectionTipT>();
	}

	public static ICommonTipType_UnionUnion FromIFrequencyDetectionTip(IFrequencyDetectionTipT _ifrequencydetectiontip)
	{
		return new ICommonTipType_UnionUnion
		{
			Type = ICommonTipType_Union.IFrequencyDetectionTip,
			Value = _ifrequencydetectiontip
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonTipType_UnionUnion _o)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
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
		return _o.Type switch
		{
			ICommonTipType_Union.ICommonTipType => ICommonTipType.Pack(builder, _o.AsICommonTipType()).Value, 
			ICommonTipType_Union.ICommonTipChallengeCondition => ICommonTipChallengeCondition.Pack(builder, _o.AsICommonTipChallengeCondition()).Value, 
			ICommonTipType_Union.ICommonTipChallengeSuccess => ICommonTipChallengeSuccess.Pack(builder, _o.AsICommonTipChallengeSuccess()).Value, 
			ICommonTipType_Union.ICommonTipChallengeFail => ICommonTipChallengeFail.Pack(builder, _o.AsICommonTipChallengeFail()).Value, 
			ICommonTipType_Union.ICommonTipReachChallenge => ICommonTipReachChallenge.Pack(builder, _o.AsICommonTipReachChallenge()).Value, 
			ICommonTipType_Union.ICommonTipTriggerDelegation => ICommonTipTriggerDelegation.Pack(builder, _o.AsICommonTipTriggerDelegation()).Value, 
			ICommonTipType_Union.ICommonTipMissionComplete => ICommonTipMissionComplete.Pack(builder, _o.AsICommonTipMissionComplete()).Value, 
			ICommonTipType_Union.ICommonTipMissionCompleteNew => ICommonTipMissionCompleteNew.Pack(builder, _o.AsICommonTipMissionCompleteNew()).Value, 
			ICommonTipType_Union.ICommonTipGeneralFloatingTip => ICommonTipGeneralFloatingTip.Pack(builder, _o.AsICommonTipGeneralFloatingTip()).Value, 
			ICommonTipType_Union.ICommonTipId => ICommonTipId.Pack(builder, _o.AsICommonTipId()).Value, 
			ICommonTipType_Union.ICommonTipPrepareCountdown => ICommonTipPrepareCountdown.Pack(builder, _o.AsICommonTipPrepareCountdown()).Value, 
			ICommonTipType_Union.ICommonTipEnterInRange => ICommonTipEnterInRange.Pack(builder, _o.AsICommonTipEnterInRange()).Value, 
			ICommonTipType_Union.ICommonTipFirstComplete => ICommonTipFirstComplete.Pack(builder, _o.AsICommonTipFirstComplete()).Value, 
			ICommonTipType_Union.IRemainStarWarning => IRemainStarWarning.Pack(builder, _o.AsIRemainStarWarning()).Value, 
			ICommonTipType_Union.ISlashAndTowerTip => ISlashAndTowerTip.Pack(builder, _o.AsISlashAndTowerTip()).Value, 
			ICommonTipType_Union.IDreamlessWarning => IDreamlessWarning.Pack(builder, _o.AsIDreamlessWarning()).Value, 
			ICommonTipType_Union.IBlackCatWarning => IBlackCatWarning.Pack(builder, _o.AsIBlackCatWarning()).Value, 
			ICommonTipType_Union.IWhiteCatWarning => IWhiteCatWarning.Pack(builder, _o.AsIWhiteCatWarning()).Value, 
			ICommonTipType_Union.IBadBuKingChallengeTip => IBadBuKingChallengeTip.Pack(builder, _o.AsIBadBuKingChallengeTip()).Value, 
			ICommonTipType_Union.IPunishReport => IPunishReport.Pack(builder, _o.AsIPunishReport()).Value, 
			ICommonTipType_Union.IMoraleAreaTip => IMoraleAreaTip.Pack(builder, _o.AsIMoraleAreaTip()).Value, 
			ICommonTipType_Union.INightmareLordTip => INightmareLordTip.Pack(builder, _o.AsINightmareLordTip()).Value, 
			ICommonTipType_Union.INightmareSpawnPointTip => INightmareSpawnPointTip.Pack(builder, _o.AsINightmareSpawnPointTip()).Value, 
			ICommonTipType_Union.IGreatSwordChallenge => IGreatSwordChallenge.Pack(builder, _o.AsIGreatSwordChallenge()).Value, 
			ICommonTipType_Union.ITrapDefenseTip => ITrapDefenseTip.Pack(builder, _o.AsITrapDefenseTip()).Value, 
			ICommonTipType_Union.IPhotographicTip => IPhotographicTip.Pack(builder, _o.AsIPhotographicTip()).Value, 
			ICommonTipType_Union.IVisionSettlementTip => IVisionSettlementTip.Pack(builder, _o.AsIVisionSettlementTip()).Value, 
			ICommonTipType_Union.IVisionSettlementHardTip => IVisionSettlementHardTip.Pack(builder, _o.AsIVisionSettlementHardTip()).Value, 
			ICommonTipType_Union.IFlipperTip => IFlipperTip.Pack(builder, _o.AsIFlipperTip()).Value, 
			ICommonTipType_Union.ISheriffStartTrack => ISheriffStartTrack.Pack(builder, _o.AsISheriffStartTrack()).Value, 
			ICommonTipType_Union.ISheriffCriminalArrested => ISheriffCriminalArrested.Pack(builder, _o.AsISheriffCriminalArrested()).Value, 
			ICommonTipType_Union.ISheriffCashSettlement => ISheriffCashSettlement.Pack(builder, _o.AsISheriffCashSettlement()).Value, 
			ICommonTipType_Union.ISwordIntentTip => ISwordIntentTip.Pack(builder, _o.AsISwordIntentTip()).Value, 
			ICommonTipType_Union.IRedNameMonsterTip => IRedNameMonsterTip.Pack(builder, _o.AsIRedNameMonsterTip()).Value, 
			ICommonTipType_Union.IRoleTowerStrongEnemyWarning => IRoleTowerStrongEnemyWarning.Pack(builder, _o.AsIRoleTowerStrongEnemyWarning()).Value, 
			ICommonTipType_Union.ITeachAutoShowStart => ITeachAutoShowStart.Pack(builder, _o.AsITeachAutoShowStart()).Value, 
			ICommonTipType_Union.ITeachAutoShowEnd => ITeachAutoShowEnd.Pack(builder, _o.AsITeachAutoShowEnd()).Value, 
			ICommonTipType_Union.IFrequencyDetectionTip => IFrequencyDetectionTip.Pack(builder, _o.AsIFrequencyDetectionTip()).Value, 
			_ => 0, 
		};
	}
}
