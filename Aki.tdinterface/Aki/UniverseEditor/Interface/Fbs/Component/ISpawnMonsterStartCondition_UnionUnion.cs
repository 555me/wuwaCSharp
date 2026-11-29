using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterStartCondition_UnionUnion
{
	public ISpawnMonsterStartCondition_Union Type { get; set; }

	public object Value { get; set; }

	public ISpawnMonsterStartCondition_UnionUnion()
	{
		Type = ISpawnMonsterStartCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpawnMonsterStartConditionT AsISpawnMonsterStartCondition()
	{
		return As<ISpawnMonsterStartConditionT>();
	}

	public static ISpawnMonsterStartCondition_UnionUnion FromISpawnMonsterStartCondition(ISpawnMonsterStartConditionT _ispawnmonsterstartcondition)
	{
		return new ISpawnMonsterStartCondition_UnionUnion
		{
			Type = ISpawnMonsterStartCondition_Union.ISpawnMonsterStartCondition,
			Value = _ispawnmonsterstartcondition
		};
	}

	public IImmediateStartConditionT AsIImmediateStartCondition()
	{
		return As<IImmediateStartConditionT>();
	}

	public static ISpawnMonsterStartCondition_UnionUnion FromIImmediateStartCondition(IImmediateStartConditionT _iimmediatestartcondition)
	{
		return new ISpawnMonsterStartCondition_UnionUnion
		{
			Type = ISpawnMonsterStartCondition_Union.IImmediateStartCondition,
			Value = _iimmediatestartcondition
		};
	}

	public ITriggerRangeStartConditionT AsITriggerRangeStartCondition()
	{
		return As<ITriggerRangeStartConditionT>();
	}

	public static ISpawnMonsterStartCondition_UnionUnion FromITriggerRangeStartCondition(ITriggerRangeStartConditionT _itriggerrangestartcondition)
	{
		return new ISpawnMonsterStartCondition_UnionUnion
		{
			Type = ISpawnMonsterStartCondition_Union.ITriggerRangeStartCondition,
			Value = _itriggerrangestartcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpawnMonsterStartCondition_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpawnMonsterStartCondition_Union.ISpawnMonsterStartCondition => ISpawnMonsterStartCondition.Pack(builder, _o.AsISpawnMonsterStartCondition()).Value, 
			ISpawnMonsterStartCondition_Union.IImmediateStartCondition => IImmediateStartCondition.Pack(builder, _o.AsIImmediateStartCondition()).Value, 
			ISpawnMonsterStartCondition_Union.ITriggerRangeStartCondition => ITriggerRangeStartCondition.Pack(builder, _o.AsITriggerRangeStartCondition()).Value, 
			_ => 0, 
		};
	}
}
