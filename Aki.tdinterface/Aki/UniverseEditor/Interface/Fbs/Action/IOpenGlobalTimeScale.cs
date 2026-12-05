using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenGlobalTimeScale : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetTimeScaleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetTimeScaleType.Open;
			}
			return (ESetTimeScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TimeScale
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenGlobalTimeScale GetRootAsIOpenGlobalTimeScale(ByteBuffer _bb)
	{
		return GetRootAsIOpenGlobalTimeScale(_bb, default);
	}

	public static IOpenGlobalTimeScale GetRootAsIOpenGlobalTimeScale(ByteBuffer _bb, IOpenGlobalTimeScale obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenGlobalTimeScale __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenGlobalTimeScale> CreateIOpenGlobalTimeScale(FlatBufferBuilder builder, ESetTimeScaleType Type = ESetTimeScaleType.Open, float TimeScale = 0f, float Duration = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDuration(builder, Duration);
		AddTimeScale(builder, TimeScale);
		AddType(builder, Type);
		return EndIOpenGlobalTimeScale(builder);
	}

	public static void StartIOpenGlobalTimeScale(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetTimeScaleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimeScale(FlatBufferBuilder builder, float timeScale)
	{
		builder.AddFloat(1, timeScale, 0.0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(2, duration, 0.0);
	}

	public static Offset<IOpenGlobalTimeScale> EndIOpenGlobalTimeScale(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenGlobalTimeScale>(builder.EndTable());
	}

	public IOpenGlobalTimeScaleT UnPack()
	{
		IOpenGlobalTimeScaleT openGlobalTimeScaleT = new IOpenGlobalTimeScaleT();
		UnPackTo(openGlobalTimeScaleT);
		return openGlobalTimeScaleT;
	}

	public void UnPackTo(IOpenGlobalTimeScaleT _o)
	{
		_o.Type = Type;
		_o.TimeScale = TimeScale;
		_o.Duration = Duration;
	}

	public static Offset<IOpenGlobalTimeScale> Pack(FlatBufferBuilder builder, IOpenGlobalTimeScaleT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenGlobalTimeScale(builder, _o.Type, _o.TimeScale, _o.Duration);
	}
}
