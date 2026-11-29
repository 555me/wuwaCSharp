using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltMove_UnionUnion
{
	public IConveyorBeltMove_Union Type { get; set; }

	public object Value { get; set; }

	public IConveyorBeltMove_UnionUnion()
	{
		Type = IConveyorBeltMove_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConveyorBeltMoveT AsIConveyorBeltMove()
	{
		return As<IConveyorBeltMoveT>();
	}

	public static IConveyorBeltMove_UnionUnion FromIConveyorBeltMove(IConveyorBeltMoveT _iconveyorbeltmove)
	{
		return new IConveyorBeltMove_UnionUnion
		{
			Type = IConveyorBeltMove_Union.IConveyorBeltMove,
			Value = _iconveyorbeltmove
		};
	}

	public IFixSpeedT AsIFixSpeed()
	{
		return As<IFixSpeedT>();
	}

	public static IConveyorBeltMove_UnionUnion FromIFixSpeed(IFixSpeedT _ifixspeed)
	{
		return new IConveyorBeltMove_UnionUnion
		{
			Type = IConveyorBeltMove_Union.IFixSpeed,
			Value = _ifixspeed
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConveyorBeltMove_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConveyorBeltMove_Union.IConveyorBeltMove => IConveyorBeltMove.Pack(builder, _o.AsIConveyorBeltMove()).Value, 
			IConveyorBeltMove_Union.IFixSpeed => IFixSpeed.Pack(builder, _o.AsIFixSpeed()).Value, 
			_ => 0, 
		};
	}
}
