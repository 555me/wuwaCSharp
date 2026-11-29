using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGamepadShakeOptions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string KuroForceFeedbackEffect
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TGamepadShakeConfig GamepadShakeConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TGamepadShakeConfig.NONE;
			}
			return (TGamepadShakeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGamepadShakeOptions GetRootAsIGamepadShakeOptions(ByteBuffer _bb)
	{
		return GetRootAsIGamepadShakeOptions(_bb, default);
	}

	public static IGamepadShakeOptions GetRootAsIGamepadShakeOptions(ByteBuffer _bb, IGamepadShakeOptions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGamepadShakeOptions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKuroForceFeedbackEffectBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKuroForceFeedbackEffectArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? GamepadShakeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAttenuatedGamepadShake GamepadShakeConfigAsIAttenuatedGamepadShake()
	{
		return this.GamepadShakeConfig<IAttenuatedGamepadShake>().Value;
	}

	public IContinualGamepadShake GamepadShakeConfigAsIContinualGamepadShake()
	{
		return this.GamepadShakeConfig<IContinualGamepadShake>().Value;
	}

	public IMp4GamepadShake GamepadShakeConfigAsIMp4GamepadShake()
	{
		return this.GamepadShakeConfig<IMp4GamepadShake>().Value;
	}

	public IOnetimeGamepadShake GamepadShakeConfigAsIOnetimeGamepadShake()
	{
		return this.GamepadShakeConfig<IOnetimeGamepadShake>().Value;
	}

	public static Offset<IGamepadShakeOptions> CreateIGamepadShakeOptions(FlatBufferBuilder builder, StringOffset KuroForceFeedbackEffectOffset = default(StringOffset), TGamepadShakeConfig GamepadShakeConfig_type = TGamepadShakeConfig.NONE, int GamepadShakeConfigOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGamepadShakeConfig(builder, GamepadShakeConfigOffset);
		AddKuroForceFeedbackEffect(builder, KuroForceFeedbackEffectOffset);
		AddGamepadShakeConfigType(builder, GamepadShakeConfig_type);
		return EndIGamepadShakeOptions(builder);
	}

	public static void StartIGamepadShakeOptions(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddKuroForceFeedbackEffect(FlatBufferBuilder builder, StringOffset kuroForceFeedbackEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, kuroForceFeedbackEffectOffset.Value, 0);
	}

	public static void AddGamepadShakeConfigType(FlatBufferBuilder builder, TGamepadShakeConfig gamepadShakeConfigType)
	{
		builder.AddByte(1, (byte)gamepadShakeConfigType, (byte)0);
	}

	public static void AddGamepadShakeConfig(FlatBufferBuilder builder, int gamepadShakeConfigOffset)
	{
		builder.AddOffset(2, gamepadShakeConfigOffset, 0);
	}

	public static Offset<IGamepadShakeOptions> EndIGamepadShakeOptions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGamepadShakeOptions>(builder.EndTable());
	}

	public IGamepadShakeOptionsT UnPack()
	{
		IGamepadShakeOptionsT gamepadShakeOptionsT = new IGamepadShakeOptionsT();
		UnPackTo(gamepadShakeOptionsT);
		return gamepadShakeOptionsT;
	}

	public void UnPackTo(IGamepadShakeOptionsT _o)
	{
		_o.KuroForceFeedbackEffect = KuroForceFeedbackEffect;
		_o.GamepadShakeConfig = new TGamepadShakeConfigUnion();
		_o.GamepadShakeConfig.Type = GamepadShakeConfigType;
		switch (GamepadShakeConfigType)
		{
		case TGamepadShakeConfig.IAttenuatedGamepadShake:
			_o.GamepadShakeConfig.Value = (this.GamepadShakeConfig<IAttenuatedGamepadShake>().HasValue ? this.GamepadShakeConfig<IAttenuatedGamepadShake>().Value.UnPack() : null);
			break;
		case TGamepadShakeConfig.IContinualGamepadShake:
			_o.GamepadShakeConfig.Value = (this.GamepadShakeConfig<IContinualGamepadShake>().HasValue ? this.GamepadShakeConfig<IContinualGamepadShake>().Value.UnPack() : null);
			break;
		case TGamepadShakeConfig.IMp4GamepadShake:
			_o.GamepadShakeConfig.Value = (this.GamepadShakeConfig<IMp4GamepadShake>().HasValue ? this.GamepadShakeConfig<IMp4GamepadShake>().Value.UnPack() : null);
			break;
		case TGamepadShakeConfig.IOnetimeGamepadShake:
			_o.GamepadShakeConfig.Value = (this.GamepadShakeConfig<IOnetimeGamepadShake>().HasValue ? this.GamepadShakeConfig<IOnetimeGamepadShake>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IGamepadShakeOptions> Pack(FlatBufferBuilder builder, IGamepadShakeOptionsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset kuroForceFeedbackEffectOffset = ((_o.KuroForceFeedbackEffect == null) ? default(StringOffset) : builder.CreateString(_o.KuroForceFeedbackEffect));
		TGamepadShakeConfig gamepadShakeConfig_type = ((_o.GamepadShakeConfig != null) ? _o.GamepadShakeConfig.Type : TGamepadShakeConfig.NONE);
		int gamepadShakeConfigOffset = ((_o.GamepadShakeConfig != null) ? TGamepadShakeConfigUnion.Pack(builder, _o.GamepadShakeConfig) : 0);
		return CreateIGamepadShakeOptions(builder, kuroForceFeedbackEffectOffset, gamepadShakeConfig_type, gamepadShakeConfigOffset);
	}
}
