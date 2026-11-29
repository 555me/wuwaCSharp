using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleAirWallType_UnionUnion
{
	public IToggleAirWallType_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleAirWallType_UnionUnion()
	{
		Type = IToggleAirWallType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleAirWallTypeT AsIToggleAirWallType()
	{
		return As<IToggleAirWallTypeT>();
	}

	public static IToggleAirWallType_UnionUnion FromIToggleAirWallType(IToggleAirWallTypeT _itoggleairwalltype)
	{
		return new IToggleAirWallType_UnionUnion
		{
			Type = IToggleAirWallType_Union.IToggleAirWallType,
			Value = _itoggleairwalltype
		};
	}

	public IOpenAirWallT AsIOpenAirWall()
	{
		return As<IOpenAirWallT>();
	}

	public static IToggleAirWallType_UnionUnion FromIOpenAirWall(IOpenAirWallT _iopenairwall)
	{
		return new IToggleAirWallType_UnionUnion
		{
			Type = IToggleAirWallType_Union.IOpenAirWall,
			Value = _iopenairwall
		};
	}

	public ICloseAirWallT AsICloseAirWall()
	{
		return As<ICloseAirWallT>();
	}

	public static IToggleAirWallType_UnionUnion FromICloseAirWall(ICloseAirWallT _icloseairwall)
	{
		return new IToggleAirWallType_UnionUnion
		{
			Type = IToggleAirWallType_Union.ICloseAirWall,
			Value = _icloseairwall
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleAirWallType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleAirWallType_Union.IToggleAirWallType => IToggleAirWallType.Pack(builder, _o.AsIToggleAirWallType()).Value, 
			IToggleAirWallType_Union.IOpenAirWall => IOpenAirWall.Pack(builder, _o.AsIOpenAirWall()).Value, 
			IToggleAirWallType_Union.ICloseAirWall => ICloseAirWall.Pack(builder, _o.AsICloseAirWall()).Value, 
			_ => 0, 
		};
	}
}
