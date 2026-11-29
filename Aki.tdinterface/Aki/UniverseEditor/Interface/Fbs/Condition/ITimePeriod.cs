using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITimePeriod : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisibleCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisibleCondition.Weather;
			}
			return (EVisibleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimePeriod TimePeriod
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETimePeriod.DayTime;
			}
			return (ETimePeriod)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimePeriod GetRootAsITimePeriod(ByteBuffer _bb)
	{
		return GetRootAsITimePeriod(_bb, default);
	}

	public static ITimePeriod GetRootAsITimePeriod(ByteBuffer _bb, ITimePeriod obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimePeriod __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimePeriod> CreateITimePeriod(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq, ETimePeriod TimePeriod = ETimePeriod.DayTime)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimePeriod(builder, TimePeriod);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndITimePeriod(builder);
	}

	public static void StartITimePeriod(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisibleCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddTimePeriod(FlatBufferBuilder builder, ETimePeriod timePeriod)
	{
		builder.AddByte(2, (byte)timePeriod, (byte)0);
	}

	public static Offset<ITimePeriod> EndITimePeriod(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimePeriod>(builder.EndTable());
	}

	public ITimePeriodT UnPack()
	{
		ITimePeriodT timePeriodT = new ITimePeriodT();
		UnPackTo(timePeriodT);
		return timePeriodT;
	}

	public void UnPackTo(ITimePeriodT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.TimePeriod = TimePeriod;
	}

	public static Offset<ITimePeriod> Pack(FlatBufferBuilder builder, ITimePeriodT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimePeriod(builder, _o.Type, _o.Compare, _o.TimePeriod);
	}
}
