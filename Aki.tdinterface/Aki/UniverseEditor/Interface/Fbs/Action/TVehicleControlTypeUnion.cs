using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVehicleControlTypeUnion
{
	public TVehicleControlType Type { get; set; }

	public object Value { get; set; }

	public TVehicleControlTypeUnion()
	{
		Type = TVehicleControlType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleEnterPathMoveT AsIVehicleEnterPathMove()
	{
		return As<IVehicleEnterPathMoveT>();
	}

	public static TVehicleControlTypeUnion FromIVehicleEnterPathMove(IVehicleEnterPathMoveT _ivehicleenterpathmove)
	{
		return new TVehicleControlTypeUnion
		{
			Type = TVehicleControlType.IVehicleEnterPathMove,
			Value = _ivehicleenterpathmove
		};
	}

	public IVehicleExitPathMoveT AsIVehicleExitPathMove()
	{
		return As<IVehicleExitPathMoveT>();
	}

	public static TVehicleControlTypeUnion FromIVehicleExitPathMove(IVehicleExitPathMoveT _ivehicleexitpathmove)
	{
		return new TVehicleControlTypeUnion
		{
			Type = TVehicleControlType.IVehicleExitPathMove,
			Value = _ivehicleexitpathmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleControlTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleControlType.IVehicleEnterPathMove => IVehicleEnterPathMove.Pack(builder, _o.AsIVehicleEnterPathMove()).Value, 
			TVehicleControlType.IVehicleExitPathMove => IVehicleExitPathMove.Pack(builder, _o.AsIVehicleExitPathMove()).Value, 
			_ => 0, 
		};
	}
}
