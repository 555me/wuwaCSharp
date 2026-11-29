using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TVarValidateConfigUnion
{
	public TVarValidateConfig Type { get; set; }

	public object Value { get; set; }

	public TVarValidateConfigUnion()
	{
		Type = TVarValidateConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVarBooleanValidateConfigT AsIVarBooleanValidateConfig()
	{
		return As<IVarBooleanValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarBooleanValidateConfig(IVarBooleanValidateConfigT _ivarbooleanvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarBooleanValidateConfig,
			Value = _ivarbooleanvalidateconfig
		};
	}

	public IVarEntityValidateConfigT AsIVarEntityValidateConfig()
	{
		return As<IVarEntityValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarEntityValidateConfig(IVarEntityValidateConfigT _ivarentityvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarEntityValidateConfig,
			Value = _ivarentityvalidateconfig
		};
	}

	public IVarFloatValidateConfigT AsIVarFloatValidateConfig()
	{
		return As<IVarFloatValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarFloatValidateConfig(IVarFloatValidateConfigT _ivarfloatvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarFloatValidateConfig,
			Value = _ivarfloatvalidateconfig
		};
	}

	public IVarIntValidateConfigT AsIVarIntValidateConfig()
	{
		return As<IVarIntValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarIntValidateConfig(IVarIntValidateConfigT _ivarintvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarIntValidateConfig,
			Value = _ivarintvalidateconfig
		};
	}

	public IVarPrefabValidateConfigT AsIVarPrefabValidateConfig()
	{
		return As<IVarPrefabValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarPrefabValidateConfig(IVarPrefabValidateConfigT _ivarprefabvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarPrefabValidateConfig,
			Value = _ivarprefabvalidateconfig
		};
	}

	public IVarQuestStateValidateConfigT AsIVarQuestStateValidateConfig()
	{
		return As<IVarQuestStateValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarQuestStateValidateConfig(IVarQuestStateValidateConfigT _ivarqueststatevalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarQuestStateValidateConfig,
			Value = _ivarqueststatevalidateconfig
		};
	}

	public IVarQuestValidateConfigT AsIVarQuestValidateConfig()
	{
		return As<IVarQuestValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarQuestValidateConfig(IVarQuestValidateConfigT _ivarquestvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarQuestValidateConfig,
			Value = _ivarquestvalidateconfig
		};
	}

	public IVarStringValidateConfigT AsIVarStringValidateConfig()
	{
		return As<IVarStringValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarStringValidateConfig(IVarStringValidateConfigT _ivarstringvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarStringValidateConfig,
			Value = _ivarstringvalidateconfig
		};
	}

	public IVarTransformValidateConfigT AsIVarTransformValidateConfig()
	{
		return As<IVarTransformValidateConfigT>();
	}

	public static TVarValidateConfigUnion FromIVarTransformValidateConfig(IVarTransformValidateConfigT _ivartransformvalidateconfig)
	{
		return new TVarValidateConfigUnion
		{
			Type = TVarValidateConfig.IVarTransformValidateConfig,
			Value = _ivartransformvalidateconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVarValidateConfigUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVarValidateConfig.IVarBooleanValidateConfig => IVarBooleanValidateConfig.Pack(builder, _o.AsIVarBooleanValidateConfig()).Value, 
			TVarValidateConfig.IVarEntityValidateConfig => IVarEntityValidateConfig.Pack(builder, _o.AsIVarEntityValidateConfig()).Value, 
			TVarValidateConfig.IVarFloatValidateConfig => IVarFloatValidateConfig.Pack(builder, _o.AsIVarFloatValidateConfig()).Value, 
			TVarValidateConfig.IVarIntValidateConfig => IVarIntValidateConfig.Pack(builder, _o.AsIVarIntValidateConfig()).Value, 
			TVarValidateConfig.IVarPrefabValidateConfig => IVarPrefabValidateConfig.Pack(builder, _o.AsIVarPrefabValidateConfig()).Value, 
			TVarValidateConfig.IVarQuestStateValidateConfig => IVarQuestStateValidateConfig.Pack(builder, _o.AsIVarQuestStateValidateConfig()).Value, 
			TVarValidateConfig.IVarQuestValidateConfig => IVarQuestValidateConfig.Pack(builder, _o.AsIVarQuestValidateConfig()).Value, 
			TVarValidateConfig.IVarStringValidateConfig => IVarStringValidateConfig.Pack(builder, _o.AsIVarStringValidateConfig()).Value, 
			TVarValidateConfig.IVarTransformValidateConfig => IVarTransformValidateConfig.Pack(builder, _o.AsIVarTransformValidateConfig()).Value, 
			_ => 0, 
		};
	}
}
