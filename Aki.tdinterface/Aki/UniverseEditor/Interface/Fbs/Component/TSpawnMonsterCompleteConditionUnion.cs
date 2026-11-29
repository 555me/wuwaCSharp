using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSpawnMonsterCompleteConditionUnion
{
	public TSpawnMonsterCompleteCondition Type { get; set; }

	public object Value { get; set; }

	public TSpawnMonsterCompleteConditionUnion()
	{
		Type = TSpawnMonsterCompleteCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAllKillConditionT AsIAllKillCondition()
	{
		return As<IAllKillConditionT>();
	}

	public static TSpawnMonsterCompleteConditionUnion FromIAllKillCondition(IAllKillConditionT _iallkillcondition)
	{
		return new TSpawnMonsterCompleteConditionUnion
		{
			Type = TSpawnMonsterCompleteCondition.IAllKillCondition,
			Value = _iallkillcondition
		};
	}

	public IDurationConditionT AsIDurationCondition()
	{
		return As<IDurationConditionT>();
	}

	public static TSpawnMonsterCompleteConditionUnion FromIDurationCondition(IDurationConditionT _idurationcondition)
	{
		return new TSpawnMonsterCompleteConditionUnion
		{
			Type = TSpawnMonsterCompleteCondition.IDurationCondition,
			Value = _idurationcondition
		};
	}

	public IQuantityRefillConditionT AsIQuantityRefillCondition()
	{
		return As<IQuantityRefillConditionT>();
	}

	public static TSpawnMonsterCompleteConditionUnion FromIQuantityRefillCondition(IQuantityRefillConditionT _iquantityrefillcondition)
	{
		return new TSpawnMonsterCompleteConditionUnion
		{
			Type = TSpawnMonsterCompleteCondition.IQuantityRefillCondition,
			Value = _iquantityrefillcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSpawnMonsterCompleteConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSpawnMonsterCompleteCondition.IAllKillCondition => IAllKillCondition.Pack(builder, _o.AsIAllKillCondition()).Value, 
			TSpawnMonsterCompleteCondition.IDurationCondition => IDurationCondition.Pack(builder, _o.AsIDurationCondition()).Value, 
			TSpawnMonsterCompleteCondition.IQuantityRefillCondition => IQuantityRefillCondition.Pack(builder, _o.AsIQuantityRefillCondition()).Value, 
			_ => 0, 
		};
	}
}
