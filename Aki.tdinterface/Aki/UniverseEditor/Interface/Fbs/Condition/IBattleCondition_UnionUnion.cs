using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IBattleCondition_UnionUnion
{
	public IBattleCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IBattleCondition_UnionUnion()
	{
		Type = IBattleCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBattleConditionT AsIBattleCondition()
	{
		return As<IBattleConditionT>();
	}

	public static IBattleCondition_UnionUnion FromIBattleCondition(IBattleConditionT _ibattlecondition)
	{
		return new IBattleCondition_UnionUnion
		{
			Type = IBattleCondition_Union.IBattleCondition,
			Value = _ibattlecondition
		};
	}

	public IBattleTagConditionT AsIBattleTagCondition()
	{
		return As<IBattleTagConditionT>();
	}

	public static IBattleCondition_UnionUnion FromIBattleTagCondition(IBattleTagConditionT _ibattletagcondition)
	{
		return new IBattleCondition_UnionUnion
		{
			Type = IBattleCondition_Union.IBattleTagCondition,
			Value = _ibattletagcondition
		};
	}

	public IPerfectDodgeConditionT AsIPerfectDodgeCondition()
	{
		return As<IPerfectDodgeConditionT>();
	}

	public static IBattleCondition_UnionUnion FromIPerfectDodgeCondition(IPerfectDodgeConditionT _iperfectdodgecondition)
	{
		return new IBattleCondition_UnionUnion
		{
			Type = IBattleCondition_Union.IPerfectDodgeCondition,
			Value = _iperfectdodgecondition
		};
	}

	public ICounterAttackConditionT AsICounterAttackCondition()
	{
		return As<ICounterAttackConditionT>();
	}

	public static IBattleCondition_UnionUnion FromICounterAttackCondition(ICounterAttackConditionT _icounterattackcondition)
	{
		return new IBattleCondition_UnionUnion
		{
			Type = IBattleCondition_Union.ICounterAttackCondition,
			Value = _icounterattackcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBattleCondition_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBattleCondition_Union.IBattleCondition => IBattleCondition.Pack(builder, _o.AsIBattleCondition()).Value, 
			IBattleCondition_Union.IBattleTagCondition => IBattleTagCondition.Pack(builder, _o.AsIBattleTagCondition()).Value, 
			IBattleCondition_Union.IPerfectDodgeCondition => IPerfectDodgeCondition.Pack(builder, _o.AsIPerfectDodgeCondition()).Value, 
			IBattleCondition_Union.ICounterAttackCondition => ICounterAttackCondition.Pack(builder, _o.AsICounterAttackCondition()).Value, 
			_ => 0, 
		};
	}
}
