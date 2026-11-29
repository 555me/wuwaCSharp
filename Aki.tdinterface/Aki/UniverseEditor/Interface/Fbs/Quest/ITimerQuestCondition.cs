using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITimerQuestCondition : IFlatbufferObject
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

	public int Time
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

	public TVarRef VarForTimeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimerType TimerType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ETimerType.CountDownChallenge;
			}
			return (ETimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITimerUiConfig? UiConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITimerUiConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static ITimerQuestCondition GetRootAsITimerQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsITimerQuestCondition(_bb, default);
	}

	public static ITimerQuestCondition GetRootAsITimerQuestCondition(ByteBuffer _bb, ITimerQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimerQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarForTime<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarForTimeAsIConstVarRef()
	{
		return this.VarForTime<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarForTimeAsIGlobalVarRef()
	{
		return this.VarForTime<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarForTimeAsIOtherVarRef()
	{
		return this.VarForTime<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarForTimeAsISelfVarRef()
	{
		return this.VarForTime<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarForTimeAsISystemVarRef()
	{
		return this.VarForTime<ISystemVarRef>().Value;
	}

	public static Offset<ITimerQuestCondition> CreateITimerQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int Time = 0, TVarRef VarForTime_type = TVarRef.NONE, int VarForTimeOffset = 0, ETimerType TimerType = ETimerType.CountDownChallenge, Offset<ITimerUiConfig> UiConfigOffset = default(Offset<ITimerUiConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddUiConfig(builder, UiConfigOffset);
		AddVarForTime(builder, VarForTimeOffset);
		AddTime(builder, Time);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddTimerType(builder, TimerType);
		AddVarForTimeType(builder, VarForTime_type);
		AddType(builder, Type);
		return EndITimerQuestCondition(builder);
	}

	public static void StartITimerQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(2, time, 0);
	}

	public static void AddVarForTimeType(FlatBufferBuilder builder, TVarRef varForTimeType)
	{
		builder.AddByte(3, (byte)varForTimeType, (byte)0);
	}

	public static void AddVarForTime(FlatBufferBuilder builder, int varForTimeOffset)
	{
		builder.AddOffset(4, varForTimeOffset, 0);
	}

	public static void AddTimerType(FlatBufferBuilder builder, ETimerType timerType)
	{
		builder.AddByte(5, (byte)timerType, (byte)0);
	}

	public static void AddUiConfig(FlatBufferBuilder builder, Offset<ITimerUiConfig> uiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, uiConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ITimerQuestCondition> EndITimerQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimerQuestCondition>(builder.EndTable());
	}

	public ITimerQuestConditionT UnPack()
	{
		ITimerQuestConditionT timerQuestConditionT = new ITimerQuestConditionT();
		UnPackTo(timerQuestConditionT);
		return timerQuestConditionT;
	}

	public void UnPackTo(ITimerQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Time = Time;
		_o.VarForTime = new TVarRefUnion();
		_o.VarForTime.Type = VarForTimeType;
		switch (VarForTimeType)
		{
		case TVarRef.IConstVarRef:
			_o.VarForTime.Value = (this.VarForTime<IConstVarRef>().HasValue ? this.VarForTime<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarForTime.Value = (this.VarForTime<IGlobalVarRef>().HasValue ? this.VarForTime<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarForTime.Value = (this.VarForTime<IOtherVarRef>().HasValue ? this.VarForTime<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarForTime.Value = (this.VarForTime<ISelfVarRef>().HasValue ? this.VarForTime<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarForTime.Value = (this.VarForTime<ISystemVarRef>().HasValue ? this.VarForTime<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.TimerType = TimerType;
		_o.UiConfig = (UiConfig.HasValue ? UiConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITimerQuestCondition> Pack(FlatBufferBuilder builder, ITimerQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TVarRef varForTime_type = ((_o.VarForTime != null) ? _o.VarForTime.Type : TVarRef.NONE);
		int varForTimeOffset = ((_o.VarForTime != null) ? TVarRefUnion.Pack(builder, _o.VarForTime) : 0);
		Offset<ITimerUiConfig> uiConfigOffset = ((_o.UiConfig == null) ? default(Offset<ITimerUiConfig>) : ITimerUiConfig.Pack(builder, _o.UiConfig));
		return CreateITimerQuestCondition(builder, _o.Type, preConditionsOffset, _o.Time, varForTime_type, varForTimeOffset, _o.TimerType, uiConfigOffset, _o.NullMask);
	}
}
