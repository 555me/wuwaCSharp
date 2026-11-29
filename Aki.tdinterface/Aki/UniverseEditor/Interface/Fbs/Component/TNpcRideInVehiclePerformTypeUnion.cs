using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNpcRideInVehiclePerformTypeUnion
{
	public TNpcRideInVehiclePerformType Type { get; set; }

	public object Value { get; set; }

	public TNpcRideInVehiclePerformTypeUnion()
	{
		Type = TNpcRideInVehiclePerformType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICyberpunkShareEmptyVehiclePerformT AsICyberpunkShareEmptyVehiclePerform()
	{
		return As<ICyberpunkShareEmptyVehiclePerformT>();
	}

	public static TNpcRideInVehiclePerformTypeUnion FromICyberpunkShareEmptyVehiclePerform(ICyberpunkShareEmptyVehiclePerformT _icyberpunkshareemptyvehicleperform)
	{
		return new TNpcRideInVehiclePerformTypeUnion
		{
			Type = TNpcRideInVehiclePerformType.ICyberpunkShareEmptyVehiclePerform,
			Value = _icyberpunkshareemptyvehicleperform
		};
	}

	public INpcRideInAutoGongduolaPerformT AsINpcRideInAutoGongduolaPerform()
	{
		return As<INpcRideInAutoGongduolaPerformT>();
	}

	public static TNpcRideInVehiclePerformTypeUnion FromINpcRideInAutoGongduolaPerform(INpcRideInAutoGongduolaPerformT _inpcrideinautogongduolaperform)
	{
		return new TNpcRideInVehiclePerformTypeUnion
		{
			Type = TNpcRideInVehiclePerformType.INpcRideInAutoGongduolaPerform,
			Value = _inpcrideinautogongduolaperform
		};
	}

	public INpcRideInGongduolaPerformT AsINpcRideInGongduolaPerform()
	{
		return As<INpcRideInGongduolaPerformT>();
	}

	public static TNpcRideInVehiclePerformTypeUnion FromINpcRideInGongduolaPerform(INpcRideInGongduolaPerformT _inpcrideingongduolaperform)
	{
		return new TNpcRideInVehiclePerformTypeUnion
		{
			Type = TNpcRideInVehiclePerformType.INpcRideInGongduolaPerform,
			Value = _inpcrideingongduolaperform
		};
	}

	public IWoodenOxenAndFlowingHorsesPerformT AsIWoodenOxenAndFlowingHorsesPerform()
	{
		return As<IWoodenOxenAndFlowingHorsesPerformT>();
	}

	public static TNpcRideInVehiclePerformTypeUnion FromIWoodenOxenAndFlowingHorsesPerform(IWoodenOxenAndFlowingHorsesPerformT _iwoodenoxenandflowinghorsesperform)
	{
		return new TNpcRideInVehiclePerformTypeUnion
		{
			Type = TNpcRideInVehiclePerformType.IWoodenOxenAndFlowingHorsesPerform,
			Value = _iwoodenoxenandflowinghorsesperform
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcRideInVehiclePerformTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcRideInVehiclePerformType.ICyberpunkShareEmptyVehiclePerform => ICyberpunkShareEmptyVehiclePerform.Pack(builder, _o.AsICyberpunkShareEmptyVehiclePerform()).Value, 
			TNpcRideInVehiclePerformType.INpcRideInAutoGongduolaPerform => INpcRideInAutoGongduolaPerform.Pack(builder, _o.AsINpcRideInAutoGongduolaPerform()).Value, 
			TNpcRideInVehiclePerformType.INpcRideInGongduolaPerform => INpcRideInGongduolaPerform.Pack(builder, _o.AsINpcRideInGongduolaPerform()).Value, 
			TNpcRideInVehiclePerformType.IWoodenOxenAndFlowingHorsesPerform => IWoodenOxenAndFlowingHorsesPerform.Pack(builder, _o.AsIWoodenOxenAndFlowingHorsesPerform()).Value, 
			_ => 0, 
		};
	}
}
