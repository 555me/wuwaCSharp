using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiftMoveTypeUnion
{
	public TLiftMoveType Type { get; set; }

	public object Value { get; set; }

	public TLiftMoveTypeUnion()
	{
		Type = TLiftMoveType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiftMoveTypeCircularT AsILiftMoveTypeCircular()
	{
		return As<ILiftMoveTypeCircularT>();
	}

	public static TLiftMoveTypeUnion FromILiftMoveTypeCircular(ILiftMoveTypeCircularT _iliftmovetypecircular)
	{
		return new TLiftMoveTypeUnion
		{
			Type = TLiftMoveType.ILiftMoveTypeCircular,
			Value = _iliftmovetypecircular
		};
	}

	public ILiftMoveTypeCustomSpeedT AsILiftMoveTypeCustomSpeed()
	{
		return As<ILiftMoveTypeCustomSpeedT>();
	}

	public static TLiftMoveTypeUnion FromILiftMoveTypeCustomSpeed(ILiftMoveTypeCustomSpeedT _iliftmovetypecustomspeed)
	{
		return new TLiftMoveTypeUnion
		{
			Type = TLiftMoveType.ILiftMoveTypeCustomSpeed,
			Value = _iliftmovetypecustomspeed
		};
	}

	public ILiftMoveTypeDefaultT AsILiftMoveTypeDefault()
	{
		return As<ILiftMoveTypeDefaultT>();
	}

	public static TLiftMoveTypeUnion FromILiftMoveTypeDefault(ILiftMoveTypeDefaultT _iliftmovetypedefault)
	{
		return new TLiftMoveTypeUnion
		{
			Type = TLiftMoveType.ILiftMoveTypeDefault,
			Value = _iliftmovetypedefault
		};
	}

	public ILiftMoveTypeTeleportT AsILiftMoveTypeTeleport()
	{
		return As<ILiftMoveTypeTeleportT>();
	}

	public static TLiftMoveTypeUnion FromILiftMoveTypeTeleport(ILiftMoveTypeTeleportT _iliftmovetypeteleport)
	{
		return new TLiftMoveTypeUnion
		{
			Type = TLiftMoveType.ILiftMoveTypeTeleport,
			Value = _iliftmovetypeteleport
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiftMoveTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiftMoveType.ILiftMoveTypeCircular => ILiftMoveTypeCircular.Pack(builder, _o.AsILiftMoveTypeCircular()).Value, 
			TLiftMoveType.ILiftMoveTypeCustomSpeed => ILiftMoveTypeCustomSpeed.Pack(builder, _o.AsILiftMoveTypeCustomSpeed()).Value, 
			TLiftMoveType.ILiftMoveTypeDefault => ILiftMoveTypeDefault.Pack(builder, _o.AsILiftMoveTypeDefault()).Value, 
			TLiftMoveType.ILiftMoveTypeTeleport => ILiftMoveTypeTeleport.Pack(builder, _o.AsILiftMoveTypeTeleport()).Value, 
			_ => 0, 
		};
	}
}
