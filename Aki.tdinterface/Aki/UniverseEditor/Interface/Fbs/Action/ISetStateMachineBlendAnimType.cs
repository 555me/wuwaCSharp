using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetStateMachineBlendAnimType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlendAnimType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlendAnimType.StateMachine;
			}
			return (EBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBlendAnimState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EBlendAnimState.CombatIdle;
			}
			return (EBlendAnimState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetStateMachineBlendAnimType GetRootAsISetStateMachineBlendAnimType(ByteBuffer _bb)
	{
		return GetRootAsISetStateMachineBlendAnimType(_bb, default);
	}

	public static ISetStateMachineBlendAnimType GetRootAsISetStateMachineBlendAnimType(ByteBuffer _bb, ISetStateMachineBlendAnimType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetStateMachineBlendAnimType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetStateMachineBlendAnimType> CreateISetStateMachineBlendAnimType(FlatBufferBuilder builder, EBlendAnimType Type = EBlendAnimType.StateMachine, EBlendAnimState State = EBlendAnimState.CombatIdle)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, State);
		AddType(builder, Type);
		return EndISetStateMachineBlendAnimType(builder);
	}

	public static void StartISetStateMachineBlendAnimType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBlendAnimType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, EBlendAnimState state)
	{
		builder.AddByte(1, (byte)state, (byte)0);
	}

	public static Offset<ISetStateMachineBlendAnimType> EndISetStateMachineBlendAnimType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetStateMachineBlendAnimType>(builder.EndTable());
	}

	public ISetStateMachineBlendAnimTypeT UnPack()
	{
		ISetStateMachineBlendAnimTypeT setStateMachineBlendAnimTypeT = new ISetStateMachineBlendAnimTypeT();
		UnPackTo(setStateMachineBlendAnimTypeT);
		return setStateMachineBlendAnimTypeT;
	}

	public void UnPackTo(ISetStateMachineBlendAnimTypeT _o)
	{
		_o.Type = Type;
		_o.State = State;
	}

	public static Offset<ISetStateMachineBlendAnimType> Pack(FlatBufferBuilder builder, ISetStateMachineBlendAnimTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetStateMachineBlendAnimType(builder, _o.Type, _o.State);
	}
}
