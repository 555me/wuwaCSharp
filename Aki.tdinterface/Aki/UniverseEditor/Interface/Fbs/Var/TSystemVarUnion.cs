using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TSystemVarUnion
{
	public TSystemVar Type { get; set; }

	public object Value { get; set; }

	public TSystemVarUnion()
	{
		Type = TSystemVar.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbAdjustPosPreferenceT AsIBvbAdjustPosPreference()
	{
		return As<IBvbAdjustPosPreferenceT>();
	}

	public static TSystemVarUnion FromIBvbAdjustPosPreference(IBvbAdjustPosPreferenceT _ibvbadjustpospreference)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbAdjustPosPreference,
			Value = _ibvbadjustpospreference
		};
	}

	public IBvbCurRoundT AsIBvbCurRound()
	{
		return As<IBvbCurRoundT>();
	}

	public static TSystemVarUnion FromIBvbCurRound(IBvbCurRoundT _ibvbcurround)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbCurRound,
			Value = _ibvbcurround
		};
	}

	public IBvbDungeonStageT AsIBvbDungeonStage()
	{
		return As<IBvbDungeonStageT>();
	}

	public static TSystemVarUnion FromIBvbDungeonStage(IBvbDungeonStageT _ibvbdungeonstage)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbDungeonStage,
			Value = _ibvbdungeonstage
		};
	}

	public IBvbFetchHandCardT AsIBvbFetchHandCard()
	{
		return As<IBvbFetchHandCardT>();
	}

	public static TSystemVarUnion FromIBvbFetchHandCard(IBvbFetchHandCardT _ibvbfetchhandcard)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbFetchHandCard,
			Value = _ibvbfetchhandcard
		};
	}

	public IBvbGetBoardCardT AsIBvbGetBoardCard()
	{
		return As<IBvbGetBoardCardT>();
	}

	public static TSystemVarUnion FromIBvbGetBoardCard(IBvbGetBoardCardT _ibvbgetboardcard)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbGetBoardCard,
			Value = _ibvbgetboardcard
		};
	}

	public IBvbGetCardChangeUseT AsIBvbGetCardChangeUse()
	{
		return As<IBvbGetCardChangeUseT>();
	}

	public static TSystemVarUnion FromIBvbGetCardChangeUse(IBvbGetCardChangeUseT _ibvbgetcardchangeuse)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbGetCardChangeUse,
			Value = _ibvbgetcardchangeuse
		};
	}

	public IBvbGetCardEvolvedUseT AsIBvbGetCardEvolvedUse()
	{
		return As<IBvbGetCardEvolvedUseT>();
	}

	public static TSystemVarUnion FromIBvbGetCardEvolvedUse(IBvbGetCardEvolvedUseT _ibvbgetcardevolveduse)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbGetCardEvolvedUse,
			Value = _ibvbgetcardevolveduse
		};
	}

	public IBvbGetCardPosT AsIBvbGetCardPos()
	{
		return As<IBvbGetCardPosT>();
	}

	public static TSystemVarUnion FromIBvbGetCardPos(IBvbGetCardPosT _ibvbgetcardpos)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbGetCardPos,
			Value = _ibvbgetcardpos
		};
	}

	public IBvbMaxBoardCardCountT AsIBvbMaxBoardCardCount()
	{
		return As<IBvbMaxBoardCardCountT>();
	}

	public static TSystemVarUnion FromIBvbMaxBoardCardCount(IBvbMaxBoardCardCountT _ibvbmaxboardcardcount)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbMaxBoardCardCount,
			Value = _ibvbmaxboardcardcount
		};
	}

	public IBvbMaxRoundT AsIBvbMaxRound()
	{
		return As<IBvbMaxRoundT>();
	}

	public static TSystemVarUnion FromIBvbMaxRound(IBvbMaxRoundT _ibvbmaxround)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbMaxRound,
			Value = _ibvbmaxround
		};
	}

	public IBvbNpcCardNumT AsIBvbNpcCardNum()
	{
		return As<IBvbNpcCardNumT>();
	}

	public static TSystemVarUnion FromIBvbNpcCardNum(IBvbNpcCardNumT _ibvbnpccardnum)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcCardNum,
			Value = _ibvbnpccardnum
		};
	}

	public IBvbNpcCurBoardCardCountT AsIBvbNpcCurBoardCardCount()
	{
		return As<IBvbNpcCurBoardCardCountT>();
	}

	public static TSystemVarUnion FromIBvbNpcCurBoardCardCount(IBvbNpcCurBoardCardCountT _ibvbnpccurboardcardcount)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcCurBoardCardCount,
			Value = _ibvbnpccurboardcardcount
		};
	}

	public IBvbNpcCurEnergyT AsIBvbNpcCurEnergy()
	{
		return As<IBvbNpcCurEnergyT>();
	}

	public static TSystemVarUnion FromIBvbNpcCurEnergy(IBvbNpcCurEnergyT _ibvbnpccurenergy)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcCurEnergy,
			Value = _ibvbnpccurenergy
		};
	}

	public IBvbNpcHpT AsIBvbNpcHp()
	{
		return As<IBvbNpcHpT>();
	}

	public static TSystemVarUnion FromIBvbNpcHp(IBvbNpcHpT _ibvbnpchp)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcHp,
			Value = _ibvbnpchp
		};
	}

	public IBvbNpcHpValueT AsIBvbNpcHpValue()
	{
		return As<IBvbNpcHpValueT>();
	}

	public static TSystemVarUnion FromIBvbNpcHpValue(IBvbNpcHpValueT _ibvbnpchpvalue)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcHpValue,
			Value = _ibvbnpchpvalue
		};
	}

	public IBvbNpcScoreT AsIBvbNpcScore()
	{
		return As<IBvbNpcScoreT>();
	}

	public static TSystemVarUnion FromIBvbNpcScore(IBvbNpcScoreT _ibvbnpcscore)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbNpcScore,
			Value = _ibvbnpcscore
		};
	}

	public IBvbPlayerHpT AsIBvbPlayerHp()
	{
		return As<IBvbPlayerHpT>();
	}

	public static TSystemVarUnion FromIBvbPlayerHp(IBvbPlayerHpT _ibvbplayerhp)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbPlayerHp,
			Value = _ibvbplayerhp
		};
	}

	public IBvbPlayerHpValueT AsIBvbPlayerHpValue()
	{
		return As<IBvbPlayerHpValueT>();
	}

	public static TSystemVarUnion FromIBvbPlayerHpValue(IBvbPlayerHpValueT _ibvbplayerhpvalue)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbPlayerHpValue,
			Value = _ibvbplayerhpvalue
		};
	}

	public IBvbPlayerScoreT AsIBvbPlayerScore()
	{
		return As<IBvbPlayerScoreT>();
	}

	public static TSystemVarUnion FromIBvbPlayerScore(IBvbPlayerScoreT _ibvbplayerscore)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbPlayerScore,
			Value = _ibvbplayerscore
		};
	}

	public IBvbRemainEvolveTimeThisTurnT AsIBvbRemainEvolveTimeThisTurn()
	{
		return As<IBvbRemainEvolveTimeThisTurnT>();
	}

	public static TSystemVarUnion FromIBvbRemainEvolveTimeThisTurn(IBvbRemainEvolveTimeThisTurnT _ibvbremainevolvetimethisturn)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbRemainEvolveTimeThisTurn,
			Value = _ibvbremainevolvetimethisturn
		};
	}

	public ICommonHostToTargetDistanceT AsICommonHostToTargetDistance()
	{
		return As<ICommonHostToTargetDistanceT>();
	}

	public static TSystemVarUnion FromICommonHostToTargetDistance(ICommonHostToTargetDistanceT _icommonhosttotargetdistance)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.ICommonHostToTargetDistance,
			Value = _icommonhosttotargetdistance
		};
	}

	public ICommonHotFixVarT AsICommonHotFixVar()
	{
		return As<ICommonHotFixVarT>();
	}

	public static TSystemVarUnion FromICommonHotFixVar(ICommonHotFixVarT _icommonhotfixvar)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.ICommonHotFixVar,
			Value = _icommonhotfixvar
		};
	}

	public IQuestBranchPageIdT AsIQuestBranchPageId()
	{
		return As<IQuestBranchPageIdT>();
	}

	public static TSystemVarUnion FromIQuestBranchPageId(IQuestBranchPageIdT _iquestbranchpageid)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IQuestBranchPageId,
			Value = _iquestbranchpageid
		};
	}

	public IBvbCustomSystemVarIntT AsIBvbCustomSystemVarInt()
	{
		return As<IBvbCustomSystemVarIntT>();
	}

	public static TSystemVarUnion FromIBvbCustomSystemVarInt(IBvbCustomSystemVarIntT _ibvbcustomsystemvarint)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbCustomSystemVarInt,
			Value = _ibvbcustomsystemvarint
		};
	}

	public IBvbCustomSystemVarFloatT AsIBvbCustomSystemVarFloat()
	{
		return As<IBvbCustomSystemVarFloatT>();
	}

	public static TSystemVarUnion FromIBvbCustomSystemVarFloat(IBvbCustomSystemVarFloatT _ibvbcustomsystemvarfloat)
	{
		return new TSystemVarUnion
		{
			Type = TSystemVar.IBvbCustomSystemVarFloat,
			Value = _ibvbcustomsystemvarfloat
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSystemVarUnion _o)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSystemVar.IBvbAdjustPosPreference => IBvbAdjustPosPreference.Pack(builder, _o.AsIBvbAdjustPosPreference()).Value, 
			TSystemVar.IBvbCurRound => IBvbCurRound.Pack(builder, _o.AsIBvbCurRound()).Value, 
			TSystemVar.IBvbDungeonStage => IBvbDungeonStage.Pack(builder, _o.AsIBvbDungeonStage()).Value, 
			TSystemVar.IBvbFetchHandCard => IBvbFetchHandCard.Pack(builder, _o.AsIBvbFetchHandCard()).Value, 
			TSystemVar.IBvbGetBoardCard => IBvbGetBoardCard.Pack(builder, _o.AsIBvbGetBoardCard()).Value, 
			TSystemVar.IBvbGetCardChangeUse => IBvbGetCardChangeUse.Pack(builder, _o.AsIBvbGetCardChangeUse()).Value, 
			TSystemVar.IBvbGetCardEvolvedUse => IBvbGetCardEvolvedUse.Pack(builder, _o.AsIBvbGetCardEvolvedUse()).Value, 
			TSystemVar.IBvbGetCardPos => IBvbGetCardPos.Pack(builder, _o.AsIBvbGetCardPos()).Value, 
			TSystemVar.IBvbMaxBoardCardCount => IBvbMaxBoardCardCount.Pack(builder, _o.AsIBvbMaxBoardCardCount()).Value, 
			TSystemVar.IBvbMaxRound => IBvbMaxRound.Pack(builder, _o.AsIBvbMaxRound()).Value, 
			TSystemVar.IBvbNpcCardNum => IBvbNpcCardNum.Pack(builder, _o.AsIBvbNpcCardNum()).Value, 
			TSystemVar.IBvbNpcCurBoardCardCount => IBvbNpcCurBoardCardCount.Pack(builder, _o.AsIBvbNpcCurBoardCardCount()).Value, 
			TSystemVar.IBvbNpcCurEnergy => IBvbNpcCurEnergy.Pack(builder, _o.AsIBvbNpcCurEnergy()).Value, 
			TSystemVar.IBvbNpcHp => IBvbNpcHp.Pack(builder, _o.AsIBvbNpcHp()).Value, 
			TSystemVar.IBvbNpcHpValue => IBvbNpcHpValue.Pack(builder, _o.AsIBvbNpcHpValue()).Value, 
			TSystemVar.IBvbNpcScore => IBvbNpcScore.Pack(builder, _o.AsIBvbNpcScore()).Value, 
			TSystemVar.IBvbPlayerHp => IBvbPlayerHp.Pack(builder, _o.AsIBvbPlayerHp()).Value, 
			TSystemVar.IBvbPlayerHpValue => IBvbPlayerHpValue.Pack(builder, _o.AsIBvbPlayerHpValue()).Value, 
			TSystemVar.IBvbPlayerScore => IBvbPlayerScore.Pack(builder, _o.AsIBvbPlayerScore()).Value, 
			TSystemVar.IBvbRemainEvolveTimeThisTurn => IBvbRemainEvolveTimeThisTurn.Pack(builder, _o.AsIBvbRemainEvolveTimeThisTurn()).Value, 
			TSystemVar.ICommonHostToTargetDistance => ICommonHostToTargetDistance.Pack(builder, _o.AsICommonHostToTargetDistance()).Value, 
			TSystemVar.ICommonHotFixVar => ICommonHotFixVar.Pack(builder, _o.AsICommonHotFixVar()).Value, 
			TSystemVar.IQuestBranchPageId => IQuestBranchPageId.Pack(builder, _o.AsIQuestBranchPageId()).Value, 
			TSystemVar.IBvbCustomSystemVarInt => IBvbCustomSystemVarInt.Pack(builder, _o.AsIBvbCustomSystemVarInt()).Value, 
			TSystemVar.IBvbCustomSystemVarFloat => IBvbCustomSystemVarFloat.Pack(builder, _o.AsIBvbCustomSystemVarFloat()).Value, 
			_ => 0, 
		};
	}
}
