using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IBuffHasDuration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBuffDurationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBuffDurationType.Instant;
			}
			return (EBuffDurationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Duration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuffHasDuration GetRootAsIBuffHasDuration(ByteBuffer _bb)
	{
		return GetRootAsIBuffHasDuration(_bb, default);
	}

	public static IBuffHasDuration GetRootAsIBuffHasDuration(ByteBuffer _bb, IBuffHasDuration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffHasDuration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBuffHasDuration> CreateIBuffHasDuration(FlatBufferBuilder builder, EBuffDurationType Type = EBuffDurationType.Instant, int Duration = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDuration(builder, Duration);
		AddType(builder, Type);
		return EndIBuffHasDuration(builder);
	}

	public static void StartIBuffHasDuration(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBuffDurationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, int duration)
	{
		builder.AddInt(1, duration, 0);
	}

	public static Offset<IBuffHasDuration> EndIBuffHasDuration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffHasDuration>(builder.EndTable());
	}

	public IBuffHasDurationT UnPack()
	{
		IBuffHasDurationT buffHasDurationT = new IBuffHasDurationT();
		UnPackTo(buffHasDurationT);
		return buffHasDurationT;
	}

	public void UnPackTo(IBuffHasDurationT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
	}

	public static Offset<IBuffHasDuration> Pack(FlatBufferBuilder builder, IBuffHasDurationT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBuffHasDuration(builder, _o.Type, _o.Duration);
	}
}
