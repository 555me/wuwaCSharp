using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDateTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Hours
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Minutes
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

	public int Days
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDateTime GetRootAsIDateTime(ByteBuffer _bb)
	{
		return GetRootAsIDateTime(_bb, default);
	}

	public static IDateTime GetRootAsIDateTime(ByteBuffer _bb, IDateTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDateTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDateTime> CreateIDateTime(FlatBufferBuilder builder, int Hours = 0, int Minutes = 0, int Days = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDays(builder, Days);
		AddMinutes(builder, Minutes);
		AddHours(builder, Hours);
		AddNullMask(builder, NullMask);
		return EndIDateTime(builder);
	}

	public static void StartIDateTime(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddHours(FlatBufferBuilder builder, int hours)
	{
		builder.AddInt(0, hours, 0);
	}

	public static void AddMinutes(FlatBufferBuilder builder, int minutes)
	{
		builder.AddInt(1, minutes, 0);
	}

	public static void AddDays(FlatBufferBuilder builder, int days)
	{
		builder.AddInt(2, days, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDateTime> EndIDateTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDateTime>(builder.EndTable());
	}

	public IDateTimeT UnPack()
	{
		IDateTimeT dateTimeT = new IDateTimeT();
		UnPackTo(dateTimeT);
		return dateTimeT;
	}

	public void UnPackTo(IDateTimeT _o)
	{
		_o.Hours = Hours;
		_o.Minutes = Minutes;
		_o.Days = Days;
		_o.NullMask = NullMask;
	}

	public static Offset<IDateTime> Pack(FlatBufferBuilder builder, IDateTimeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDateTime(builder, _o.Hours, _o.Minutes, _o.Days, _o.NullMask);
	}
}
