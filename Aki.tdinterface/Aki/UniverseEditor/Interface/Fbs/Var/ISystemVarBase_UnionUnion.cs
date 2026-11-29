using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISystemVarBase_UnionUnion
{
	public ISystemVarBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISystemVarBase_UnionUnion()
	{
		Type = ISystemVarBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISystemVarBaseT AsISystemVarBase()
	{
		return As<ISystemVarBaseT>();
	}

	public static ISystemVarBase_UnionUnion FromISystemVarBase(ISystemVarBaseT _isystemvarbase)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.ISystemVarBase,
			Value = _isystemvarbase
		};
	}

	public IBvbFetchHandCardT AsIBvbFetchHandCard()
	{
		return As<IBvbFetchHandCardT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbFetchHandCard(IBvbFetchHandCardT _ibvbfetchhandcard)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbFetchHandCard,
			Value = _ibvbfetchhandcard
		};
	}

	public IBvbGetBoardCardT AsIBvbGetBoardCard()
	{
		return As<IBvbGetBoardCardT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbGetBoardCard(IBvbGetBoardCardT _ibvbgetboardcard)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbGetBoardCard,
			Value = _ibvbgetboardcard
		};
	}

	public IBvbGetCardPosT AsIBvbGetCardPos()
	{
		return As<IBvbGetCardPosT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbGetCardPos(IBvbGetCardPosT _ibvbgetcardpos)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbGetCardPos,
			Value = _ibvbgetcardpos
		};
	}

	public IBvbGetCardChangeUseT AsIBvbGetCardChangeUse()
	{
		return As<IBvbGetCardChangeUseT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbGetCardChangeUse(IBvbGetCardChangeUseT _ibvbgetcardchangeuse)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbGetCardChangeUse,
			Value = _ibvbgetcardchangeuse
		};
	}

	public IBvbGetCardEvolvedUseT AsIBvbGetCardEvolvedUse()
	{
		return As<IBvbGetCardEvolvedUseT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbGetCardEvolvedUse(IBvbGetCardEvolvedUseT _ibvbgetcardevolveduse)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbGetCardEvolvedUse,
			Value = _ibvbgetcardevolveduse
		};
	}

	public IBvbAdjustPosPreferenceT AsIBvbAdjustPosPreference()
	{
		return As<IBvbAdjustPosPreferenceT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbAdjustPosPreference(IBvbAdjustPosPreferenceT _ibvbadjustpospreference)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbAdjustPosPreference,
			Value = _ibvbadjustpospreference
		};
	}

	public IBvbCurRoundT AsIBvbCurRound()
	{
		return As<IBvbCurRoundT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbCurRound(IBvbCurRoundT _ibvbcurround)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbCurRound,
			Value = _ibvbcurround
		};
	}

	public IBvbRemainEvolveTimeThisTurnT AsIBvbRemainEvolveTimeThisTurn()
	{
		return As<IBvbRemainEvolveTimeThisTurnT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbRemainEvolveTimeThisTurn(IBvbRemainEvolveTimeThisTurnT _ibvbremainevolvetimethisturn)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbRemainEvolveTimeThisTurn,
			Value = _ibvbremainevolvetimethisturn
		};
	}

	public IBvbMaxRoundT AsIBvbMaxRound()
	{
		return As<IBvbMaxRoundT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbMaxRound(IBvbMaxRoundT _ibvbmaxround)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbMaxRound,
			Value = _ibvbmaxround
		};
	}

	public IBvbNpcCardNumT AsIBvbNpcCardNum()
	{
		return As<IBvbNpcCardNumT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcCardNum(IBvbNpcCardNumT _ibvbnpccardnum)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcCardNum,
			Value = _ibvbnpccardnum
		};
	}

	public IBvbNpcCurEnergyT AsIBvbNpcCurEnergy()
	{
		return As<IBvbNpcCurEnergyT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcCurEnergy(IBvbNpcCurEnergyT _ibvbnpccurenergy)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcCurEnergy,
			Value = _ibvbnpccurenergy
		};
	}

	public IBvbNpcScoreT AsIBvbNpcScore()
	{
		return As<IBvbNpcScoreT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcScore(IBvbNpcScoreT _ibvbnpcscore)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcScore,
			Value = _ibvbnpcscore
		};
	}

	public IBvbPlayerScoreT AsIBvbPlayerScore()
	{
		return As<IBvbPlayerScoreT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbPlayerScore(IBvbPlayerScoreT _ibvbplayerscore)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbPlayerScore,
			Value = _ibvbplayerscore
		};
	}

	public IBvbPlayerHpT AsIBvbPlayerHp()
	{
		return As<IBvbPlayerHpT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbPlayerHp(IBvbPlayerHpT _ibvbplayerhp)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbPlayerHp,
			Value = _ibvbplayerhp
		};
	}

	public IBvbNpcHpT AsIBvbNpcHp()
	{
		return As<IBvbNpcHpT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcHp(IBvbNpcHpT _ibvbnpchp)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcHp,
			Value = _ibvbnpchp
		};
	}

	public IBvbPlayerHpValueT AsIBvbPlayerHpValue()
	{
		return As<IBvbPlayerHpValueT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbPlayerHpValue(IBvbPlayerHpValueT _ibvbplayerhpvalue)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbPlayerHpValue,
			Value = _ibvbplayerhpvalue
		};
	}

	public IBvbNpcHpValueT AsIBvbNpcHpValue()
	{
		return As<IBvbNpcHpValueT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcHpValue(IBvbNpcHpValueT _ibvbnpchpvalue)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcHpValue,
			Value = _ibvbnpchpvalue
		};
	}

	public IBvbNpcCurBoardCardCountT AsIBvbNpcCurBoardCardCount()
	{
		return As<IBvbNpcCurBoardCardCountT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbNpcCurBoardCardCount(IBvbNpcCurBoardCardCountT _ibvbnpccurboardcardcount)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbNpcCurBoardCardCount,
			Value = _ibvbnpccurboardcardcount
		};
	}

	public IBvbMaxBoardCardCountT AsIBvbMaxBoardCardCount()
	{
		return As<IBvbMaxBoardCardCountT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbMaxBoardCardCount(IBvbMaxBoardCardCountT _ibvbmaxboardcardcount)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbMaxBoardCardCount,
			Value = _ibvbmaxboardcardcount
		};
	}

	public IBvbDungeonStageT AsIBvbDungeonStage()
	{
		return As<IBvbDungeonStageT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbDungeonStage(IBvbDungeonStageT _ibvbdungeonstage)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbDungeonStage,
			Value = _ibvbdungeonstage
		};
	}

	public IBvbCustomSystemVarIntT AsIBvbCustomSystemVarInt()
	{
		return As<IBvbCustomSystemVarIntT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbCustomSystemVarInt(IBvbCustomSystemVarIntT _ibvbcustomsystemvarint)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbCustomSystemVarInt,
			Value = _ibvbcustomsystemvarint
		};
	}

	public IBvbCustomSystemVarFloatT AsIBvbCustomSystemVarFloat()
	{
		return As<IBvbCustomSystemVarFloatT>();
	}

	public static ISystemVarBase_UnionUnion FromIBvbCustomSystemVarFloat(IBvbCustomSystemVarFloatT _ibvbcustomsystemvarfloat)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IBvbCustomSystemVarFloat,
			Value = _ibvbcustomsystemvarfloat
		};
	}

	public IQuestBranchPageIdT AsIQuestBranchPageId()
	{
		return As<IQuestBranchPageIdT>();
	}

	public static ISystemVarBase_UnionUnion FromIQuestBranchPageId(IQuestBranchPageIdT _iquestbranchpageid)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.IQuestBranchPageId,
			Value = _iquestbranchpageid
		};
	}

	public ICommonHotFixVarT AsICommonHotFixVar()
	{
		return As<ICommonHotFixVarT>();
	}

	public static ISystemVarBase_UnionUnion FromICommonHotFixVar(ICommonHotFixVarT _icommonhotfixvar)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.ICommonHotFixVar,
			Value = _icommonhotfixvar
		};
	}

	public ICommonHostToTargetDistanceT AsICommonHostToTargetDistance()
	{
		return As<ICommonHostToTargetDistanceT>();
	}

	public static ISystemVarBase_UnionUnion FromICommonHostToTargetDistance(ICommonHostToTargetDistanceT _icommonhosttotargetdistance)
	{
		return new ISystemVarBase_UnionUnion
		{
			Type = ISystemVarBase_Union.ICommonHostToTargetDistance,
			Value = _icommonhosttotargetdistance
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISystemVarBase_UnionUnion _o)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISystemVarBase_Union.ISystemVarBase => ISystemVarBase.Pack(builder, _o.AsISystemVarBase()).Value, 
			ISystemVarBase_Union.IBvbFetchHandCard => IBvbFetchHandCard.Pack(builder, _o.AsIBvbFetchHandCard()).Value, 
			ISystemVarBase_Union.IBvbGetBoardCard => IBvbGetBoardCard.Pack(builder, _o.AsIBvbGetBoardCard()).Value, 
			ISystemVarBase_Union.IBvbGetCardPos => IBvbGetCardPos.Pack(builder, _o.AsIBvbGetCardPos()).Value, 
			ISystemVarBase_Union.IBvbGetCardChangeUse => IBvbGetCardChangeUse.Pack(builder, _o.AsIBvbGetCardChangeUse()).Value, 
			ISystemVarBase_Union.IBvbGetCardEvolvedUse => IBvbGetCardEvolvedUse.Pack(builder, _o.AsIBvbGetCardEvolvedUse()).Value, 
			ISystemVarBase_Union.IBvbAdjustPosPreference => IBvbAdjustPosPreference.Pack(builder, _o.AsIBvbAdjustPosPreference()).Value, 
			ISystemVarBase_Union.IBvbCurRound => IBvbCurRound.Pack(builder, _o.AsIBvbCurRound()).Value, 
			ISystemVarBase_Union.IBvbRemainEvolveTimeThisTurn => IBvbRemainEvolveTimeThisTurn.Pack(builder, _o.AsIBvbRemainEvolveTimeThisTurn()).Value, 
			ISystemVarBase_Union.IBvbMaxRound => IBvbMaxRound.Pack(builder, _o.AsIBvbMaxRound()).Value, 
			ISystemVarBase_Union.IBvbNpcCardNum => IBvbNpcCardNum.Pack(builder, _o.AsIBvbNpcCardNum()).Value, 
			ISystemVarBase_Union.IBvbNpcCurEnergy => IBvbNpcCurEnergy.Pack(builder, _o.AsIBvbNpcCurEnergy()).Value, 
			ISystemVarBase_Union.IBvbNpcScore => IBvbNpcScore.Pack(builder, _o.AsIBvbNpcScore()).Value, 
			ISystemVarBase_Union.IBvbPlayerScore => IBvbPlayerScore.Pack(builder, _o.AsIBvbPlayerScore()).Value, 
			ISystemVarBase_Union.IBvbPlayerHp => IBvbPlayerHp.Pack(builder, _o.AsIBvbPlayerHp()).Value, 
			ISystemVarBase_Union.IBvbNpcHp => IBvbNpcHp.Pack(builder, _o.AsIBvbNpcHp()).Value, 
			ISystemVarBase_Union.IBvbPlayerHpValue => IBvbPlayerHpValue.Pack(builder, _o.AsIBvbPlayerHpValue()).Value, 
			ISystemVarBase_Union.IBvbNpcHpValue => IBvbNpcHpValue.Pack(builder, _o.AsIBvbNpcHpValue()).Value, 
			ISystemVarBase_Union.IBvbNpcCurBoardCardCount => IBvbNpcCurBoardCardCount.Pack(builder, _o.AsIBvbNpcCurBoardCardCount()).Value, 
			ISystemVarBase_Union.IBvbMaxBoardCardCount => IBvbMaxBoardCardCount.Pack(builder, _o.AsIBvbMaxBoardCardCount()).Value, 
			ISystemVarBase_Union.IBvbDungeonStage => IBvbDungeonStage.Pack(builder, _o.AsIBvbDungeonStage()).Value, 
			ISystemVarBase_Union.IBvbCustomSystemVarInt => IBvbCustomSystemVarInt.Pack(builder, _o.AsIBvbCustomSystemVarInt()).Value, 
			ISystemVarBase_Union.IBvbCustomSystemVarFloat => IBvbCustomSystemVarFloat.Pack(builder, _o.AsIBvbCustomSystemVarFloat()).Value, 
			ISystemVarBase_Union.IQuestBranchPageId => IQuestBranchPageId.Pack(builder, _o.AsIQuestBranchPageId()).Value, 
			ISystemVarBase_Union.ICommonHotFixVar => ICommonHotFixVar.Pack(builder, _o.AsICommonHotFixVar()).Value, 
			ISystemVarBase_Union.ICommonHostToTargetDistance => ICommonHostToTargetDistance.Pack(builder, _o.AsICommonHostToTargetDistance()).Value, 
			_ => 0, 
		};
	}
}
