using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnimalModelConfig_UnionUnion
{
	public IAnimalModelConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IAnimalModelConfig_UnionUnion()
	{
		Type = IAnimalModelConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAnimalModelConfigT AsIAnimalModelConfig()
	{
		return As<IAnimalModelConfigT>();
	}

	public static IAnimalModelConfig_UnionUnion FromIAnimalModelConfig(IAnimalModelConfigT _ianimalmodelconfig)
	{
		return new IAnimalModelConfig_UnionUnion
		{
			Type = IAnimalModelConfig_Union.IAnimalModelConfig,
			Value = _ianimalmodelconfig
		};
	}

	public IMeshAnimalModelT AsIMeshAnimalModel()
	{
		return As<IMeshAnimalModelT>();
	}

	public static IAnimalModelConfig_UnionUnion FromIMeshAnimalModel(IMeshAnimalModelT _imeshanimalmodel)
	{
		return new IAnimalModelConfig_UnionUnion
		{
			Type = IAnimalModelConfig_Union.IMeshAnimalModel,
			Value = _imeshanimalmodel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAnimalModelConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAnimalModelConfig_Union.IAnimalModelConfig => IAnimalModelConfig.Pack(builder, _o.AsIAnimalModelConfig()).Value, 
			IAnimalModelConfig_Union.IMeshAnimalModel => IMeshAnimalModel.Pack(builder, _o.AsIMeshAnimalModel()).Value, 
			_ => 0, 
		};
	}
}
