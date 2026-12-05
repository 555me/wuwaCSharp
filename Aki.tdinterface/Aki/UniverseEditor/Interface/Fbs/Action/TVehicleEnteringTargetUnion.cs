using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVehicleEnteringTargetUnion
{
	public TVehicleEnteringTarget Type { get; set; }

	public object Value { get; set; }

	public TVehicleEnteringTargetUnion()
	{
		Type = TVehicleEnteringTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleEnteringNpcTargetT AsIVehicleEnteringNpcTarget()
	{
		return As<IVehicleEnteringNpcTargetT>();
	}

	public static TVehicleEnteringTargetUnion FromIVehicleEnteringNpcTarget(IVehicleEnteringNpcTargetT _ivehicleenteringnpctarget)
	{
		return new TVehicleEnteringTargetUnion
		{
			Type = TVehicleEnteringTarget.IVehicleEnteringNpcTarget,
			Value = _ivehicleenteringnpctarget
		};
	}

	public IVehicleEnteringPlayerTargetT AsIVehicleEnteringPlayerTarget()
	{
		return As<IVehicleEnteringPlayerTargetT>();
	}

	public static TVehicleEnteringTargetUnion FromIVehicleEnteringPlayerTarget(IVehicleEnteringPlayerTargetT _ivehicleenteringplayertarget)
	{
		return new TVehicleEnteringTargetUnion
		{
			Type = TVehicleEnteringTarget.IVehicleEnteringPlayerTarget,
			Value = _ivehicleenteringplayertarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleEnteringTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleEnteringTarget.IVehicleEnteringNpcTarget => IVehicleEnteringNpcTarget.Pack(builder, _o.AsIVehicleEnteringNpcTarget()).Value, 
			TVehicleEnteringTarget.IVehicleEnteringPlayerTarget => IVehicleEnteringPlayerTarget.Pack(builder, _o.AsIVehicleEnteringPlayerTarget()).Value, 
			_ => 0, 
		};
	}
}
