using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEnteringTarget_UnionUnion
{
	public IVehicleEnteringTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleEnteringTarget_UnionUnion()
	{
		Type = IVehicleEnteringTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleEnteringTargetT AsIVehicleEnteringTarget()
	{
		return As<IVehicleEnteringTargetT>();
	}

	public static IVehicleEnteringTarget_UnionUnion FromIVehicleEnteringTarget(IVehicleEnteringTargetT _ivehicleenteringtarget)
	{
		return new IVehicleEnteringTarget_UnionUnion
		{
			Type = IVehicleEnteringTarget_Union.IVehicleEnteringTarget,
			Value = _ivehicleenteringtarget
		};
	}

	public IVehicleEnteringPlayerTargetT AsIVehicleEnteringPlayerTarget()
	{
		return As<IVehicleEnteringPlayerTargetT>();
	}

	public static IVehicleEnteringTarget_UnionUnion FromIVehicleEnteringPlayerTarget(IVehicleEnteringPlayerTargetT _ivehicleenteringplayertarget)
	{
		return new IVehicleEnteringTarget_UnionUnion
		{
			Type = IVehicleEnteringTarget_Union.IVehicleEnteringPlayerTarget,
			Value = _ivehicleenteringplayertarget
		};
	}

	public IVehicleEnteringNpcTargetT AsIVehicleEnteringNpcTarget()
	{
		return As<IVehicleEnteringNpcTargetT>();
	}

	public static IVehicleEnteringTarget_UnionUnion FromIVehicleEnteringNpcTarget(IVehicleEnteringNpcTargetT _ivehicleenteringnpctarget)
	{
		return new IVehicleEnteringTarget_UnionUnion
		{
			Type = IVehicleEnteringTarget_Union.IVehicleEnteringNpcTarget,
			Value = _ivehicleenteringnpctarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleEnteringTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleEnteringTarget_Union.IVehicleEnteringTarget => IVehicleEnteringTarget.Pack(builder, _o.AsIVehicleEnteringTarget()).Value, 
			IVehicleEnteringTarget_Union.IVehicleEnteringPlayerTarget => IVehicleEnteringPlayerTarget.Pack(builder, _o.AsIVehicleEnteringPlayerTarget()).Value, 
			IVehicleEnteringTarget_Union.IVehicleEnteringNpcTarget => IVehicleEnteringNpcTarget.Pack(builder, _o.AsIVehicleEnteringNpcTarget()).Value, 
			_ => 0, 
		};
	}
}
