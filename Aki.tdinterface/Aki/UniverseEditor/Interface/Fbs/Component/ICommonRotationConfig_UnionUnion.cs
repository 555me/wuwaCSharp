using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICommonRotationConfig_UnionUnion
{
	public ICommonRotationConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ICommonRotationConfig_UnionUnion()
	{
		Type = ICommonRotationConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonRotationConfigT AsICommonRotationConfig()
	{
		return As<ICommonRotationConfigT>();
	}

	public static ICommonRotationConfig_UnionUnion FromICommonRotationConfig(ICommonRotationConfigT _icommonrotationconfig)
	{
		return new ICommonRotationConfig_UnionUnion
		{
			Type = ICommonRotationConfig_Union.ICommonRotationConfig,
			Value = _icommonrotationconfig
		};
	}

	public IRotationConfigT AsIRotationConfig()
	{
		return As<IRotationConfigT>();
	}

	public static ICommonRotationConfig_UnionUnion FromIRotationConfig(IRotationConfigT _irotationconfig)
	{
		return new ICommonRotationConfig_UnionUnion
		{
			Type = ICommonRotationConfig_Union.IRotationConfig,
			Value = _irotationconfig
		};
	}

	public IKeyRotatorConfigT AsIKeyRotatorConfig()
	{
		return As<IKeyRotatorConfigT>();
	}

	public static ICommonRotationConfig_UnionUnion FromIKeyRotatorConfig(IKeyRotatorConfigT _ikeyrotatorconfig)
	{
		return new ICommonRotationConfig_UnionUnion
		{
			Type = ICommonRotationConfig_Union.IKeyRotatorConfig,
			Value = _ikeyrotatorconfig
		};
	}

	public IAxisAngleMethodConfigT AsIAxisAngleMethodConfig()
	{
		return As<IAxisAngleMethodConfigT>();
	}

	public static ICommonRotationConfig_UnionUnion FromIAxisAngleMethodConfig(IAxisAngleMethodConfigT _iaxisanglemethodconfig)
	{
		return new ICommonRotationConfig_UnionUnion
		{
			Type = ICommonRotationConfig_Union.IAxisAngleMethodConfig,
			Value = _iaxisanglemethodconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICommonRotationConfig_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICommonRotationConfig_Union.ICommonRotationConfig => ICommonRotationConfig.Pack(builder, _o.AsICommonRotationConfig()).Value, 
			ICommonRotationConfig_Union.IRotationConfig => IRotationConfig.Pack(builder, _o.AsIRotationConfig()).Value, 
			ICommonRotationConfig_Union.IKeyRotatorConfig => IKeyRotatorConfig.Pack(builder, _o.AsIKeyRotatorConfig()).Value, 
			ICommonRotationConfig_Union.IAxisAngleMethodConfig => IAxisAngleMethodConfig.Pack(builder, _o.AsIAxisAngleMethodConfig()).Value, 
			_ => 0, 
		};
	}
}
