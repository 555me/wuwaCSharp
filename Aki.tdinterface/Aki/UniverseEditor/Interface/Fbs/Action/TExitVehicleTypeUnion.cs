using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TExitVehicleTypeUnion
{
	public TExitVehicleType Type { get; set; }

	public object Value { get; set; }

	public TExitVehicleTypeUnion()
	{
		Type = TExitVehicleType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExitVehicleLaunchT AsIExitVehicleLaunch()
	{
		return As<IExitVehicleLaunchT>();
	}

	public static TExitVehicleTypeUnion FromIExitVehicleLaunch(IExitVehicleLaunchT _iexitvehiclelaunch)
	{
		return new TExitVehicleTypeUnion
		{
			Type = TExitVehicleType.IExitVehicleLaunch,
			Value = _iexitvehiclelaunch
		};
	}

	public IExitVehicleSeatStandUpT AsIExitVehicleSeatStandUp()
	{
		return As<IExitVehicleSeatStandUpT>();
	}

	public static TExitVehicleTypeUnion FromIExitVehicleSeatStandUp(IExitVehicleSeatStandUpT _iexitvehicleseatstandup)
	{
		return new TExitVehicleTypeUnion
		{
			Type = TExitVehicleType.IExitVehicleSeatStandUp,
			Value = _iexitvehicleseatstandup
		};
	}

	public IExitVehicleStandUpT AsIExitVehicleStandUp()
	{
		return As<IExitVehicleStandUpT>();
	}

	public static TExitVehicleTypeUnion FromIExitVehicleStandUp(IExitVehicleStandUpT _iexitvehiclestandup)
	{
		return new TExitVehicleTypeUnion
		{
			Type = TExitVehicleType.IExitVehicleStandUp,
			Value = _iexitvehiclestandup
		};
	}

	public IExitVehicleTeleportT AsIExitVehicleTeleport()
	{
		return As<IExitVehicleTeleportT>();
	}

	public static TExitVehicleTypeUnion FromIExitVehicleTeleport(IExitVehicleTeleportT _iexitvehicleteleport)
	{
		return new TExitVehicleTypeUnion
		{
			Type = TExitVehicleType.IExitVehicleTeleport,
			Value = _iexitvehicleteleport
		};
	}

	public static int Pack(FlatBufferBuilder builder, TExitVehicleTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TExitVehicleType.IExitVehicleLaunch => IExitVehicleLaunch.Pack(builder, _o.AsIExitVehicleLaunch()).Value, 
			TExitVehicleType.IExitVehicleSeatStandUp => IExitVehicleSeatStandUp.Pack(builder, _o.AsIExitVehicleSeatStandUp()).Value, 
			TExitVehicleType.IExitVehicleStandUp => IExitVehicleStandUp.Pack(builder, _o.AsIExitVehicleStandUp()).Value, 
			TExitVehicleType.IExitVehicleTeleport => IExitVehicleTeleport.Pack(builder, _o.AsIExitVehicleTeleport()).Value, 
			_ => 0, 
		};
	}
}
