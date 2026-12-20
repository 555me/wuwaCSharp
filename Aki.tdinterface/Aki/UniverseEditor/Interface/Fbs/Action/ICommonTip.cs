using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCommonTipOption TipOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCommonTipOption.NONE;
			}
			return (TCommonTipOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Duration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Token
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICommonTip GetRootAsICommonTip(ByteBuffer _bb)
	{
		return GetRootAsICommonTip(_bb, default);
	}

	public static ICommonTip GetRootAsICommonTip(ByteBuffer _bb, ICommonTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TipOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBadBuKingChallengeTip TipOptionAsIBadBuKingChallengeTip()
	{
		return this.TipOption<IBadBuKingChallengeTip>().Value;
	}

	public IBlackCatWarning TipOptionAsIBlackCatWarning()
	{
		return this.TipOption<IBlackCatWarning>().Value;
	}

	public ICommonTipChallengeCondition TipOptionAsICommonTipChallengeCondition()
	{
		return this.TipOption<ICommonTipChallengeCondition>().Value;
	}

	public ICommonTipChallengeFail TipOptionAsICommonTipChallengeFail()
	{
		return this.TipOption<ICommonTipChallengeFail>().Value;
	}

	public ICommonTipChallengeSuccess TipOptionAsICommonTipChallengeSuccess()
	{
		return this.TipOption<ICommonTipChallengeSuccess>().Value;
	}

	public ICommonTipEnterInRange TipOptionAsICommonTipEnterInRange()
	{
		return this.TipOption<ICommonTipEnterInRange>().Value;
	}

	public ICommonTipFirstComplete TipOptionAsICommonTipFirstComplete()
	{
		return this.TipOption<ICommonTipFirstComplete>().Value;
	}

	public ICommonTipGeneralFloatingTip TipOptionAsICommonTipGeneralFloatingTip()
	{
		return this.TipOption<ICommonTipGeneralFloatingTip>().Value;
	}

	public ICommonTipId TipOptionAsICommonTipId()
	{
		return this.TipOption<ICommonTipId>().Value;
	}

	public ICommonTipMissionComplete TipOptionAsICommonTipMissionComplete()
	{
		return this.TipOption<ICommonTipMissionComplete>().Value;
	}

	public ICommonTipMissionCompleteNew TipOptionAsICommonTipMissionCompleteNew()
	{
		return this.TipOption<ICommonTipMissionCompleteNew>().Value;
	}

	public ICommonTipPrepareCountdown TipOptionAsICommonTipPrepareCountdown()
	{
		return this.TipOption<ICommonTipPrepareCountdown>().Value;
	}

	public ICommonTipReachChallenge TipOptionAsICommonTipReachChallenge()
	{
		return this.TipOption<ICommonTipReachChallenge>().Value;
	}

	public ICommonTipTriggerDelegation TipOptionAsICommonTipTriggerDelegation()
	{
		return this.TipOption<ICommonTipTriggerDelegation>().Value;
	}

	public IDreamlessWarning TipOptionAsIDreamlessWarning()
	{
		return this.TipOption<IDreamlessWarning>().Value;
	}

	public IFlipperTip TipOptionAsIFlipperTip()
	{
		return this.TipOption<IFlipperTip>().Value;
	}

	public IFrequencyDetectionTip TipOptionAsIFrequencyDetectionTip()
	{
		return this.TipOption<IFrequencyDetectionTip>().Value;
	}

	public IGreatSwordChallenge TipOptionAsIGreatSwordChallenge()
	{
		return this.TipOption<IGreatSwordChallenge>().Value;
	}

	public IMoraleAreaTip TipOptionAsIMoraleAreaTip()
	{
		return this.TipOption<IMoraleAreaTip>().Value;
	}

	public INightmareLordTip TipOptionAsINightmareLordTip()
	{
		return this.TipOption<INightmareLordTip>().Value;
	}

	public INightmareSpawnPointTip TipOptionAsINightmareSpawnPointTip()
	{
		return this.TipOption<INightmareSpawnPointTip>().Value;
	}

	public IPhotographicTip TipOptionAsIPhotographicTip()
	{
		return this.TipOption<IPhotographicTip>().Value;
	}

	public IPunishReport TipOptionAsIPunishReport()
	{
		return this.TipOption<IPunishReport>().Value;
	}

	public IRandomEventStartTip TipOptionAsIRandomEventStartTip()
	{
		return this.TipOption<IRandomEventStartTip>().Value;
	}

	public IRedNameMonsterTip TipOptionAsIRedNameMonsterTip()
	{
		return this.TipOption<IRedNameMonsterTip>().Value;
	}

	public IRemainStarWarning TipOptionAsIRemainStarWarning()
	{
		return this.TipOption<IRemainStarWarning>().Value;
	}

	public IRoleTowerStrongEnemyWarning TipOptionAsIRoleTowerStrongEnemyWarning()
	{
		return this.TipOption<IRoleTowerStrongEnemyWarning>().Value;
	}

	public ISheriffCashSettlement TipOptionAsISheriffCashSettlement()
	{
		return this.TipOption<ISheriffCashSettlement>().Value;
	}

	public ISheriffCriminalArrested TipOptionAsISheriffCriminalArrested()
	{
		return this.TipOption<ISheriffCriminalArrested>().Value;
	}

	public ISheriffStartTrack TipOptionAsISheriffStartTrack()
	{
		return this.TipOption<ISheriffStartTrack>().Value;
	}

	public ISlashAndTowerTip TipOptionAsISlashAndTowerTip()
	{
		return this.TipOption<ISlashAndTowerTip>().Value;
	}

	public ISwordIntentTip TipOptionAsISwordIntentTip()
	{
		return this.TipOption<ISwordIntentTip>().Value;
	}

	public ITeachAutoShowEnd TipOptionAsITeachAutoShowEnd()
	{
		return this.TipOption<ITeachAutoShowEnd>().Value;
	}

	public ITeachAutoShowStart TipOptionAsITeachAutoShowStart()
	{
		return this.TipOption<ITeachAutoShowStart>().Value;
	}

	public ITrapDefenseTip TipOptionAsITrapDefenseTip()
	{
		return this.TipOption<ITrapDefenseTip>().Value;
	}

	public IVisionSettlementHardTip TipOptionAsIVisionSettlementHardTip()
	{
		return this.TipOption<IVisionSettlementHardTip>().Value;
	}

	public IVisionSettlementTip TipOptionAsIVisionSettlementTip()
	{
		return this.TipOption<IVisionSettlementTip>().Value;
	}

	public IWhiteCatWarning TipOptionAsIWhiteCatWarning()
	{
		return this.TipOption<IWhiteCatWarning>().Value;
	}
}
