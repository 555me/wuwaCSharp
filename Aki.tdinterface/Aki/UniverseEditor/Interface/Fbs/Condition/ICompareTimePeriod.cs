using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareTimePeriod : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public static ICompareTimePeriod GetRootAsICompareTimePeriod(ByteBuffer _bb)
	{
		return GetRootAsICompareTimePeriod(_bb, default);
	}

	public static ICompareTimePeriod GetRootAsICompareTimePeriod(ByteBuffer _bb, ICompareTimePeriod obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareTimePeriod __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareTimePeriod> CreateICompareTimePeriod(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, ETimePeriod TimePeriod = ETimePeriod.DayTime)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimePeriod(builder, TimePeriod);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareTimePeriod(builder);
	}

	public static void StartICompareTimePeriod(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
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

	public static Offset<ICompareTimePeriod> EndICompareTimePeriod(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareTimePeriod>(builder.EndTable());
	}

	public ICompareTimePeriodT UnPack()
	{
		ICompareTimePeriodT compareTimePeriodT = new ICompareTimePeriodT();
		UnPackTo(compareTimePeriodT);
		return compareTimePeriodT;
	}

	public void UnPackTo(ICompareTimePeriodT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.TimePeriod = TimePeriod;
	}

	public static Offset<ICompareTimePeriod> Pack(FlatBufferBuilder builder, ICompareTimePeriodT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareTimePeriod(builder, _o.Type, _o.Compare, _o.TimePeriod);
	}
}
