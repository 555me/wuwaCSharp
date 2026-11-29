using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGamepadShakeConfig_UnionUnion
{
	public IGamepadShakeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IGamepadShakeConfig_UnionUnion()
	{
		Type = IGamepadShakeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGamepadShakeConfigT AsIGamepadShakeConfig()
	{
		return As<IGamepadShakeConfigT>();
	}

	public static IGamepadShakeConfig_UnionUnion FromIGamepadShakeConfig(IGamepadShakeConfigT _igamepadshakeconfig)
	{
		return new IGamepadShakeConfig_UnionUnion
		{
			Type = IGamepadShakeConfig_Union.IGamepadShakeConfig,
			Value = _igamepadshakeconfig
		};
	}

	public IOnetimeGamepadShakeT AsIOnetimeGamepadShake()
	{
		return As<IOnetimeGamepadShakeT>();
	}

	public static IGamepadShakeConfig_UnionUnion FromIOnetimeGamepadShake(IOnetimeGamepadShakeT _ionetimegamepadshake)
	{
		return new IGamepadShakeConfig_UnionUnion
		{
			Type = IGamepadShakeConfig_Union.IOnetimeGamepadShake,
			Value = _ionetimegamepadshake
		};
	}

	public IContinualGamepadShakeT AsIContinualGamepadShake()
	{
		return As<IContinualGamepadShakeT>();
	}

	public static IGamepadShakeConfig_UnionUnion FromIContinualGamepadShake(IContinualGamepadShakeT _icontinualgamepadshake)
	{
		return new IGamepadShakeConfig_UnionUnion
		{
			Type = IGamepadShakeConfig_Union.IContinualGamepadShake,
			Value = _icontinualgamepadshake
		};
	}

	public IAttenuatedGamepadShakeT AsIAttenuatedGamepadShake()
	{
		return As<IAttenuatedGamepadShakeT>();
	}

	public static IGamepadShakeConfig_UnionUnion FromIAttenuatedGamepadShake(IAttenuatedGamepadShakeT _iattenuatedgamepadshake)
	{
		return new IGamepadShakeConfig_UnionUnion
		{
			Type = IGamepadShakeConfig_Union.IAttenuatedGamepadShake,
			Value = _iattenuatedgamepadshake
		};
	}

	public IMp4GamepadShakeT AsIMp4GamepadShake()
	{
		return As<IMp4GamepadShakeT>();
	}

	public static IGamepadShakeConfig_UnionUnion FromIMp4GamepadShake(IMp4GamepadShakeT _imp4gamepadshake)
	{
		return new IGamepadShakeConfig_UnionUnion
		{
			Type = IGamepadShakeConfig_Union.IMp4GamepadShake,
			Value = _imp4gamepadshake
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGamepadShakeConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGamepadShakeConfig_Union.IGamepadShakeConfig => IGamepadShakeConfig.Pack(builder, _o.AsIGamepadShakeConfig()).Value, 
			IGamepadShakeConfig_Union.IOnetimeGamepadShake => IOnetimeGamepadShake.Pack(builder, _o.AsIOnetimeGamepadShake()).Value, 
			IGamepadShakeConfig_Union.IContinualGamepadShake => IContinualGamepadShake.Pack(builder, _o.AsIContinualGamepadShake()).Value, 
			IGamepadShakeConfig_Union.IAttenuatedGamepadShake => IAttenuatedGamepadShake.Pack(builder, _o.AsIAttenuatedGamepadShake()).Value, 
			IGamepadShakeConfig_Union.IMp4GamepadShake => IMp4GamepadShake.Pack(builder, _o.AsIMp4GamepadShake()).Value, 
			_ => 0, 
		};
	}
}
