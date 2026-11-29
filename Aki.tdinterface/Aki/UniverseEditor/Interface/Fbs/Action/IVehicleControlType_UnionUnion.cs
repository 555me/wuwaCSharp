using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleControlType_UnionUnion
{
	public IVehicleControlType_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleControlType_UnionUnion()
	{
		Type = IVehicleControlType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleControlTypeT AsIVehicleControlType()
	{
		return As<IVehicleControlTypeT>();
	}

	public static IVehicleControlType_UnionUnion FromIVehicleControlType(IVehicleControlTypeT _ivehiclecontroltype)
	{
		return new IVehicleControlType_UnionUnion
		{
			Type = IVehicleControlType_Union.IVehicleControlType,
			Value = _ivehiclecontroltype
		};
	}

	public IVehicleEnterPathMoveT AsIVehicleEnterPathMove()
	{
		return As<IVehicleEnterPathMoveT>();
	}

	public static IVehicleControlType_UnionUnion FromIVehicleEnterPathMove(IVehicleEnterPathMoveT _ivehicleenterpathmove)
	{
		return new IVehicleControlType_UnionUnion
		{
			Type = IVehicleControlType_Union.IVehicleEnterPathMove,
			Value = _ivehicleenterpathmove
		};
	}

	public IVehicleExitPathMoveT AsIVehicleExitPathMove()
	{
		return As<IVehicleExitPathMoveT>();
	}

	public static IVehicleControlType_UnionUnion FromIVehicleExitPathMove(IVehicleExitPathMoveT _ivehicleexitpathmove)
	{
		return new IVehicleControlType_UnionUnion
		{
			Type = IVehicleControlType_Union.IVehicleExitPathMove,
			Value = _ivehicleexitpathmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleControlType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleControlType_Union.IVehicleControlType => IVehicleControlType.Pack(builder, _o.AsIVehicleControlType()).Value, 
			IVehicleControlType_Union.IVehicleEnterPathMove => IVehicleEnterPathMove.Pack(builder, _o.AsIVehicleEnterPathMove()).Value, 
			IVehicleControlType_Union.IVehicleExitPathMove => IVehicleExitPathMove.Pack(builder, _o.AsIVehicleExitPathMove()).Value, 
			_ => 0, 
		};
	}
}
