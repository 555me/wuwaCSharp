using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReduceTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeTimerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeTimerType.Add;
			}
			return (EChangeTimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Time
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

	public TVarRef VarForTimeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IChangeTimerUiConfig? UiConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeTimerUiConfig).__assign(num + __p.bb_pos, __p.bb);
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

	public static IReduceTime GetRootAsIReduceTime(ByteBuffer _bb)
	{
		return GetRootAsIReduceTime(_bb, default);
	}

	public static IReduceTime GetRootAsIReduceTime(ByteBuffer _bb, IReduceTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReduceTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarForTime<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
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

	public static Offset<IReduceTime> CreateIReduceTime(FlatBufferBuilder builder, EChangeTimerType Type = EChangeTimerType.Add, int Time = 0, TVarRef VarForTime_type = TVarRef.NONE, int VarForTimeOffset = 0, IChangeTimerUiConfigT UiConfig = null, byte NullMask = 0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddUiConfig(builder, IChangeTimerUiConfig.Pack(builder, UiConfig));
		AddVarForTime(builder, VarForTimeOffset);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		AddVarForTimeType(builder, VarForTime_type);
		AddType(builder, Type);
		return EndIReduceTime(builder);
	}

	public static void StartIReduceTime(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeTimerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(1, time, 0);
	}

	public static void AddVarForTimeType(FlatBufferBuilder builder, TVarRef varForTimeType)
	{
		builder.AddByte(2, (byte)varForTimeType, (byte)0);
	}

	public static void AddVarForTime(FlatBufferBuilder builder, int varForTimeOffset)
	{
		builder.AddOffset(3, varForTimeOffset, 0);
	}

	public static void AddUiConfig(FlatBufferBuilder builder, Offset<IChangeTimerUiConfig> uiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(4, uiConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IReduceTime> EndIReduceTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReduceTime>(builder.EndTable());
	}

	public IReduceTimeT UnPack()
	{
		IReduceTimeT reduceTimeT = new IReduceTimeT();
		UnPackTo(reduceTimeT);
		return reduceTimeT;
	}

	public void UnPackTo(IReduceTimeT _o)
	{
		_o.Type = Type;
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
		_o.UiConfig = (UiConfig.HasValue ? UiConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IReduceTime> Pack(FlatBufferBuilder builder, IReduceTimeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef varForTime_type = ((_o.VarForTime != null) ? _o.VarForTime.Type : TVarRef.NONE);
		int varForTimeOffset = ((_o.VarForTime != null) ? TVarRefUnion.Pack(builder, _o.VarForTime) : 0);
		return CreateIReduceTime(builder, _o.Type, _o.Time, varForTime_type, varForTimeOffset, _o.UiConfig, _o.NullMask);
	}
}
