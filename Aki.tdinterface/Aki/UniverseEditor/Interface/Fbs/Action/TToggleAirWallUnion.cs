using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TToggleAirWallUnion
{
	public TToggleAirWall Type { get; set; }

	public object Value { get; set; }

	public TToggleAirWallUnion()
	{
		Type = TToggleAirWall.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICloseAirWallT AsICloseAirWall()
	{
		return As<ICloseAirWallT>();
	}

	public static TToggleAirWallUnion FromICloseAirWall(ICloseAirWallT _icloseairwall)
	{
		return new TToggleAirWallUnion
		{
			Type = TToggleAirWall.ICloseAirWall,
			Value = _icloseairwall
		};
	}

	public IOpenAirWallT AsIOpenAirWall()
	{
		return As<IOpenAirWallT>();
	}

	public static TToggleAirWallUnion FromIOpenAirWall(IOpenAirWallT _iopenairwall)
	{
		return new TToggleAirWallUnion
		{
			Type = TToggleAirWall.IOpenAirWall,
			Value = _iopenairwall
		};
	}

	public static int Pack(FlatBufferBuilder builder, TToggleAirWallUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TToggleAirWall.ICloseAirWall => ICloseAirWall.Pack(builder, _o.AsICloseAirWall()).Value, 
			TToggleAirWall.IOpenAirWall => IOpenAirWall.Pack(builder, _o.AsIOpenAirWall()).Value, 
			_ => 0, 
		};
	}
}
