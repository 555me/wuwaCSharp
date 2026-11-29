using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarValidateConfig_UnionUnion
{
	public IVarValidateConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IVarValidateConfig_UnionUnion()
	{
		Type = IVarValidateConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVarValidateConfigT AsIVarValidateConfig()
	{
		return As<IVarValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarValidateConfig(IVarValidateConfigT _ivarvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarValidateConfig,
			Value = _ivarvalidateconfig
		};
	}

	public IVarIntValidateConfigT AsIVarIntValidateConfig()
	{
		return As<IVarIntValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarIntValidateConfig(IVarIntValidateConfigT _ivarintvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarIntValidateConfig,
			Value = _ivarintvalidateconfig
		};
	}

	public IVarFloatValidateConfigT AsIVarFloatValidateConfig()
	{
		return As<IVarFloatValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarFloatValidateConfig(IVarFloatValidateConfigT _ivarfloatvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarFloatValidateConfig,
			Value = _ivarfloatvalidateconfig
		};
	}

	public IVarStringValidateConfigT AsIVarStringValidateConfig()
	{
		return As<IVarStringValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarStringValidateConfig(IVarStringValidateConfigT _ivarstringvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarStringValidateConfig,
			Value = _ivarstringvalidateconfig
		};
	}

	public IVarBooleanValidateConfigT AsIVarBooleanValidateConfig()
	{
		return As<IVarBooleanValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarBooleanValidateConfig(IVarBooleanValidateConfigT _ivarbooleanvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarBooleanValidateConfig,
			Value = _ivarbooleanvalidateconfig
		};
	}

	public IVarEntityValidateConfigT AsIVarEntityValidateConfig()
	{
		return As<IVarEntityValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarEntityValidateConfig(IVarEntityValidateConfigT _ivarentityvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarEntityValidateConfig,
			Value = _ivarentityvalidateconfig
		};
	}

	public IVarQuestValidateConfigT AsIVarQuestValidateConfig()
	{
		return As<IVarQuestValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarQuestValidateConfig(IVarQuestValidateConfigT _ivarquestvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarQuestValidateConfig,
			Value = _ivarquestvalidateconfig
		};
	}

	public IVarQuestStateValidateConfigT AsIVarQuestStateValidateConfig()
	{
		return As<IVarQuestStateValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarQuestStateValidateConfig(IVarQuestStateValidateConfigT _ivarqueststatevalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarQuestStateValidateConfig,
			Value = _ivarqueststatevalidateconfig
		};
	}

	public IVarTransformValidateConfigT AsIVarTransformValidateConfig()
	{
		return As<IVarTransformValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarTransformValidateConfig(IVarTransformValidateConfigT _ivartransformvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarTransformValidateConfig,
			Value = _ivartransformvalidateconfig
		};
	}

	public IVarPrefabValidateConfigT AsIVarPrefabValidateConfig()
	{
		return As<IVarPrefabValidateConfigT>();
	}

	public static IVarValidateConfig_UnionUnion FromIVarPrefabValidateConfig(IVarPrefabValidateConfigT _ivarprefabvalidateconfig)
	{
		return new IVarValidateConfig_UnionUnion
		{
			Type = IVarValidateConfig_Union.IVarPrefabValidateConfig,
			Value = _ivarprefabvalidateconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVarValidateConfig_UnionUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVarValidateConfig_Union.IVarValidateConfig => IVarValidateConfig.Pack(builder, _o.AsIVarValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarIntValidateConfig => IVarIntValidateConfig.Pack(builder, _o.AsIVarIntValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarFloatValidateConfig => IVarFloatValidateConfig.Pack(builder, _o.AsIVarFloatValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarStringValidateConfig => IVarStringValidateConfig.Pack(builder, _o.AsIVarStringValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarBooleanValidateConfig => IVarBooleanValidateConfig.Pack(builder, _o.AsIVarBooleanValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarEntityValidateConfig => IVarEntityValidateConfig.Pack(builder, _o.AsIVarEntityValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarQuestValidateConfig => IVarQuestValidateConfig.Pack(builder, _o.AsIVarQuestValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarQuestStateValidateConfig => IVarQuestStateValidateConfig.Pack(builder, _o.AsIVarQuestStateValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarTransformValidateConfig => IVarTransformValidateConfig.Pack(builder, _o.AsIVarTransformValidateConfig()).Value, 
			IVarValidateConfig_Union.IVarPrefabValidateConfig => IVarPrefabValidateConfig.Pack(builder, _o.AsIVarPrefabValidateConfig()).Value, 
			_ => 0, 
		};
	}
}
