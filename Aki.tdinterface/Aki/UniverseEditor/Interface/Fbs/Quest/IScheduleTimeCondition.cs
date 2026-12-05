using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IScheduleTimeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBaseTime? StartTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBaseTime? EndTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Day
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IScheduleTimeCondition GetRootAsIScheduleTimeCondition(ByteBuffer _bb)
	{
		return GetRootAsIScheduleTimeCondition(_bb, default);
	}

	public static IScheduleTimeCondition GetRootAsIScheduleTimeCondition(ByteBuffer _bb, IScheduleTimeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScheduleTimeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IScheduleTimeCondition> CreateIScheduleTimeCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<IBaseTime> StartTimeOffset = default(Offset<IBaseTime>), Offset<IBaseTime> EndTimeOffset = default(Offset<IBaseTime>), int Day = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDay(builder, Day);
		AddEndTime(builder, EndTimeOffset);
		AddStartTime(builder, StartTimeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIScheduleTimeCondition(builder);
	}

	public static void StartIScheduleTimeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, Offset<IBaseTime> startTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startTimeOffset.Value, 0);
	}

	public static void AddEndTime(FlatBufferBuilder builder, Offset<IBaseTime> endTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, endTimeOffset.Value, 0);
	}

	public static void AddDay(FlatBufferBuilder builder, int day)
	{
		builder.AddInt(4, day, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IScheduleTimeCondition> EndIScheduleTimeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScheduleTimeCondition>(builder.EndTable());
	}

	public IScheduleTimeConditionT UnPack()
	{
		IScheduleTimeConditionT scheduleTimeConditionT = new IScheduleTimeConditionT();
		UnPackTo(scheduleTimeConditionT);
		return scheduleTimeConditionT;
	}

	public void UnPackTo(IScheduleTimeConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.StartTime = (StartTime.HasValue ? StartTime.Value.UnPack() : null);
		_o.EndTime = (EndTime.HasValue ? EndTime.Value.UnPack() : null);
		_o.Day = Day;
		_o.NullMask = NullMask;
	}

	public static Offset<IScheduleTimeCondition> Pack(FlatBufferBuilder builder, IScheduleTimeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<IBaseTime> startTimeOffset = ((_o.StartTime == null) ? default(Offset<IBaseTime>) : IBaseTime.Pack(builder, _o.StartTime));
		Offset<IBaseTime> endTimeOffset = ((_o.EndTime == null) ? default(Offset<IBaseTime>) : IBaseTime.Pack(builder, _o.EndTime));
		return CreateIScheduleTimeCondition(builder, _o.Type, preConditionsOffset, startTimeOffset, endTimeOffset, _o.Day, _o.NullMask);
	}
}
