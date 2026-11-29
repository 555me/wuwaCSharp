using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCardFilterBase_UnionUnion
{
	public IBvbCardFilterBase_Union Type { get; set; }

	public object Value { get; set; }

	public IBvbCardFilterBase_UnionUnion()
	{
		Type = IBvbCardFilterBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbCardFilterBaseT AsIBvbCardFilterBase()
	{
		return As<IBvbCardFilterBaseT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterBase(IBvbCardFilterBaseT _ibvbcardfilterbase)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterBase,
			Value = _ibvbcardfilterbase
		};
	}

	public IBvbCardFilterCompareCostT AsIBvbCardFilterCompareCost()
	{
		return As<IBvbCardFilterCompareCostT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCompareCost(IBvbCardFilterCompareCostT _ibvbcardfiltercomparecost)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCompareCost,
			Value = _ibvbcardfiltercomparecost
		};
	}

	public IBvbCardFilterCompareCardTypeT AsIBvbCardFilterCompareCardType()
	{
		return As<IBvbCardFilterCompareCardTypeT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCompareCardType(IBvbCardFilterCompareCardTypeT _ibvbcardfiltercomparecardtype)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCompareCardType,
			Value = _ibvbcardfiltercomparecardtype
		};
	}

	public IBvbCardFilterCheckIsCoreT AsIBvbCardFilterCheckIsCore()
	{
		return As<IBvbCardFilterCheckIsCoreT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCheckIsCore(IBvbCardFilterCheckIsCoreT _ibvbcardfiltercheckiscore)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCore,
			Value = _ibvbcardfiltercheckiscore
		};
	}

	public IBvbCardFilterCompareActiveSkillTagT AsIBvbCardFilterCompareActiveSkillTag()
	{
		return As<IBvbCardFilterCompareActiveSkillTagT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCompareActiveSkillTag(IBvbCardFilterCompareActiveSkillTagT _ibvbcardfiltercompareactiveskilltag)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCompareActiveSkillTag,
			Value = _ibvbcardfiltercompareactiveskilltag
		};
	}

	public IBvbCardFilterCheckHasBattleFactorT AsIBvbCardFilterCheckHasBattleFactor()
	{
		return As<IBvbCardFilterCheckHasBattleFactorT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCheckHasBattleFactor(IBvbCardFilterCheckHasBattleFactorT _ibvbcardfiltercheckhasbattlefactor)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCheckHasBattleFactor,
			Value = _ibvbcardfiltercheckhasbattlefactor
		};
	}

	public IBvbCardFilterCheckHasOptimalFactorT AsIBvbCardFilterCheckHasOptimalFactor()
	{
		return As<IBvbCardFilterCheckHasOptimalFactorT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCheckHasOptimalFactor(IBvbCardFilterCheckHasOptimalFactorT _ibvbcardfiltercheckhasoptimalfactor)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCheckHasOptimalFactor,
			Value = _ibvbcardfiltercheckhasoptimalfactor
		};
	}

	public IBvbCardFilterCheckIsCapableToEvolveT AsIBvbCardFilterCheckIsCapableToEvolve()
	{
		return As<IBvbCardFilterCheckIsCapableToEvolveT>();
	}

	public static IBvbCardFilterBase_UnionUnion FromIBvbCardFilterCheckIsCapableToEvolve(IBvbCardFilterCheckIsCapableToEvolveT _ibvbcardfiltercheckiscapabletoevolve)
	{
		return new IBvbCardFilterBase_UnionUnion
		{
			Type = IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCapableToEvolve,
			Value = _ibvbcardfiltercheckiscapabletoevolve
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBvbCardFilterBase_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBvbCardFilterBase_Union.IBvbCardFilterBase => IBvbCardFilterBase.Pack(builder, _o.AsIBvbCardFilterBase()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareCost => IBvbCardFilterCompareCost.Pack(builder, _o.AsIBvbCardFilterCompareCost()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareCardType => IBvbCardFilterCompareCardType.Pack(builder, _o.AsIBvbCardFilterCompareCardType()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCore => IBvbCardFilterCheckIsCore.Pack(builder, _o.AsIBvbCardFilterCheckIsCore()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareActiveSkillTag => IBvbCardFilterCompareActiveSkillTag.Pack(builder, _o.AsIBvbCardFilterCompareActiveSkillTag()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckHasBattleFactor => IBvbCardFilterCheckHasBattleFactor.Pack(builder, _o.AsIBvbCardFilterCheckHasBattleFactor()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckHasOptimalFactor => IBvbCardFilterCheckHasOptimalFactor.Pack(builder, _o.AsIBvbCardFilterCheckHasOptimalFactor()).Value, 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCapableToEvolve => IBvbCardFilterCheckIsCapableToEvolve.Pack(builder, _o.AsIBvbCardFilterCheckIsCapableToEvolve()).Value, 
			_ => 0, 
		};
	}
}
