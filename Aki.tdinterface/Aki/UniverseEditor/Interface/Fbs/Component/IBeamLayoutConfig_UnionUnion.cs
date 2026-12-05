using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBeamLayoutConfig_UnionUnion
{
	public IBeamLayoutConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IBeamLayoutConfig_UnionUnion()
	{
		Type = IBeamLayoutConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBeamLayoutConfigT AsIBeamLayoutConfig()
	{
		return As<IBeamLayoutConfigT>();
	}

	public static IBeamLayoutConfig_UnionUnion FromIBeamLayoutConfig(IBeamLayoutConfigT _ibeamlayoutconfig)
	{
		return new IBeamLayoutConfig_UnionUnion
		{
			Type = IBeamLayoutConfig_Union.IBeamLayoutConfig,
			Value = _ibeamlayoutconfig
		};
	}

	public IBeamLayoutConfigWallT AsIBeamLayoutConfigWall()
	{
		return As<IBeamLayoutConfigWallT>();
	}

	public static IBeamLayoutConfig_UnionUnion FromIBeamLayoutConfigWall(IBeamLayoutConfigWallT _ibeamlayoutconfigwall)
	{
		return new IBeamLayoutConfig_UnionUnion
		{
			Type = IBeamLayoutConfig_Union.IBeamLayoutConfigWall,
			Value = _ibeamlayoutconfigwall
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBeamLayoutConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBeamLayoutConfig_Union.IBeamLayoutConfig => IBeamLayoutConfig.Pack(builder, _o.AsIBeamLayoutConfig()).Value, 
			IBeamLayoutConfig_Union.IBeamLayoutConfigWall => IBeamLayoutConfigWall.Pack(builder, _o.AsIBeamLayoutConfigWall()).Value, 
			_ => 0, 
		};
	}
}
