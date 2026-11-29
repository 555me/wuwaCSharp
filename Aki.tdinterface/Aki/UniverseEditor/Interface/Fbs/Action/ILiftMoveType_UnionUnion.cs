using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiftMoveType_UnionUnion
{
	public ILiftMoveType_Union Type { get; set; }

	public object Value { get; set; }

	public ILiftMoveType_UnionUnion()
	{
		Type = ILiftMoveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiftMoveTypeT AsILiftMoveType()
	{
		return As<ILiftMoveTypeT>();
	}

	public static ILiftMoveType_UnionUnion FromILiftMoveType(ILiftMoveTypeT _iliftmovetype)
	{
		return new ILiftMoveType_UnionUnion
		{
			Type = ILiftMoveType_Union.ILiftMoveType,
			Value = _iliftmovetype
		};
	}

	public ILiftMoveTypeDefaultT AsILiftMoveTypeDefault()
	{
		return As<ILiftMoveTypeDefaultT>();
	}

	public static ILiftMoveType_UnionUnion FromILiftMoveTypeDefault(ILiftMoveTypeDefaultT _iliftmovetypedefault)
	{
		return new ILiftMoveType_UnionUnion
		{
			Type = ILiftMoveType_Union.ILiftMoveTypeDefault,
			Value = _iliftmovetypedefault
		};
	}

	public ILiftMoveTypeTeleportT AsILiftMoveTypeTeleport()
	{
		return As<ILiftMoveTypeTeleportT>();
	}

	public static ILiftMoveType_UnionUnion FromILiftMoveTypeTeleport(ILiftMoveTypeTeleportT _iliftmovetypeteleport)
	{
		return new ILiftMoveType_UnionUnion
		{
			Type = ILiftMoveType_Union.ILiftMoveTypeTeleport,
			Value = _iliftmovetypeteleport
		};
	}

	public ILiftMoveTypeCustomSpeedT AsILiftMoveTypeCustomSpeed()
	{
		return As<ILiftMoveTypeCustomSpeedT>();
	}

	public static ILiftMoveType_UnionUnion FromILiftMoveTypeCustomSpeed(ILiftMoveTypeCustomSpeedT _iliftmovetypecustomspeed)
	{
		return new ILiftMoveType_UnionUnion
		{
			Type = ILiftMoveType_Union.ILiftMoveTypeCustomSpeed,
			Value = _iliftmovetypecustomspeed
		};
	}

	public ILiftMoveTypeCircularT AsILiftMoveTypeCircular()
	{
		return As<ILiftMoveTypeCircularT>();
	}

	public static ILiftMoveType_UnionUnion FromILiftMoveTypeCircular(ILiftMoveTypeCircularT _iliftmovetypecircular)
	{
		return new ILiftMoveType_UnionUnion
		{
			Type = ILiftMoveType_Union.ILiftMoveTypeCircular,
			Value = _iliftmovetypecircular
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiftMoveType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiftMoveType_Union.ILiftMoveType => ILiftMoveType.Pack(builder, _o.AsILiftMoveType()).Value, 
			ILiftMoveType_Union.ILiftMoveTypeDefault => ILiftMoveTypeDefault.Pack(builder, _o.AsILiftMoveTypeDefault()).Value, 
			ILiftMoveType_Union.ILiftMoveTypeTeleport => ILiftMoveTypeTeleport.Pack(builder, _o.AsILiftMoveTypeTeleport()).Value, 
			ILiftMoveType_Union.ILiftMoveTypeCustomSpeed => ILiftMoveTypeCustomSpeed.Pack(builder, _o.AsILiftMoveTypeCustomSpeed()).Value, 
			ILiftMoveType_Union.ILiftMoveTypeCircular => ILiftMoveTypeCircular.Pack(builder, _o.AsILiftMoveTypeCircular()).Value, 
			_ => 0, 
		};
	}
}
