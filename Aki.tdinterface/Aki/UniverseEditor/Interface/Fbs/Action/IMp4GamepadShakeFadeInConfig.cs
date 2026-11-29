using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4GamepadShakeFadeInConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EMp4GamepadShakeCurve FadeInCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMp4GamepadShakeCurve.Linear;
			}
			return (EMp4GamepadShakeCurve)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IMp4GamepadShakeFadeInConfig GetRootAsIMp4GamepadShakeFadeInConfig(ByteBuffer _bb)
	{
		return GetRootAsIMp4GamepadShakeFadeInConfig(_bb, default);
	}

	public static IMp4GamepadShakeFadeInConfig GetRootAsIMp4GamepadShakeFadeInConfig(ByteBuffer _bb, IMp4GamepadShakeFadeInConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4GamepadShakeFadeInConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMp4GamepadShakeFadeInConfig> CreateIMp4GamepadShakeFadeInConfig(FlatBufferBuilder builder, float FadeInTime = 0f, EMp4GamepadShakeCurve FadeInCurve = EMp4GamepadShakeCurve.Linear, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFadeInTime(builder, FadeInTime);
		AddNullMask(builder, NullMask);
		AddFadeInCurve(builder, FadeInCurve);
		return EndIMp4GamepadShakeFadeInConfig(builder);
	}

	public static void StartIMp4GamepadShakeFadeInConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(0, fadeInTime, 0.0);
	}

	public static void AddFadeInCurve(FlatBufferBuilder builder, EMp4GamepadShakeCurve fadeInCurve)
	{
		builder.AddByte(1, (byte)fadeInCurve, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMp4GamepadShakeFadeInConfig> EndIMp4GamepadShakeFadeInConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMp4GamepadShakeFadeInConfig>(builder.EndTable());
	}

	public IMp4GamepadShakeFadeInConfigT UnPack()
	{
		IMp4GamepadShakeFadeInConfigT mp4GamepadShakeFadeInConfigT = new IMp4GamepadShakeFadeInConfigT();
		UnPackTo(mp4GamepadShakeFadeInConfigT);
		return mp4GamepadShakeFadeInConfigT;
	}

	public void UnPackTo(IMp4GamepadShakeFadeInConfigT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.FadeInCurve = FadeInCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IMp4GamepadShakeFadeInConfig> Pack(FlatBufferBuilder builder, IMp4GamepadShakeFadeInConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMp4GamepadShakeFadeInConfig(builder, _o.FadeInTime, _o.FadeInCurve, _o.NullMask);
	}
}
