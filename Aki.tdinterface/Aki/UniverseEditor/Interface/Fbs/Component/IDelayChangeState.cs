using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDelayChangeState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Time
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string NewState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVarInterval? DelayInterval
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVarInterval).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool WaitActionGroupEnd
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IDelayChangeState GetRootAsIDelayChangeState(ByteBuffer _bb)
	{
		return GetRootAsIDelayChangeState(_bb, default);
	}

	public static IDelayChangeState GetRootAsIDelayChangeState(ByteBuffer _bb, IDelayChangeState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDelayChangeState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNewStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNewStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IDelayChangeState> CreateIDelayChangeState(FlatBufferBuilder builder, float Time = 0f, StringOffset NewStateOffset = default(StringOffset), Offset<IVarInterval> DelayIntervalOffset = default(Offset<IVarInterval>), bool WaitActionGroupEnd = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDelayInterval(builder, DelayIntervalOffset);
		AddNewState(builder, NewStateOffset);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		AddWaitActionGroupEnd(builder, WaitActionGroupEnd);
		return EndIDelayChangeState(builder);
	}

	public static void StartIDelayChangeState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(0, time, 0.0);
	}

	public static void AddNewState(FlatBufferBuilder builder, StringOffset newStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, newStateOffset.Value, 0);
	}

	public static void AddDelayInterval(FlatBufferBuilder builder, Offset<IVarInterval> delayIntervalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, delayIntervalOffset.Value, 0);
	}

	public static void AddWaitActionGroupEnd(FlatBufferBuilder builder, bool waitActionGroupEnd)
	{
		builder.AddBool(3, waitActionGroupEnd, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IDelayChangeState> EndIDelayChangeState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDelayChangeState>(builder.EndTable());
	}

	public IDelayChangeStateT UnPack()
	{
		IDelayChangeStateT delayChangeStateT = new IDelayChangeStateT();
		UnPackTo(delayChangeStateT);
		return delayChangeStateT;
	}

	public void UnPackTo(IDelayChangeStateT _o)
	{
		_o.Time = Time;
		_o.NewState = NewState;
		_o.DelayInterval = (DelayInterval.HasValue ? DelayInterval.Value.UnPack() : null);
		_o.WaitActionGroupEnd = WaitActionGroupEnd;
		_o.NullMask = NullMask;
	}

	public static Offset<IDelayChangeState> Pack(FlatBufferBuilder builder, IDelayChangeStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset newStateOffset = ((_o.NewState == null) ? default(StringOffset) : builder.CreateString(_o.NewState));
		Offset<IVarInterval> delayIntervalOffset = ((_o.DelayInterval == null) ? default(Offset<IVarInterval>) : IVarInterval.Pack(builder, _o.DelayInterval));
		return CreateIDelayChangeState(builder, _o.Time, newStateOffset, delayIntervalOffset, _o.WaitActionGroupEnd, _o.NullMask);
	}
}
