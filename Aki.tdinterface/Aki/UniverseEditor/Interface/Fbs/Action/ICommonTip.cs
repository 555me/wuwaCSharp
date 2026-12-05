using System;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetTokenBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTokenArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ICommonTip> CreateICommonTip(FlatBufferBuilder builder, TCommonTipOption TipOption_type = TCommonTipOption.NONE, int TipOptionOffset = 0, int Duration = 0, StringOffset TokenOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddToken(builder, TokenOffset);
		AddDuration(builder, Duration);
		AddTipOption(builder, TipOptionOffset);
		AddNullMask(builder, NullMask);
		AddTipOptionType(builder, TipOption_type);
		return EndICommonTip(builder);
	}

	public static void StartICommonTip(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTipOptionType(FlatBufferBuilder builder, TCommonTipOption tipOptionType)
	{
		builder.AddByte(0, (byte)tipOptionType, (byte)0);
	}

	public static void AddTipOption(FlatBufferBuilder builder, int tipOptionOffset)
	{
		builder.AddOffset(1, tipOptionOffset, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, int duration)
	{
		builder.AddInt(2, duration, 0);
	}

	public static void AddToken(FlatBufferBuilder builder, StringOffset tokenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tokenOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICommonTip> EndICommonTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTip>(builder.EndTable());
	}

	public ICommonTipT UnPack()
	{
		ICommonTipT commonTipT = new ICommonTipT();
		UnPackTo(commonTipT);
		return commonTipT;
	}

	public void UnPackTo(ICommonTipT _o)
	{
		_o.TipOption = new TCommonTipOptionUnion();
		_o.TipOption.Type = TipOptionType;
		switch (TipOptionType)
		{
		case TCommonTipOption.IBadBuKingChallengeTip:
			_o.TipOption.Value = (this.TipOption<IBadBuKingChallengeTip>().HasValue ? this.TipOption<IBadBuKingChallengeTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IBlackCatWarning:
			_o.TipOption.Value = (this.TipOption<IBlackCatWarning>().HasValue ? this.TipOption<IBlackCatWarning>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipChallengeCondition:
			_o.TipOption.Value = (this.TipOption<ICommonTipChallengeCondition>().HasValue ? this.TipOption<ICommonTipChallengeCondition>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipChallengeFail:
			_o.TipOption.Value = (this.TipOption<ICommonTipChallengeFail>().HasValue ? this.TipOption<ICommonTipChallengeFail>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipChallengeSuccess:
			_o.TipOption.Value = (this.TipOption<ICommonTipChallengeSuccess>().HasValue ? this.TipOption<ICommonTipChallengeSuccess>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipEnterInRange:
			_o.TipOption.Value = (this.TipOption<ICommonTipEnterInRange>().HasValue ? this.TipOption<ICommonTipEnterInRange>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipFirstComplete:
			_o.TipOption.Value = (this.TipOption<ICommonTipFirstComplete>().HasValue ? this.TipOption<ICommonTipFirstComplete>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipGeneralFloatingTip:
			_o.TipOption.Value = (this.TipOption<ICommonTipGeneralFloatingTip>().HasValue ? this.TipOption<ICommonTipGeneralFloatingTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipId:
			_o.TipOption.Value = (this.TipOption<ICommonTipId>().HasValue ? this.TipOption<ICommonTipId>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipMissionComplete:
			_o.TipOption.Value = (this.TipOption<ICommonTipMissionComplete>().HasValue ? this.TipOption<ICommonTipMissionComplete>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipMissionCompleteNew:
			_o.TipOption.Value = (this.TipOption<ICommonTipMissionCompleteNew>().HasValue ? this.TipOption<ICommonTipMissionCompleteNew>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipPrepareCountdown:
			_o.TipOption.Value = (this.TipOption<ICommonTipPrepareCountdown>().HasValue ? this.TipOption<ICommonTipPrepareCountdown>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipReachChallenge:
			_o.TipOption.Value = (this.TipOption<ICommonTipReachChallenge>().HasValue ? this.TipOption<ICommonTipReachChallenge>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ICommonTipTriggerDelegation:
			_o.TipOption.Value = (this.TipOption<ICommonTipTriggerDelegation>().HasValue ? this.TipOption<ICommonTipTriggerDelegation>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IDreamlessWarning:
			_o.TipOption.Value = (this.TipOption<IDreamlessWarning>().HasValue ? this.TipOption<IDreamlessWarning>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IFlipperTip:
			_o.TipOption.Value = (this.TipOption<IFlipperTip>().HasValue ? this.TipOption<IFlipperTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IFrequencyDetectionTip:
			_o.TipOption.Value = (this.TipOption<IFrequencyDetectionTip>().HasValue ? this.TipOption<IFrequencyDetectionTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IGreatSwordChallenge:
			_o.TipOption.Value = (this.TipOption<IGreatSwordChallenge>().HasValue ? this.TipOption<IGreatSwordChallenge>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IMoraleAreaTip:
			_o.TipOption.Value = (this.TipOption<IMoraleAreaTip>().HasValue ? this.TipOption<IMoraleAreaTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.INightmareLordTip:
			_o.TipOption.Value = (this.TipOption<INightmareLordTip>().HasValue ? this.TipOption<INightmareLordTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.INightmareSpawnPointTip:
			_o.TipOption.Value = (this.TipOption<INightmareSpawnPointTip>().HasValue ? this.TipOption<INightmareSpawnPointTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IPhotographicTip:
			_o.TipOption.Value = (this.TipOption<IPhotographicTip>().HasValue ? this.TipOption<IPhotographicTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IPunishReport:
			_o.TipOption.Value = (this.TipOption<IPunishReport>().HasValue ? this.TipOption<IPunishReport>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IRedNameMonsterTip:
			_o.TipOption.Value = (this.TipOption<IRedNameMonsterTip>().HasValue ? this.TipOption<IRedNameMonsterTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IRemainStarWarning:
			_o.TipOption.Value = (this.TipOption<IRemainStarWarning>().HasValue ? this.TipOption<IRemainStarWarning>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IRoleTowerStrongEnemyWarning:
			_o.TipOption.Value = (this.TipOption<IRoleTowerStrongEnemyWarning>().HasValue ? this.TipOption<IRoleTowerStrongEnemyWarning>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ISheriffCashSettlement:
			_o.TipOption.Value = (this.TipOption<ISheriffCashSettlement>().HasValue ? this.TipOption<ISheriffCashSettlement>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ISheriffCriminalArrested:
			_o.TipOption.Value = (this.TipOption<ISheriffCriminalArrested>().HasValue ? this.TipOption<ISheriffCriminalArrested>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ISheriffStartTrack:
			_o.TipOption.Value = (this.TipOption<ISheriffStartTrack>().HasValue ? this.TipOption<ISheriffStartTrack>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ISlashAndTowerTip:
			_o.TipOption.Value = (this.TipOption<ISlashAndTowerTip>().HasValue ? this.TipOption<ISlashAndTowerTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ISwordIntentTip:
			_o.TipOption.Value = (this.TipOption<ISwordIntentTip>().HasValue ? this.TipOption<ISwordIntentTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ITeachAutoShowEnd:
			_o.TipOption.Value = (this.TipOption<ITeachAutoShowEnd>().HasValue ? this.TipOption<ITeachAutoShowEnd>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ITeachAutoShowStart:
			_o.TipOption.Value = (this.TipOption<ITeachAutoShowStart>().HasValue ? this.TipOption<ITeachAutoShowStart>().Value.UnPack() : null);
			break;
		case TCommonTipOption.ITrapDefenseTip:
			_o.TipOption.Value = (this.TipOption<ITrapDefenseTip>().HasValue ? this.TipOption<ITrapDefenseTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IVisionSettlementHardTip:
			_o.TipOption.Value = (this.TipOption<IVisionSettlementHardTip>().HasValue ? this.TipOption<IVisionSettlementHardTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IVisionSettlementTip:
			_o.TipOption.Value = (this.TipOption<IVisionSettlementTip>().HasValue ? this.TipOption<IVisionSettlementTip>().Value.UnPack() : null);
			break;
		case TCommonTipOption.IWhiteCatWarning:
			_o.TipOption.Value = (this.TipOption<IWhiteCatWarning>().HasValue ? this.TipOption<IWhiteCatWarning>().Value.UnPack() : null);
			break;
		}
		_o.Duration = Duration;
		_o.Token = Token;
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonTip> Pack(FlatBufferBuilder builder, ICommonTipT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCommonTipOption tipOption_type = ((_o.TipOption != null) ? _o.TipOption.Type : TCommonTipOption.NONE);
		int tipOptionOffset = ((_o.TipOption != null) ? TCommonTipOptionUnion.Pack(builder, _o.TipOption) : 0);
		StringOffset tokenOffset = ((_o.Token == null) ? default(StringOffset) : builder.CreateString(_o.Token));
		return CreateICommonTip(builder, tipOption_type, tipOptionOffset, _o.Duration, tokenOffset, _o.NullMask);
	}
}
