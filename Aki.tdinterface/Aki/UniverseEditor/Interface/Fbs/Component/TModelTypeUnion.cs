using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TModelTypeUnion
{
	public TModelType Type { get; set; }

	public object Value { get; set; }

	public TModelTypeUnion()
	{
		Type = TModelType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAnimalModelT AsIAnimalModel()
	{
		return As<IAnimalModelT>();
	}

	public static TModelTypeUnion FromIAnimalModel(IAnimalModelT _ianimalmodel)
	{
		return new TModelTypeUnion
		{
			Type = TModelType.IAnimalModel,
			Value = _ianimalmodel
		};
	}

	public ILevelPrefabT AsILevelPrefab()
	{
		return As<ILevelPrefabT>();
	}

	public static TModelTypeUnion FromILevelPrefab(ILevelPrefabT _ilevelprefab)
	{
		return new TModelTypeUnion
		{
			Type = TModelType.ILevelPrefab,
			Value = _ilevelprefab
		};
	}

	public IModelIdT AsIModelId()
	{
		return As<IModelIdT>();
	}

	public static TModelTypeUnion FromIModelId(IModelIdT _imodelid)
	{
		return new TModelTypeUnion
		{
			Type = TModelType.IModelId,
			Value = _imodelid
		};
	}

	public INpcModelT AsINpcModel()
	{
		return As<INpcModelT>();
	}

	public static TModelTypeUnion FromINpcModel(INpcModelT _inpcmodel)
	{
		return new TModelTypeUnion
		{
			Type = TModelType.INpcModel,
			Value = _inpcmodel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TModelTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TModelType.IAnimalModel => IAnimalModel.Pack(builder, _o.AsIAnimalModel()).Value, 
			TModelType.ILevelPrefab => ILevelPrefab.Pack(builder, _o.AsILevelPrefab()).Value, 
			TModelType.IModelId => IModelId.Pack(builder, _o.AsIModelId()).Value, 
			TModelType.INpcModel => INpcModel.Pack(builder, _o.AsINpcModel()).Value, 
			_ => 0, 
		};
	}
}
