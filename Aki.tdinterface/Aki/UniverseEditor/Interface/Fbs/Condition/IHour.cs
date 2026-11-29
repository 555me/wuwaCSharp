using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHour : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Hour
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

	public int Min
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

	public static IHour GetRootAsIHour(ByteBuffer _bb)
	{
		return GetRootAsIHour(_bb, default);
	}

	public static IHour GetRootAsIHour(ByteBuffer _bb, IHour obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHour __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHour> CreateIHour(FlatBufferBuilder builder, int Hour = 0, int Min = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMin(builder, Min);
		AddHour(builder, Hour);
		return EndIHour(builder);
	}

	public static void StartIHour(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(0, hour, 0);
	}

	public static void AddMin(FlatBufferBuilder builder, int min)
	{
		builder.AddInt(1, min, 0);
	}

	public static Offset<IHour> EndIHour(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHour>(builder.EndTable());
	}

	public IHourT UnPack()
	{
		IHourT hourT = new IHourT();
		UnPackTo(hourT);
		return hourT;
	}

	public void UnPackTo(IHourT _o)
	{
		_o.Hour = Hour;
		_o.Min = Min;
	}

	public static Offset<IHour> Pack(FlatBufferBuilder builder, IHourT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHour(builder, _o.Hour, _o.Min);
	}
}
