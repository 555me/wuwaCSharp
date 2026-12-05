using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestUnlockDelayTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Day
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

	public int Hour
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

	public int Minute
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

	public static IQuestUnlockDelayTime GetRootAsIQuestUnlockDelayTime(ByteBuffer _bb)
	{
		return GetRootAsIQuestUnlockDelayTime(_bb, default);
	}

	public static IQuestUnlockDelayTime GetRootAsIQuestUnlockDelayTime(ByteBuffer _bb, IQuestUnlockDelayTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestUnlockDelayTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestUnlockDelayTime> CreateIQuestUnlockDelayTime(FlatBufferBuilder builder, int Day = 0, int Hour = 0, int Minute = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMinute(builder, Minute);
		AddHour(builder, Hour);
		AddDay(builder, Day);
		return EndIQuestUnlockDelayTime(builder);
	}

	public static void StartIQuestUnlockDelayTime(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDay(FlatBufferBuilder builder, int day)
	{
		builder.AddInt(0, day, 0);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(1, hour, 0);
	}

	public static void AddMinute(FlatBufferBuilder builder, int minute)
	{
		builder.AddInt(2, minute, 0);
	}

	public static Offset<IQuestUnlockDelayTime> EndIQuestUnlockDelayTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestUnlockDelayTime>(builder.EndTable());
	}

	public IQuestUnlockDelayTimeT UnPack()
	{
		IQuestUnlockDelayTimeT questUnlockDelayTimeT = new IQuestUnlockDelayTimeT();
		UnPackTo(questUnlockDelayTimeT);
		return questUnlockDelayTimeT;
	}

	public void UnPackTo(IQuestUnlockDelayTimeT _o)
	{
		_o.Day = Day;
		_o.Hour = Hour;
		_o.Minute = Minute;
	}

	public static Offset<IQuestUnlockDelayTime> Pack(FlatBufferBuilder builder, IQuestUnlockDelayTimeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestUnlockDelayTime(builder, _o.Day, _o.Hour, _o.Minute);
	}
}
