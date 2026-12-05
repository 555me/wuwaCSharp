using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4GamepadShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGamepadShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGamepadShakeType.Onetime;
			}
			return (EGamepadShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMp4GamepadShakeFadeInConfig? FadeInConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4GamepadShakeFadeInConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMp4GamepadShakeFadeOutConfig? FadeOutConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4GamepadShakeFadeOutConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ShakeScale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMp4GamepadShake GetRootAsIMp4GamepadShake(ByteBuffer _bb)
	{
		return GetRootAsIMp4GamepadShake(_bb, default);
	}

	public static IMp4GamepadShake GetRootAsIMp4GamepadShake(ByteBuffer _bb, IMp4GamepadShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4GamepadShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMp4GamepadShake> CreateIMp4GamepadShake(FlatBufferBuilder builder, EGamepadShakeType Type = EGamepadShakeType.Onetime, Offset<IMp4GamepadShakeFadeInConfig> FadeInConfigOffset = default(Offset<IMp4GamepadShakeFadeInConfig>), Offset<IMp4GamepadShakeFadeOutConfig> FadeOutConfigOffset = default(Offset<IMp4GamepadShakeFadeOutConfig>), float ShakeScale = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddShakeScale(builder, ShakeScale);
		AddFadeOutConfig(builder, FadeOutConfigOffset);
		AddFadeInConfig(builder, FadeInConfigOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIMp4GamepadShake(builder);
	}

	public static void StartIMp4GamepadShake(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGamepadShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFadeInConfig(FlatBufferBuilder builder, Offset<IMp4GamepadShakeFadeInConfig> fadeInConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, fadeInConfigOffset.Value, 0);
	}

	public static void AddFadeOutConfig(FlatBufferBuilder builder, Offset<IMp4GamepadShakeFadeOutConfig> fadeOutConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fadeOutConfigOffset.Value, 0);
	}

	public static void AddShakeScale(FlatBufferBuilder builder, float shakeScale)
	{
		builder.AddFloat(3, shakeScale, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMp4GamepadShake> EndIMp4GamepadShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMp4GamepadShake>(builder.EndTable());
	}

	public IMp4GamepadShakeT UnPack()
	{
		IMp4GamepadShakeT mp4GamepadShakeT = new IMp4GamepadShakeT();
		UnPackTo(mp4GamepadShakeT);
		return mp4GamepadShakeT;
	}

	public void UnPackTo(IMp4GamepadShakeT _o)
	{
		_o.Type = Type;
		_o.FadeInConfig = (FadeInConfig.HasValue ? FadeInConfig.Value.UnPack() : null);
		_o.FadeOutConfig = (FadeOutConfig.HasValue ? FadeOutConfig.Value.UnPack() : null);
		_o.ShakeScale = ShakeScale;
		_o.NullMask = NullMask;
	}

	public static Offset<IMp4GamepadShake> Pack(FlatBufferBuilder builder, IMp4GamepadShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMp4GamepadShakeFadeInConfig> fadeInConfigOffset = ((_o.FadeInConfig == null) ? default(Offset<IMp4GamepadShakeFadeInConfig>) : IMp4GamepadShakeFadeInConfig.Pack(builder, _o.FadeInConfig));
		Offset<IMp4GamepadShakeFadeOutConfig> fadeOutConfigOffset = ((_o.FadeOutConfig == null) ? default(Offset<IMp4GamepadShakeFadeOutConfig>) : IMp4GamepadShakeFadeOutConfig.Pack(builder, _o.FadeOutConfig));
		return CreateIMp4GamepadShake(builder, _o.Type, fadeInConfigOffset, fadeOutConfigOffset, _o.ShakeScale, _o.NullMask);
	}
}
