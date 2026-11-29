using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExploreConfig_UnionUnion
{
	public IExploreConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IExploreConfig_UnionUnion()
	{
		Type = IExploreConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExploreConfigT AsIExploreConfig()
	{
		return As<IExploreConfigT>();
	}

	public static IExploreConfig_UnionUnion FromIExploreConfig(IExploreConfigT _iexploreconfig)
	{
		return new IExploreConfig_UnionUnion
		{
			Type = IExploreConfig_Union.IExploreConfig,
			Value = _iexploreconfig
		};
	}

	public ITeleControlConfigT AsITeleControlConfig()
	{
		return As<ITeleControlConfigT>();
	}

	public static IExploreConfig_UnionUnion FromITeleControlConfig(ITeleControlConfigT _itelecontrolconfig)
	{
		return new IExploreConfig_UnionUnion
		{
			Type = IExploreConfig_Union.ITeleControlConfig,
			Value = _itelecontrolconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExploreConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExploreConfig_Union.IExploreConfig => IExploreConfig.Pack(builder, _o.AsIExploreConfig()).Value, 
			IExploreConfig_Union.ITeleControlConfig => ITeleControlConfig.Pack(builder, _o.AsITeleControlConfig()).Value, 
			_ => 0, 
		};
	}
}
