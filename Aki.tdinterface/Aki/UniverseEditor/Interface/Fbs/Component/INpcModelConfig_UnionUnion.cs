using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcModelConfig_UnionUnion
{
	public INpcModelConfig_Union Type { get; set; }

	public object Value { get; set; }

	public INpcModelConfig_UnionUnion()
	{
		Type = INpcModelConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcModelConfigT AsINpcModelConfig()
	{
		return As<INpcModelConfigT>();
	}

	public static INpcModelConfig_UnionUnion FromINpcModelConfig(INpcModelConfigT _inpcmodelconfig)
	{
		return new INpcModelConfig_UnionUnion
		{
			Type = INpcModelConfig_Union.INpcModelConfig,
			Value = _inpcmodelconfig
		};
	}

	public IMeshNpcModelT AsIMeshNpcModel()
	{
		return As<IMeshNpcModelT>();
	}

	public static INpcModelConfig_UnionUnion FromIMeshNpcModel(IMeshNpcModelT _imeshnpcmodel)
	{
		return new INpcModelConfig_UnionUnion
		{
			Type = INpcModelConfig_Union.IMeshNpcModel,
			Value = _imeshnpcmodel
		};
	}

	public IDaNpcModelT AsIDaNpcModel()
	{
		return As<IDaNpcModelT>();
	}

	public static INpcModelConfig_UnionUnion FromIDaNpcModel(IDaNpcModelT _idanpcmodel)
	{
		return new INpcModelConfig_UnionUnion
		{
			Type = INpcModelConfig_Union.IDaNpcModel,
			Value = _idanpcmodel
		};
	}

	public ICombineDaNpcModelT AsICombineDaNpcModel()
	{
		return As<ICombineDaNpcModelT>();
	}

	public static INpcModelConfig_UnionUnion FromICombineDaNpcModel(ICombineDaNpcModelT _icombinedanpcmodel)
	{
		return new INpcModelConfig_UnionUnion
		{
			Type = INpcModelConfig_Union.ICombineDaNpcModel,
			Value = _icombinedanpcmodel
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcModelConfig_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcModelConfig_Union.INpcModelConfig => INpcModelConfig.Pack(builder, _o.AsINpcModelConfig()).Value, 
			INpcModelConfig_Union.IMeshNpcModel => IMeshNpcModel.Pack(builder, _o.AsIMeshNpcModel()).Value, 
			INpcModelConfig_Union.IDaNpcModel => IDaNpcModel.Pack(builder, _o.AsIDaNpcModel()).Value, 
			INpcModelConfig_Union.ICombineDaNpcModel => ICombineDaNpcModel.Pack(builder, _o.AsICombineDaNpcModel()).Value, 
			_ => 0, 
		};
	}
}
