using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TVehicleConditionUnion
{
	public TVehicleCondition Type { get; set; }

	public object Value { get; set; }

	public TVehicleConditionUnion()
	{
		Type = TVehicleCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckIsPlayerUsingVehicleT AsICheckIsPlayerUsingVehicle()
	{
		return As<ICheckIsPlayerUsingVehicleT>();
	}

	public static TVehicleConditionUnion FromICheckIsPlayerUsingVehicle(ICheckIsPlayerUsingVehicleT _icheckisplayerusingvehicle)
	{
		return new TVehicleConditionUnion
		{
			Type = TVehicleCondition.ICheckIsPlayerUsingVehicle,
			Value = _icheckisplayerusingvehicle
		};
	}

	public ICheckIsUsingVehicleT AsICheckIsUsingVehicle()
	{
		return As<ICheckIsUsingVehicleT>();
	}

	public static TVehicleConditionUnion FromICheckIsUsingVehicle(ICheckIsUsingVehicleT _icheckisusingvehicle)
	{
		return new TVehicleConditionUnion
		{
			Type = TVehicleCondition.ICheckIsUsingVehicle,
			Value = _icheckisusingvehicle
		};
	}

	public ICheckVehicleSpeedConditionT AsICheckVehicleSpeedCondition()
	{
		return As<ICheckVehicleSpeedConditionT>();
	}

	public static TVehicleConditionUnion FromICheckVehicleSpeedCondition(ICheckVehicleSpeedConditionT _icheckvehiclespeedcondition)
	{
		return new TVehicleConditionUnion
		{
			Type = TVehicleCondition.ICheckVehicleSpeedCondition,
			Value = _icheckvehiclespeedcondition
		};
	}

	public ICheckVehicleTriggerAngleConditionT AsICheckVehicleTriggerAngleCondition()
	{
		return As<ICheckVehicleTriggerAngleConditionT>();
	}

	public static TVehicleConditionUnion FromICheckVehicleTriggerAngleCondition(ICheckVehicleTriggerAngleConditionT _icheckvehicletriggeranglecondition)
	{
		return new TVehicleConditionUnion
		{
			Type = TVehicleCondition.ICheckVehicleTriggerAngleCondition,
			Value = _icheckvehicletriggeranglecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleConditionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleCondition.ICheckIsPlayerUsingVehicle => ICheckIsPlayerUsingVehicle.Pack(builder, _o.AsICheckIsPlayerUsingVehicle()).Value, 
			TVehicleCondition.ICheckIsUsingVehicle => ICheckIsUsingVehicle.Pack(builder, _o.AsICheckIsUsingVehicle()).Value, 
			TVehicleCondition.ICheckVehicleSpeedCondition => ICheckVehicleSpeedCondition.Pack(builder, _o.AsICheckVehicleSpeedCondition()).Value, 
			TVehicleCondition.ICheckVehicleTriggerAngleCondition => ICheckVehicleTriggerAngleCondition.Pack(builder, _o.AsICheckVehicleTriggerAngleCondition()).Value, 
			_ => 0, 
		};
	}
}
