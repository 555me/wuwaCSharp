using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetRegionConfig_UnionUnion
{
	public ISetRegionConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISetRegionConfig_UnionUnion()
	{
		Type = ISetRegionConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetRegionConfigT AsISetRegionConfig()
	{
		return As<ISetRegionConfigT>();
	}

	public static ISetRegionConfig_UnionUnion FromISetRegionConfig(ISetRegionConfigT _isetregionconfig)
	{
		return new ISetRegionConfig_UnionUnion
		{
			Type = ISetRegionConfig_Union.ISetRegionConfig,
			Value = _isetregionconfig
		};
	}

	public ISetRegionMpcT AsISetRegionMpc()
	{
		return As<ISetRegionMpcT>();
	}

	public static ISetRegionConfig_UnionUnion FromISetRegionMpc(ISetRegionMpcT _isetregionmpc)
	{
		return new ISetRegionConfig_UnionUnion
		{
			Type = ISetRegionConfig_Union.ISetRegionMpc,
			Value = _isetregionmpc
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetRegionConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetRegionConfig_Union.ISetRegionConfig => ISetRegionConfig.Pack(builder, _o.AsISetRegionConfig()).Value, 
			ISetRegionConfig_Union.ISetRegionMpc => ISetRegionMpc.Pack(builder, _o.AsISetRegionMpc()).Value, 
			_ => 0, 
		};
	}
}
