using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleType_UnionUnion
{
	public IExitVehicleType_Union Type { get; set; }

	public object Value { get; set; }

	public IExitVehicleType_UnionUnion()
	{
		Type = IExitVehicleType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExitVehicleTypeT AsIExitVehicleType()
	{
		return As<IExitVehicleTypeT>();
	}

	public static IExitVehicleType_UnionUnion FromIExitVehicleType(IExitVehicleTypeT _iexitvehicletype)
	{
		return new IExitVehicleType_UnionUnion
		{
			Type = IExitVehicleType_Union.IExitVehicleType,
			Value = _iexitvehicletype
		};
	}

	public IExitVehicleLaunchT AsIExitVehicleLaunch()
	{
		return As<IExitVehicleLaunchT>();
	}

	public static IExitVehicleType_UnionUnion FromIExitVehicleLaunch(IExitVehicleLaunchT _iexitvehiclelaunch)
	{
		return new IExitVehicleType_UnionUnion
		{
			Type = IExitVehicleType_Union.IExitVehicleLaunch,
			Value = _iexitvehiclelaunch
		};
	}

	public IExitVehicleStandUpT AsIExitVehicleStandUp()
	{
		return As<IExitVehicleStandUpT>();
	}

	public static IExitVehicleType_UnionUnion FromIExitVehicleStandUp(IExitVehicleStandUpT _iexitvehiclestandup)
	{
		return new IExitVehicleType_UnionUnion
		{
			Type = IExitVehicleType_Union.IExitVehicleStandUp,
			Value = _iexitvehiclestandup
		};
	}

	public IExitVehicleTeleportT AsIExitVehicleTeleport()
	{
		return As<IExitVehicleTeleportT>();
	}

	public static IExitVehicleType_UnionUnion FromIExitVehicleTeleport(IExitVehicleTeleportT _iexitvehicleteleport)
	{
		return new IExitVehicleType_UnionUnion
		{
			Type = IExitVehicleType_Union.IExitVehicleTeleport,
			Value = _iexitvehicleteleport
		};
	}

	public IExitVehicleSeatStandUpT AsIExitVehicleSeatStandUp()
	{
		return As<IExitVehicleSeatStandUpT>();
	}

	public static IExitVehicleType_UnionUnion FromIExitVehicleSeatStandUp(IExitVehicleSeatStandUpT _iexitvehicleseatstandup)
	{
		return new IExitVehicleType_UnionUnion
		{
			Type = IExitVehicleType_Union.IExitVehicleSeatStandUp,
			Value = _iexitvehicleseatstandup
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExitVehicleType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExitVehicleType_Union.IExitVehicleType => IExitVehicleType.Pack(builder, _o.AsIExitVehicleType()).Value, 
			IExitVehicleType_Union.IExitVehicleLaunch => IExitVehicleLaunch.Pack(builder, _o.AsIExitVehicleLaunch()).Value, 
			IExitVehicleType_Union.IExitVehicleStandUp => IExitVehicleStandUp.Pack(builder, _o.AsIExitVehicleStandUp()).Value, 
			IExitVehicleType_Union.IExitVehicleTeleport => IExitVehicleTeleport.Pack(builder, _o.AsIExitVehicleTeleport()).Value, 
			IExitVehicleType_Union.IExitVehicleSeatStandUp => IExitVehicleSeatStandUp.Pack(builder, _o.AsIExitVehicleSeatStandUp()).Value, 
			_ => 0, 
		};
	}
}
