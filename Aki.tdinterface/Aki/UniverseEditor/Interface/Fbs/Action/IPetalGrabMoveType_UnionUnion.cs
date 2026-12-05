using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPetalGrabMoveType_UnionUnion
{
	public IPetalGrabMoveType_Union Type { get; set; }

	public object Value { get; set; }

	public IPetalGrabMoveType_UnionUnion()
	{
		Type = IPetalGrabMoveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPetalGrabMoveTypeT AsIPetalGrabMoveType()
	{
		return As<IPetalGrabMoveTypeT>();
	}

	public static IPetalGrabMoveType_UnionUnion FromIPetalGrabMoveType(IPetalGrabMoveTypeT _ipetalgrabmovetype)
	{
		return new IPetalGrabMoveType_UnionUnion
		{
			Type = IPetalGrabMoveType_Union.IPetalGrabMoveType,
			Value = _ipetalgrabmovetype
		};
	}

	public IPetalGrabMoveLinearT AsIPetalGrabMoveLinear()
	{
		return As<IPetalGrabMoveLinearT>();
	}

	public static IPetalGrabMoveType_UnionUnion FromIPetalGrabMoveLinear(IPetalGrabMoveLinearT _ipetalgrabmovelinear)
	{
		return new IPetalGrabMoveType_UnionUnion
		{
			Type = IPetalGrabMoveType_Union.IPetalGrabMoveLinear,
			Value = _ipetalgrabmovelinear
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPetalGrabMoveType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPetalGrabMoveType_Union.IPetalGrabMoveType => IPetalGrabMoveType.Pack(builder, _o.AsIPetalGrabMoveType()).Value, 
			IPetalGrabMoveType_Union.IPetalGrabMoveLinear => IPetalGrabMoveLinear.Pack(builder, _o.AsIPetalGrabMoveLinear()).Value, 
			_ => 0, 
		};
	}
}
