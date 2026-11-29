using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4GamepadShakeFadeOutConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeOutTime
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

	public EMp4GamepadShakeCurve FadeOutCurve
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

	public static IMp4GamepadShakeFadeOutConfig GetRootAsIMp4GamepadShakeFadeOutConfig(ByteBuffer _bb)
	{
		return GetRootAsIMp4GamepadShakeFadeOutConfig(_bb, default);
	}

	public static IMp4GamepadShakeFadeOutConfig GetRootAsIMp4GamepadShakeFadeOutConfig(ByteBuffer _bb, IMp4GamepadShakeFadeOutConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4GamepadShakeFadeOutConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMp4GamepadShakeFadeOutConfig> CreateIMp4GamepadShakeFadeOutConfig(FlatBufferBuilder builder, float FadeOutTime = 0f, EMp4GamepadShakeCurve FadeOutCurve = EMp4GamepadShakeCurve.Linear, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFadeOutTime(builder, FadeOutTime);
		AddNullMask(builder, NullMask);
		AddFadeOutCurve(builder, FadeOutCurve);
		return EndIMp4GamepadShakeFadeOutConfig(builder);
	}

	public static void StartIMp4GamepadShakeFadeOutConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(0, fadeOutTime, 0.0);
	}

	public static void AddFadeOutCurve(FlatBufferBuilder builder, EMp4GamepadShakeCurve fadeOutCurve)
	{
		builder.AddByte(1, (byte)fadeOutCurve, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMp4GamepadShakeFadeOutConfig> EndIMp4GamepadShakeFadeOutConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMp4GamepadShakeFadeOutConfig>(builder.EndTable());
	}

	public IMp4GamepadShakeFadeOutConfigT UnPack()
	{
		IMp4GamepadShakeFadeOutConfigT mp4GamepadShakeFadeOutConfigT = new IMp4GamepadShakeFadeOutConfigT();
		UnPackTo(mp4GamepadShakeFadeOutConfigT);
		return mp4GamepadShakeFadeOutConfigT;
	}

	public void UnPackTo(IMp4GamepadShakeFadeOutConfigT _o)
	{
		_o.FadeOutTime = FadeOutTime;
		_o.FadeOutCurve = FadeOutCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IMp4GamepadShakeFadeOutConfig> Pack(FlatBufferBuilder builder, IMp4GamepadShakeFadeOutConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMp4GamepadShakeFadeOutConfig(builder, _o.FadeOutTime, _o.FadeOutCurve, _o.NullMask);
	}
}
