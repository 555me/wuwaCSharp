using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpecialAnimalTypeConfig_UnionUnion
{
	public ISpecialAnimalTypeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecialAnimalTypeConfig_UnionUnion()
	{
		Type = ISpecialAnimalTypeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecialAnimalTypeConfigT AsISpecialAnimalTypeConfig()
	{
		return As<ISpecialAnimalTypeConfigT>();
	}

	public static ISpecialAnimalTypeConfig_UnionUnion FromISpecialAnimalTypeConfig(ISpecialAnimalTypeConfigT _ispecialanimaltypeconfig)
	{
		return new ISpecialAnimalTypeConfig_UnionUnion
		{
			Type = ISpecialAnimalTypeConfig_Union.ISpecialAnimalTypeConfig,
			Value = _ispecialanimaltypeconfig
		};
	}

	public ICollectAnimalConfigT AsICollectAnimalConfig()
	{
		return As<ICollectAnimalConfigT>();
	}

	public static ISpecialAnimalTypeConfig_UnionUnion FromICollectAnimalConfig(ICollectAnimalConfigT _icollectanimalconfig)
	{
		return new ISpecialAnimalTypeConfig_UnionUnion
		{
			Type = ISpecialAnimalTypeConfig_Union.ICollectAnimalConfig,
			Value = _icollectanimalconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecialAnimalTypeConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecialAnimalTypeConfig_Union.ISpecialAnimalTypeConfig => ISpecialAnimalTypeConfig.Pack(builder, _o.AsISpecialAnimalTypeConfig()).Value, 
			ISpecialAnimalTypeConfig_Union.ICollectAnimalConfig => ICollectAnimalConfig.Pack(builder, _o.AsICollectAnimalConfig()).Value, 
			_ => 0, 
		};
	}
}
