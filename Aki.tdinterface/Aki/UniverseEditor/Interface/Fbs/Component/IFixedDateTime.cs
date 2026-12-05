using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixedDateTime : IFlatbufferObject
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

	public int Seconds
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixedDateTime GetRootAsIFixedDateTime(ByteBuffer _bb)
	{
		return GetRootAsIFixedDateTime(_bb, default);
	}

	public static IFixedDateTime GetRootAsIFixedDateTime(ByteBuffer _bb, IFixedDateTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedDateTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedDateTime> CreateIFixedDateTime(FlatBufferBuilder builder, int Hours = 0, int Minutes = 0, int Seconds = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSeconds(builder, Seconds);
		AddMinutes(builder, Minutes);
		AddHours(builder, Hours);
		return EndIFixedDateTime(builder);
	}

	public static void StartIFixedDateTime(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHours(FlatBufferBuilder builder, int hours)
	{
		builder.AddInt(0, hours, 0);
	}

	public static void AddMinutes(FlatBufferBuilder builder, int minutes)
	{
		builder.AddInt(1, minutes, 0);
	}

	public static void AddSeconds(FlatBufferBuilder builder, int seconds)
	{
		builder.AddInt(2, seconds, 0);
	}

	public static Offset<IFixedDateTime> EndIFixedDateTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedDateTime>(builder.EndTable());
	}

	public IFixedDateTimeT UnPack()
	{
		IFixedDateTimeT fixedDateTimeT = new IFixedDateTimeT();
		UnPackTo(fixedDateTimeT);
		return fixedDateTimeT;
	}

	public void UnPackTo(IFixedDateTimeT _o)
	{
		_o.Hours = Hours;
		_o.Minutes = Minutes;
		_o.Seconds = Seconds;
	}

	public static Offset<IFixedDateTime> Pack(FlatBufferBuilder builder, IFixedDateTimeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixedDateTime(builder, _o.Hours, _o.Minutes, _o.Seconds);
	}
}
