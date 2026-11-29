using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TGamepadShakeConfigUnion
{
	public TGamepadShakeConfig Type { get; set; }

	public object Value { get; set; }

	public TGamepadShakeConfigUnion()
	{
		Type = TGamepadShakeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAttenuatedGamepadShakeT AsIAttenuatedGamepadShake()
	{
		return As<IAttenuatedGamepadShakeT>();
	}

	public static TGamepadShakeConfigUnion FromIAttenuatedGamepadShake(IAttenuatedGamepadShakeT _iattenuatedgamepadshake)
	{
		return new TGamepadShakeConfigUnion
		{
			Type = TGamepadShakeConfig.IAttenuatedGamepadShake,
			Value = _iattenuatedgamepadshake
		};
	}

	public IContinualGamepadShakeT AsIContinualGamepadShake()
	{
		return As<IContinualGamepadShakeT>();
	}

	public static TGamepadShakeConfigUnion FromIContinualGamepadShake(IContinualGamepadShakeT _icontinualgamepadshake)
	{
		return new TGamepadShakeConfigUnion
		{
			Type = TGamepadShakeConfig.IContinualGamepadShake,
			Value = _icontinualgamepadshake
		};
	}

	public IMp4GamepadShakeT AsIMp4GamepadShake()
	{
		return As<IMp4GamepadShakeT>();
	}

	public static TGamepadShakeConfigUnion FromIMp4GamepadShake(IMp4GamepadShakeT _imp4gamepadshake)
	{
		return new TGamepadShakeConfigUnion
		{
			Type = TGamepadShakeConfig.IMp4GamepadShake,
			Value = _imp4gamepadshake
		};
	}

	public IOnetimeGamepadShakeT AsIOnetimeGamepadShake()
	{
		return As<IOnetimeGamepadShakeT>();
	}

	public static TGamepadShakeConfigUnion FromIOnetimeGamepadShake(IOnetimeGamepadShakeT _ionetimegamepadshake)
	{
		return new TGamepadShakeConfigUnion
		{
			Type = TGamepadShakeConfig.IOnetimeGamepadShake,
			Value = _ionetimegamepadshake
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGamepadShakeConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGamepadShakeConfig.IAttenuatedGamepadShake => IAttenuatedGamepadShake.Pack(builder, _o.AsIAttenuatedGamepadShake()).Value, 
			TGamepadShakeConfig.IContinualGamepadShake => IContinualGamepadShake.Pack(builder, _o.AsIContinualGamepadShake()).Value, 
			TGamepadShakeConfig.IMp4GamepadShake => IMp4GamepadShake.Pack(builder, _o.AsIMp4GamepadShake()).Value, 
			TGamepadShakeConfig.IOnetimeGamepadShake => IOnetimeGamepadShake.Pack(builder, _o.AsIOnetimeGamepadShake()).Value, 
			_ => 0, 
		};
	}
}
