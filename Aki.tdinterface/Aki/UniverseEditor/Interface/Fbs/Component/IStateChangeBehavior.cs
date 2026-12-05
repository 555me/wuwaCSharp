using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateChangeBehavior : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ActionLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDelayChangeState? DelayChangeState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDelayChangeState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool PendingConditionAvailable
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

	public int ConditionActionLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static IStateChangeBehavior GetRootAsIStateChangeBehavior(ByteBuffer _bb)
	{
		return GetRootAsIStateChangeBehavior(_bb, default);
	}

	public static IStateChangeBehavior GetRootAsIStateChangeBehavior(ByteBuffer _bb, IStateChangeBehavior obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateChangeBehavior __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IActionInfo? Action(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IConditionAction? ConditionAction(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IStateChangeBehavior> CreateIStateChangeBehavior(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), VectorOffset ActionOffset = default(VectorOffset), Offset<IDelayChangeState> DelayChangeStateOffset = default(Offset<IDelayChangeState>), bool PendingConditionAvailable = false, VectorOffset ConditionActionOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddConditionAction(builder, ConditionActionOffset);
		AddDelayChangeState(builder, DelayChangeStateOffset);
		AddAction(builder, ActionOffset);
		AddState(builder, StateOffset);
		AddNullMask(builder, NullMask);
		AddPendingConditionAvailable(builder, PendingConditionAvailable);
		return EndIStateChangeBehavior(builder);
	}

	public static void StartIStateChangeBehavior(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddAction(FlatBufferBuilder builder, VectorOffset actionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionOffset.Value, 0);
	}

	public static VectorOffset CreateActionVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDelayChangeState(FlatBufferBuilder builder, Offset<IDelayChangeState> delayChangeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, delayChangeStateOffset.Value, 0);
	}

	public static void AddPendingConditionAvailable(FlatBufferBuilder builder, bool pendingConditionAvailable)
	{
		builder.AddBool(3, pendingConditionAvailable, false);
	}

	public static void AddConditionAction(FlatBufferBuilder builder, VectorOffset conditionActionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionActionOffset.Value, 0);
	}

	public static VectorOffset CreateConditionActionVector(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionVectorBlock(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionActionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IStateChangeBehavior> EndIStateChangeBehavior(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateChangeBehavior>(builder.EndTable());
	}

	public IStateChangeBehaviorT UnPack()
	{
		IStateChangeBehaviorT stateChangeBehaviorT = new IStateChangeBehaviorT();
		UnPackTo(stateChangeBehaviorT);
		return stateChangeBehaviorT;
	}

	public void UnPackTo(IStateChangeBehaviorT _o)
	{
		_o.State = State;
		_o.Action = new List<IActionInfoT>();
		for (int i = 0; i < ActionLength; i++)
		{
			_o.Action.Add(Action(i).HasValue ? Action(i).Value.UnPack() : null);
		}
		_o.DelayChangeState = (DelayChangeState.HasValue ? DelayChangeState.Value.UnPack() : null);
		_o.PendingConditionAvailable = PendingConditionAvailable;
		_o.ConditionAction = new List<IConditionActionT>();
		for (int j = 0; j < ConditionActionLength; j++)
		{
			_o.ConditionAction.Add(ConditionAction(j).HasValue ? ConditionAction(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IStateChangeBehavior> Pack(FlatBufferBuilder builder, IStateChangeBehaviorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		VectorOffset actionOffset = default;
		if (_o.Action != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Action.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Action[i]);
			}
			actionOffset = CreateActionVector(builder, array);
		}
		Offset<IDelayChangeState> delayChangeStateOffset = ((_o.DelayChangeState == null) ? default(Offset<IDelayChangeState>) : IDelayChangeState.Pack(builder, _o.DelayChangeState));
		VectorOffset conditionActionOffset = default;
		if (_o.ConditionAction != null)
		{
			Offset<IConditionAction>[] array2 = new Offset<IConditionAction>[_o.ConditionAction.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionAction.Pack(builder, _o.ConditionAction[j]);
			}
			conditionActionOffset = CreateConditionActionVector(builder, array2);
		}
		return CreateIStateChangeBehavior(builder, stateOffset, actionOffset, delayChangeStateOffset, _o.PendingConditionAvailable, conditionActionOffset, _o.NullMask);
	}
}
