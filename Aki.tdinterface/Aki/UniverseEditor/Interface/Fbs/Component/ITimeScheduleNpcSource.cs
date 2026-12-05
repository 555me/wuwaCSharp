using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleNpcSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScheduleNpcSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScheduleNpcSourceType.EntityTemplate;
			}
			return (ETimeScheduleNpcSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleNpcSource GetRootAsITimeScheduleNpcSource(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleNpcSource(_bb, default);
	}

	public static ITimeScheduleNpcSource GetRootAsITimeScheduleNpcSource(ByteBuffer _bb, ITimeScheduleNpcSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleNpcSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleNpcSource> CreateITimeScheduleNpcSource(FlatBufferBuilder builder, ETimeScheduleNpcSourceType Type = ETimeScheduleNpcSourceType.EntityTemplate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeScheduleNpcSource(builder);
	}

	public static void StartITimeScheduleNpcSource(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleNpcSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeScheduleNpcSource> EndITimeScheduleNpcSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleNpcSource>(builder.EndTable());
	}

	public ITimeScheduleNpcSourceT UnPack()
	{
		ITimeScheduleNpcSourceT timeScheduleNpcSourceT = new ITimeScheduleNpcSourceT();
		UnPackTo(timeScheduleNpcSourceT);
		return timeScheduleNpcSourceT;
	}

	public void UnPackTo(ITimeScheduleNpcSourceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeScheduleNpcSource> Pack(FlatBufferBuilder builder, ITimeScheduleNpcSourceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScheduleNpcSource(builder, _o.Type);
	}
}
