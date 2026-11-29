using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IVehicleCondition_UnionUnion
{
	public IVehicleCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleCondition_UnionUnion()
	{
		Type = IVehicleCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleConditionT AsIVehicleCondition()
	{
		return As<IVehicleConditionT>();
	}

	public static IVehicleCondition_UnionUnion FromIVehicleCondition(IVehicleConditionT _ivehiclecondition)
	{
		return new IVehicleCondition_UnionUnion
		{
			Type = IVehicleCondition_Union.IVehicleCondition,
			Value = _ivehiclecondition
		};
	}

	public ICheckIsUsingVehicleT AsICheckIsUsingVehicle()
	{
		return As<ICheckIsUsingVehicleT>();
	}

	public static IVehicleCondition_UnionUnion FromICheckIsUsingVehicle(ICheckIsUsingVehicleT _icheckisusingvehicle)
	{
		return new IVehicleCondition_UnionUnion
		{
			Type = IVehicleCondition_Union.ICheckIsUsingVehicle,
			Value = _icheckisusingvehicle
		};
	}

	public ICheckIsPlayerUsingVehicleT AsICheckIsPlayerUsingVehicle()
	{
		return As<ICheckIsPlayerUsingVehicleT>();
	}

	public static IVehicleCondition_UnionUnion FromICheckIsPlayerUsingVehicle(ICheckIsPlayerUsingVehicleT _icheckisplayerusingvehicle)
	{
		return new IVehicleCondition_UnionUnion
		{
			Type = IVehicleCondition_Union.ICheckIsPlayerUsingVehicle,
			Value = _icheckisplayerusingvehicle
		};
	}

	public ICheckVehicleSpeedConditionT AsICheckVehicleSpeedCondition()
	{
		return As<ICheckVehicleSpeedConditionT>();
	}

	public static IVehicleCondition_UnionUnion FromICheckVehicleSpeedCondition(ICheckVehicleSpeedConditionT _icheckvehiclespeedcondition)
	{
		return new IVehicleCondition_UnionUnion
		{
			Type = IVehicleCondition_Union.ICheckVehicleSpeedCondition,
			Value = _icheckvehiclespeedcondition
		};
	}

	public ICheckVehicleTriggerAngleConditionT AsICheckVehicleTriggerAngleCondition()
	{
		return As<ICheckVehicleTriggerAngleConditionT>();
	}

	public static IVehicleCondition_UnionUnion FromICheckVehicleTriggerAngleCondition(ICheckVehicleTriggerAngleConditionT _icheckvehicletriggeranglecondition)
	{
		return new IVehicleCondition_UnionUnion
		{
			Type = IVehicleCondition_Union.ICheckVehicleTriggerAngleCondition,
			Value = _icheckvehicletriggeranglecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleCondition_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleCondition_Union.IVehicleCondition => IVehicleCondition.Pack(builder, _o.AsIVehicleCondition()).Value, 
			IVehicleCondition_Union.ICheckIsUsingVehicle => ICheckIsUsingVehicle.Pack(builder, _o.AsICheckIsUsingVehicle()).Value, 
			IVehicleCondition_Union.ICheckIsPlayerUsingVehicle => ICheckIsPlayerUsingVehicle.Pack(builder, _o.AsICheckIsPlayerUsingVehicle()).Value, 
			IVehicleCondition_Union.ICheckVehicleSpeedCondition => ICheckVehicleSpeedCondition.Pack(builder, _o.AsICheckVehicleSpeedCondition()).Value, 
			IVehicleCondition_Union.ICheckVehicleTriggerAngleCondition => ICheckVehicleTriggerAngleCondition.Pack(builder, _o.AsICheckVehicleTriggerAngleCondition()).Value, 
			_ => 0, 
		};
	}
}
