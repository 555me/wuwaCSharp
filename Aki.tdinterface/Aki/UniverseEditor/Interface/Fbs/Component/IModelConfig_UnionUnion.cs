using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IModelConfig_UnionUnion
{
	public IModelConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IModelConfig_UnionUnion()
	{
		Type = IModelConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModelConfigT AsIModelConfig()
	{
		return As<IModelConfigT>();
	}

	public static IModelConfig_UnionUnion FromIModelConfig(IModelConfigT _imodelconfig)
	{
		return new IModelConfig_UnionUnion
		{
			Type = IModelConfig_Union.IModelConfig,
			Value = _imodelconfig
		};
	}

	public ILevelPrefabT AsILevelPrefab()
	{
		return As<ILevelPrefabT>();
	}

	public static IModelConfig_UnionUnion FromILevelPrefab(ILevelPrefabT _ilevelprefab)
	{
		return new IModelConfig_UnionUnion
		{
			Type = IModelConfig_Union.ILevelPrefab,
			Value = _ilevelprefab
		};
	}

	public IModelIdT AsIModelId()
	{
		return As<IModelIdT>();
	}

	public static IModelConfig_UnionUnion FromIModelId(IModelIdT _imodelid)
	{
		return new IModelConfig_UnionUnion
		{
			Type = IModelConfig_Union.IModelId,
			Value = _imodelid
		};
	}

	public INpcModelT AsINpcModel()
	{
		return As<INpcModelT>();
	}

	public static IModelConfig_UnionUnion FromINpcModel(INpcModelT _inpcmodel)
	{
		return new IModelConfig_UnionUnion
		{
			Type = IModelConfig_Union.INpcModel,
			Value = _inpcmodel
		};
	}

	public IAnimalModelT AsIAnimalModel()
	{
		return As<IAnimalModelT>();
	}

	public static IModelConfig_UnionUnion FromIAnimalModel(IAnimalModelT _ianimalmodel)
	{
		return new IModelConfig_UnionUnion
		{
			Type = IModelConfig_Union.IAnimalModel,
			Value = _ianimalmodel
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModelConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModelConfig_Union.IModelConfig => IModelConfig.Pack(builder, _o.AsIModelConfig()).Value, 
			IModelConfig_Union.ILevelPrefab => ILevelPrefab.Pack(builder, _o.AsILevelPrefab()).Value, 
			IModelConfig_Union.IModelId => IModelId.Pack(builder, _o.AsIModelId()).Value, 
			IModelConfig_Union.INpcModel => INpcModel.Pack(builder, _o.AsINpcModel()).Value, 
			IModelConfig_Union.IAnimalModel => IAnimalModel.Pack(builder, _o.AsIAnimalModel()).Value, 
			_ => 0, 
		};
	}
}
