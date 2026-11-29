using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTimer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimerType TimerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimerType.CountDownChallenge;
			}
			return (ETimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TChangeTimer ChangeTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TChangeTimer.NONE;
			}
			return (TChangeTimer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeTimer GetRootAsIChangeTimer(ByteBuffer _bb)
	{
		return GetRootAsIChangeTimer(_bb, default);
	}

	public static IChangeTimer GetRootAsIChangeTimer(ByteBuffer _bb, IChangeTimer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTimer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ChangeType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddTime ChangeTypeAsIAddTime()
	{
		return this.ChangeType<IAddTime>().Value;
	}

	public IReduceTime ChangeTypeAsIReduceTime()
	{
		return this.ChangeType<IReduceTime>().Value;
	}

	public ISetTime ChangeTypeAsISetTime()
	{
		return this.ChangeType<ISetTime>().Value;
	}

	public static Offset<IChangeTimer> CreateIChangeTimer(FlatBufferBuilder builder, ETimerType TimerType = ETimerType.CountDownChallenge, TChangeTimer ChangeType_type = TChangeTimer.NONE, int ChangeTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChangeType(builder, ChangeTypeOffset);
		AddChangeTypeType(builder, ChangeType_type);
		AddTimerType(builder, TimerType);
		return EndIChangeTimer(builder);
	}

	public static void StartIChangeTimer(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTimerType(FlatBufferBuilder builder, ETimerType timerType)
	{
		builder.AddByte(0, (byte)timerType, (byte)0);
	}

	public static void AddChangeTypeType(FlatBufferBuilder builder, TChangeTimer changeTypeType)
	{
		builder.AddByte(1, (byte)changeTypeType, (byte)0);
	}

	public static void AddChangeType(FlatBufferBuilder builder, int changeTypeOffset)
	{
		builder.AddOffset(2, changeTypeOffset, 0);
	}

	public static Offset<IChangeTimer> EndIChangeTimer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeTimer>(builder.EndTable());
	}

	public IChangeTimerT UnPack()
	{
		IChangeTimerT changeTimerT = new IChangeTimerT();
		UnPackTo(changeTimerT);
		return changeTimerT;
	}

	public void UnPackTo(IChangeTimerT _o)
	{
		_o.TimerType = TimerType;
		_o.ChangeType = new TChangeTimerUnion();
		_o.ChangeType.Type = ChangeTypeType;
		switch (ChangeTypeType)
		{
		case TChangeTimer.IAddTime:
			_o.ChangeType.Value = (this.ChangeType<IAddTime>().HasValue ? this.ChangeType<IAddTime>().Value.UnPack() : null);
			break;
		case TChangeTimer.IReduceTime:
			_o.ChangeType.Value = (this.ChangeType<IReduceTime>().HasValue ? this.ChangeType<IReduceTime>().Value.UnPack() : null);
			break;
		case TChangeTimer.ISetTime:
			_o.ChangeType.Value = (this.ChangeType<ISetTime>().HasValue ? this.ChangeType<ISetTime>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IChangeTimer> Pack(FlatBufferBuilder builder, IChangeTimerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TChangeTimer changeType_type = ((_o.ChangeType != null) ? _o.ChangeType.Type : TChangeTimer.NONE);
		int changeTypeOffset = ((_o.ChangeType != null) ? TChangeTimerUnion.Pack(builder, _o.ChangeType) : 0);
		return CreateIChangeTimer(builder, _o.TimerType, changeType_type, changeTypeOffset);
	}
}
