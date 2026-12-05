using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcRideInVehiclePerformType_UnionUnion
{
	public INpcRideInVehiclePerformType_Union Type { get; set; }

	public object Value { get; set; }

	public INpcRideInVehiclePerformType_UnionUnion()
	{
		Type = INpcRideInVehiclePerformType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcRideInVehiclePerformTypeT AsINpcRideInVehiclePerformType()
	{
		return As<INpcRideInVehiclePerformTypeT>();
	}

	public static INpcRideInVehiclePerformType_UnionUnion FromINpcRideInVehiclePerformType(INpcRideInVehiclePerformTypeT _inpcrideinvehicleperformtype)
	{
		return new INpcRideInVehiclePerformType_UnionUnion
		{
			Type = INpcRideInVehiclePerformType_Union.INpcRideInVehiclePerformType,
			Value = _inpcrideinvehicleperformtype
		};
	}

	public INpcRideInGongduolaPerformT AsINpcRideInGongduolaPerform()
	{
		return As<INpcRideInGongduolaPerformT>();
	}

	public static INpcRideInVehiclePerformType_UnionUnion FromINpcRideInGongduolaPerform(INpcRideInGongduolaPerformT _inpcrideingongduolaperform)
	{
		return new INpcRideInVehiclePerformType_UnionUnion
		{
			Type = INpcRideInVehiclePerformType_Union.INpcRideInGongduolaPerform,
			Value = _inpcrideingongduolaperform
		};
	}

	public INpcRideInAutoGongduolaPerformT AsINpcRideInAutoGongduolaPerform()
	{
		return As<INpcRideInAutoGongduolaPerformT>();
	}

	public static INpcRideInVehiclePerformType_UnionUnion FromINpcRideInAutoGongduolaPerform(INpcRideInAutoGongduolaPerformT _inpcrideinautogongduolaperform)
	{
		return new INpcRideInVehiclePerformType_UnionUnion
		{
			Type = INpcRideInVehiclePerformType_Union.INpcRideInAutoGongduolaPerform,
			Value = _inpcrideinautogongduolaperform
		};
	}

	public ICyberpunkShareEmptyVehiclePerformT AsICyberpunkShareEmptyVehiclePerform()
	{
		return As<ICyberpunkShareEmptyVehiclePerformT>();
	}

	public static INpcRideInVehiclePerformType_UnionUnion FromICyberpunkShareEmptyVehiclePerform(ICyberpunkShareEmptyVehiclePerformT _icyberpunkshareemptyvehicleperform)
	{
		return new INpcRideInVehiclePerformType_UnionUnion
		{
			Type = INpcRideInVehiclePerformType_Union.ICyberpunkShareEmptyVehiclePerform,
			Value = _icyberpunkshareemptyvehicleperform
		};
	}

	public IWoodenOxenAndFlowingHorsesPerformT AsIWoodenOxenAndFlowingHorsesPerform()
	{
		return As<IWoodenOxenAndFlowingHorsesPerformT>();
	}

	public static INpcRideInVehiclePerformType_UnionUnion FromIWoodenOxenAndFlowingHorsesPerform(IWoodenOxenAndFlowingHorsesPerformT _iwoodenoxenandflowinghorsesperform)
	{
		return new INpcRideInVehiclePerformType_UnionUnion
		{
			Type = INpcRideInVehiclePerformType_Union.IWoodenOxenAndFlowingHorsesPerform,
			Value = _iwoodenoxenandflowinghorsesperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcRideInVehiclePerformType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcRideInVehiclePerformType_Union.INpcRideInVehiclePerformType => INpcRideInVehiclePerformType.Pack(builder, _o.AsINpcRideInVehiclePerformType()).Value, 
			INpcRideInVehiclePerformType_Union.INpcRideInGongduolaPerform => INpcRideInGongduolaPerform.Pack(builder, _o.AsINpcRideInGongduolaPerform()).Value, 
			INpcRideInVehiclePerformType_Union.INpcRideInAutoGongduolaPerform => INpcRideInAutoGongduolaPerform.Pack(builder, _o.AsINpcRideInAutoGongduolaPerform()).Value, 
			INpcRideInVehiclePerformType_Union.ICyberpunkShareEmptyVehiclePerform => ICyberpunkShareEmptyVehiclePerform.Pack(builder, _o.AsICyberpunkShareEmptyVehiclePerform()).Value, 
			INpcRideInVehiclePerformType_Union.IWoodenOxenAndFlowingHorsesPerform => IWoodenOxenAndFlowingHorsesPerform.Pack(builder, _o.AsIWoodenOxenAndFlowingHorsesPerform()).Value, 
			_ => 0, 
		};
	}
}
