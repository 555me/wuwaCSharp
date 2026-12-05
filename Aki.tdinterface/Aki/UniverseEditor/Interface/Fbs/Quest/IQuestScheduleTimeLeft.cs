using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleTimeLeft : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimerType TimerType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETimerType.CountDownChallenge;
			}
			return (ETimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TimeLeft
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

	public ETimeLeftIconType IconType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ETimeLeftIconType.AkiWorld;
			}
			return (ETimeLeftIconType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ShowTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IQuestScheduleTimeLeft GetRootAsIQuestScheduleTimeLeft(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleTimeLeft(_bb, default);
	}

	public static IQuestScheduleTimeLeft GetRootAsIQuestScheduleTimeLeft(ByteBuffer _bb, IQuestScheduleTimeLeft obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleTimeLeft __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestScheduleTimeLeft> CreateIQuestScheduleTimeLeft(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, ETimerType TimerType = ETimerType.CountDownChallenge, int TimeLeft = 0, ETimeLeftIconType IconType = ETimeLeftIconType.AkiWorld, bool ShowTime = false, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTimeLeft(builder, TimeLeft);
		AddNullMask(builder, NullMask);
		AddShowTime(builder, ShowTime);
		AddIconType(builder, IconType);
		AddTimerType(builder, TimerType);
		AddType(builder, Type);
		return EndIQuestScheduleTimeLeft(builder);
	}

	public static void StartIQuestScheduleTimeLeft(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimerType(FlatBufferBuilder builder, ETimerType timerType)
	{
		builder.AddByte(1, (byte)timerType, (byte)0);
	}

	public static void AddTimeLeft(FlatBufferBuilder builder, int timeLeft)
	{
		builder.AddInt(2, timeLeft, 0);
	}

	public static void AddIconType(FlatBufferBuilder builder, ETimeLeftIconType iconType)
	{
		builder.AddByte(3, (byte)iconType, (byte)0);
	}

	public static void AddShowTime(FlatBufferBuilder builder, bool showTime)
	{
		builder.AddBool(4, showTime, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IQuestScheduleTimeLeft> EndIQuestScheduleTimeLeft(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleTimeLeft>(builder.EndTable());
	}

	public IQuestScheduleTimeLeftT UnPack()
	{
		IQuestScheduleTimeLeftT questScheduleTimeLeftT = new IQuestScheduleTimeLeftT();
		UnPackTo(questScheduleTimeLeftT);
		return questScheduleTimeLeftT;
	}

	public void UnPackTo(IQuestScheduleTimeLeftT _o)
	{
		_o.Type = Type;
		_o.TimerType = TimerType;
		_o.TimeLeft = TimeLeft;
		_o.IconType = IconType;
		_o.ShowTime = ShowTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestScheduleTimeLeft> Pack(FlatBufferBuilder builder, IQuestScheduleTimeLeftT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestScheduleTimeLeft(builder, _o.Type, _o.TimerType, _o.TimeLeft, _o.IconType, _o.ShowTime, _o.NullMask);
	}
}
