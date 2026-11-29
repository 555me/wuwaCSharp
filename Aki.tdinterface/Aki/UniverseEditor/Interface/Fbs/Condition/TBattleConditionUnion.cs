using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TBattleConditionUnion
{
	public TBattleCondition Type { get; set; }

	public object Value { get; set; }

	public TBattleConditionUnion()
	{
		Type = TBattleCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBattleTagConditionT AsIBattleTagCondition()
	{
		return As<IBattleTagConditionT>();
	}

	public static TBattleConditionUnion FromIBattleTagCondition(IBattleTagConditionT _ibattletagcondition)
	{
		return new TBattleConditionUnion
		{
			Type = TBattleCondition.IBattleTagCondition,
			Value = _ibattletagcondition
		};
	}

	public ICounterAttackConditionT AsICounterAttackCondition()
	{
		return As<ICounterAttackConditionT>();
	}

	public static TBattleConditionUnion FromICounterAttackCondition(ICounterAttackConditionT _icounterattackcondition)
	{
		return new TBattleConditionUnion
		{
			Type = TBattleCondition.ICounterAttackCondition,
			Value = _icounterattackcondition
		};
	}

	public IPerfectDodgeConditionT AsIPerfectDodgeCondition()
	{
		return As<IPerfectDodgeConditionT>();
	}

	public static TBattleConditionUnion FromIPerfectDodgeCondition(IPerfectDodgeConditionT _iperfectdodgecondition)
	{
		return new TBattleConditionUnion
		{
			Type = TBattleCondition.IPerfectDodgeCondition,
			Value = _iperfectdodgecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBattleConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBattleCondition.IBattleTagCondition => IBattleTagCondition.Pack(builder, _o.AsIBattleTagCondition()).Value, 
			TBattleCondition.ICounterAttackCondition => ICounterAttackCondition.Pack(builder, _o.AsICounterAttackCondition()).Value, 
			TBattleCondition.IPerfectDodgeCondition => IPerfectDodgeCondition.Pack(builder, _o.AsIPerfectDodgeCondition()).Value, 
			_ => 0, 
		};
	}
}
