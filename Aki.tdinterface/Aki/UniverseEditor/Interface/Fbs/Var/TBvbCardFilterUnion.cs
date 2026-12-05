using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TBvbCardFilterUnion
{
	public TBvbCardFilter Type { get; set; }

	public object Value { get; set; }

	public TBvbCardFilterUnion()
	{
		Type = TBvbCardFilter.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbCardFilterCheckHasBattleFactorT AsIBvbCardFilterCheckHasBattleFactor()
	{
		return As<IBvbCardFilterCheckHasBattleFactorT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCheckHasBattleFactor(IBvbCardFilterCheckHasBattleFactorT _ibvbcardfiltercheckhasbattlefactor)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCheckHasBattleFactor,
			Value = _ibvbcardfiltercheckhasbattlefactor
		};
	}

	public IBvbCardFilterCheckHasOptimalFactorT AsIBvbCardFilterCheckHasOptimalFactor()
	{
		return As<IBvbCardFilterCheckHasOptimalFactorT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCheckHasOptimalFactor(IBvbCardFilterCheckHasOptimalFactorT _ibvbcardfiltercheckhasoptimalfactor)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCheckHasOptimalFactor,
			Value = _ibvbcardfiltercheckhasoptimalfactor
		};
	}

	public IBvbCardFilterCheckIsCapableToEvolveT AsIBvbCardFilterCheckIsCapableToEvolve()
	{
		return As<IBvbCardFilterCheckIsCapableToEvolveT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCheckIsCapableToEvolve(IBvbCardFilterCheckIsCapableToEvolveT _ibvbcardfiltercheckiscapabletoevolve)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCheckIsCapableToEvolve,
			Value = _ibvbcardfiltercheckiscapabletoevolve
		};
	}

	public IBvbCardFilterCheckIsCoreT AsIBvbCardFilterCheckIsCore()
	{
		return As<IBvbCardFilterCheckIsCoreT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCheckIsCore(IBvbCardFilterCheckIsCoreT _ibvbcardfiltercheckiscore)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCheckIsCore,
			Value = _ibvbcardfiltercheckiscore
		};
	}

	public IBvbCardFilterCompareActiveSkillTagT AsIBvbCardFilterCompareActiveSkillTag()
	{
		return As<IBvbCardFilterCompareActiveSkillTagT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCompareActiveSkillTag(IBvbCardFilterCompareActiveSkillTagT _ibvbcardfiltercompareactiveskilltag)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCompareActiveSkillTag,
			Value = _ibvbcardfiltercompareactiveskilltag
		};
	}

	public IBvbCardFilterCompareCardTypeT AsIBvbCardFilterCompareCardType()
	{
		return As<IBvbCardFilterCompareCardTypeT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCompareCardType(IBvbCardFilterCompareCardTypeT _ibvbcardfiltercomparecardtype)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCompareCardType,
			Value = _ibvbcardfiltercomparecardtype
		};
	}

	public IBvbCardFilterCompareCostT AsIBvbCardFilterCompareCost()
	{
		return As<IBvbCardFilterCompareCostT>();
	}

	public static TBvbCardFilterUnion FromIBvbCardFilterCompareCost(IBvbCardFilterCompareCostT _ibvbcardfiltercomparecost)
	{
		return new TBvbCardFilterUnion
		{
			Type = TBvbCardFilter.IBvbCardFilterCompareCost,
			Value = _ibvbcardfiltercomparecost
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBvbCardFilterUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBvbCardFilter.IBvbCardFilterCheckHasBattleFactor => IBvbCardFilterCheckHasBattleFactor.Pack(builder, _o.AsIBvbCardFilterCheckHasBattleFactor()).Value, 
			TBvbCardFilter.IBvbCardFilterCheckHasOptimalFactor => IBvbCardFilterCheckHasOptimalFactor.Pack(builder, _o.AsIBvbCardFilterCheckHasOptimalFactor()).Value, 
			TBvbCardFilter.IBvbCardFilterCheckIsCapableToEvolve => IBvbCardFilterCheckIsCapableToEvolve.Pack(builder, _o.AsIBvbCardFilterCheckIsCapableToEvolve()).Value, 
			TBvbCardFilter.IBvbCardFilterCheckIsCore => IBvbCardFilterCheckIsCore.Pack(builder, _o.AsIBvbCardFilterCheckIsCore()).Value, 
			TBvbCardFilter.IBvbCardFilterCompareActiveSkillTag => IBvbCardFilterCompareActiveSkillTag.Pack(builder, _o.AsIBvbCardFilterCompareActiveSkillTag()).Value, 
			TBvbCardFilter.IBvbCardFilterCompareCardType => IBvbCardFilterCompareCardType.Pack(builder, _o.AsIBvbCardFilterCompareCardType()).Value, 
			TBvbCardFilter.IBvbCardFilterCompareCost => IBvbCardFilterCompareCost.Pack(builder, _o.AsIBvbCardFilterCompareCost()).Value, 
			_ => 0, 
		};
	}
}
