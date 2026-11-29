using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TSpawnMonsterStartConditionUnion
{
	public TSpawnMonsterStartCondition Type { get; set; }

	public object Value { get; set; }

	public TSpawnMonsterStartConditionUnion()
	{
		Type = TSpawnMonsterStartCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IImmediateStartConditionT AsIImmediateStartCondition()
	{
		return As<IImmediateStartConditionT>();
	}

	public static TSpawnMonsterStartConditionUnion FromIImmediateStartCondition(IImmediateStartConditionT _iimmediatestartcondition)
	{
		return new TSpawnMonsterStartConditionUnion
		{
			Type = TSpawnMonsterStartCondition.IImmediateStartCondition,
			Value = _iimmediatestartcondition
		};
	}

	public ITriggerRangeStartConditionT AsITriggerRangeStartCondition()
	{
		return As<ITriggerRangeStartConditionT>();
	}

	public static TSpawnMonsterStartConditionUnion FromITriggerRangeStartCondition(ITriggerRangeStartConditionT _itriggerrangestartcondition)
	{
		return new TSpawnMonsterStartConditionUnion
		{
			Type = TSpawnMonsterStartCondition.ITriggerRangeStartCondition,
			Value = _itriggerrangestartcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSpawnMonsterStartConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSpawnMonsterStartCondition.IImmediateStartCondition => IImmediateStartCondition.Pack(builder, _o.AsIImmediateStartCondition()).Value, 
			TSpawnMonsterStartCondition.ITriggerRangeStartCondition => ITriggerRangeStartCondition.Pack(builder, _o.AsITriggerRangeStartCondition()).Value, 
			_ => 0, 
		};
	}
}
