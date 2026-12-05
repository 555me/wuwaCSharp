using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixedTime : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixedTime GetRootAsIFixedTime(ByteBuffer _bb)
	{
		return GetRootAsIFixedTime(_bb, default);
	}

	public static IFixedTime GetRootAsIFixedTime(ByteBuffer _bb, IFixedTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedTime> CreateIFixedTime(FlatBufferBuilder builder, int Hour = 0, int Minutes = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMinutes(builder, Minutes);
		AddHour(builder, Hour);
		return EndIFixedTime(builder);
	}

	public static void StartIFixedTime(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(0, hour, 0);
	}

	public static void AddMinutes(FlatBufferBuilder builder, int minutes)
	{
		builder.AddInt(1, minutes, 0);
	}

	public static Offset<IFixedTime> EndIFixedTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedTime>(builder.EndTable());
	}

	public IFixedTimeT UnPack()
	{
		IFixedTimeT fixedTimeT = new IFixedTimeT();
		UnPackTo(fixedTimeT);
		return fixedTimeT;
	}

	public void UnPackTo(IFixedTimeT _o)
	{
		_o.Hour = Hour;
		_o.Minutes = Minutes;
	}

	public static Offset<IFixedTime> Pack(FlatBufferBuilder builder, IFixedTimeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixedTime(builder, _o.Hour, _o.Minutes);
	}
}
