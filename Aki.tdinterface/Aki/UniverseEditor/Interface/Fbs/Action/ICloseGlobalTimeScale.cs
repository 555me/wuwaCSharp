using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseGlobalTimeScale : IFlatbufferObject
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

	public ETimeScaleCloseSource TimeScaleCloseSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETimeScaleCloseSource.All;
			}
			return (ETimeScaleCloseSource)__p.bb.Get(num + __p.bb_pos);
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

	public static ICloseGlobalTimeScale GetRootAsICloseGlobalTimeScale(ByteBuffer _bb)
	{
		return GetRootAsICloseGlobalTimeScale(_bb, default);
	}

	public static ICloseGlobalTimeScale GetRootAsICloseGlobalTimeScale(ByteBuffer _bb, ICloseGlobalTimeScale obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseGlobalTimeScale __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICloseGlobalTimeScale> CreateICloseGlobalTimeScale(FlatBufferBuilder builder, ESetTimeScaleType Type = ESetTimeScaleType.Open, ETimeScaleCloseSource TimeScaleCloseSource = ETimeScaleCloseSource.All, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddTimeScaleCloseSource(builder, TimeScaleCloseSource);
		AddType(builder, Type);
		return EndICloseGlobalTimeScale(builder);
	}

	public static void StartICloseGlobalTimeScale(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetTimeScaleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimeScaleCloseSource(FlatBufferBuilder builder, ETimeScaleCloseSource timeScaleCloseSource)
	{
		builder.AddByte(1, (byte)timeScaleCloseSource, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICloseGlobalTimeScale> EndICloseGlobalTimeScale(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICloseGlobalTimeScale>(builder.EndTable());
	}

	public ICloseGlobalTimeScaleT UnPack()
	{
		ICloseGlobalTimeScaleT closeGlobalTimeScaleT = new ICloseGlobalTimeScaleT();
		UnPackTo(closeGlobalTimeScaleT);
		return closeGlobalTimeScaleT;
	}

	public void UnPackTo(ICloseGlobalTimeScaleT _o)
	{
		_o.Type = Type;
		_o.TimeScaleCloseSource = TimeScaleCloseSource;
		_o.NullMask = NullMask;
	}

	public static Offset<ICloseGlobalTimeScale> Pack(FlatBufferBuilder builder, ICloseGlobalTimeScaleT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICloseGlobalTimeScale(builder, _o.Type, _o.TimeScaleCloseSource, _o.NullMask);
	}
}
