using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBaseTime : IFlatbufferObject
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

	public int Minute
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

	public static IBaseTime GetRootAsIBaseTime(ByteBuffer _bb)
	{
		return GetRootAsIBaseTime(_bb, default);
	}

	public static IBaseTime GetRootAsIBaseTime(ByteBuffer _bb, IBaseTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBaseTime> CreateIBaseTime(FlatBufferBuilder builder, int Hour = 0, int Minute = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMinute(builder, Minute);
		AddHour(builder, Hour);
		return EndIBaseTime(builder);
	}

	public static void StartIBaseTime(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(0, hour, 0);
	}

	public static void AddMinute(FlatBufferBuilder builder, int minute)
	{
		builder.AddInt(1, minute, 0);
	}

	public static Offset<IBaseTime> EndIBaseTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseTime>(builder.EndTable());
	}

	public IBaseTimeT UnPack()
	{
		IBaseTimeT baseTimeT = new IBaseTimeT();
		UnPackTo(baseTimeT);
		return baseTimeT;
	}

	public void UnPackTo(IBaseTimeT _o)
	{
		_o.Hour = Hour;
		_o.Minute = Minute;
	}

	public static Offset<IBaseTime> Pack(FlatBufferBuilder builder, IBaseTimeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBaseTime(builder, _o.Hour, _o.Minute);
	}
}
