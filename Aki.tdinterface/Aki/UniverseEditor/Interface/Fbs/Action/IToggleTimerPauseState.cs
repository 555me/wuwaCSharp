using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleTimerPauseState : IFlatbufferObject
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

	public bool IsPause
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleTimerPauseState GetRootAsIToggleTimerPauseState(ByteBuffer _bb)
	{
		return GetRootAsIToggleTimerPauseState(_bb, default);
	}

	public static IToggleTimerPauseState GetRootAsIToggleTimerPauseState(ByteBuffer _bb, IToggleTimerPauseState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleTimerPauseState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleTimerPauseState> CreateIToggleTimerPauseState(FlatBufferBuilder builder, ETimerType TimerType = ETimerType.CountDownChallenge, bool IsPause = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsPause(builder, IsPause);
		AddTimerType(builder, TimerType);
		return EndIToggleTimerPauseState(builder);
	}

	public static void StartIToggleTimerPauseState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTimerType(FlatBufferBuilder builder, ETimerType timerType)
	{
		builder.AddByte(0, (byte)timerType, (byte)0);
	}

	public static void AddIsPause(FlatBufferBuilder builder, bool isPause)
	{
		builder.AddBool(1, isPause, false);
	}

	public static Offset<IToggleTimerPauseState> EndIToggleTimerPauseState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleTimerPauseState>(builder.EndTable());
	}

	public IToggleTimerPauseStateT UnPack()
	{
		IToggleTimerPauseStateT toggleTimerPauseStateT = new IToggleTimerPauseStateT();
		UnPackTo(toggleTimerPauseStateT);
		return toggleTimerPauseStateT;
	}

	public void UnPackTo(IToggleTimerPauseStateT _o)
	{
		_o.TimerType = TimerType;
		_o.IsPause = IsPause;
	}

	public static Offset<IToggleTimerPauseState> Pack(FlatBufferBuilder builder, IToggleTimerPauseStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleTimerPauseState(builder, _o.TimerType, _o.IsPause);
	}
}
