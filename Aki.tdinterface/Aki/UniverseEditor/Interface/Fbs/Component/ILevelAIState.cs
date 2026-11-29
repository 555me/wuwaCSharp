using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAIState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateId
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

	public string StateName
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

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelAIBehaviour BehaviourType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TLevelAIBehaviour.NONE;
			}
			return (TLevelAIBehaviour)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelAIState GetRootAsILevelAIState(ByteBuffer _bb)
	{
		return GetRootAsILevelAIState(_bb, default);
	}

	public static ILevelAIState GetRootAsILevelAIState(ByteBuffer _bb, ILevelAIState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAIState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? Behaviour<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractBehaviourActions BehaviourAsIInteractBehaviourActions()
	{
		return this.Behaviour<IInteractBehaviourActions>().Value;
	}

	public ILevelAIBehaviourSpline BehaviourAsILevelAIBehaviourSpline()
	{
		return this.Behaviour<ILevelAIBehaviourSpline>().Value;
	}

	public static Offset<ILevelAIState> CreateILevelAIState(FlatBufferBuilder builder, int StateId = 0, StringOffset StateNameOffset = default(StringOffset), Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TLevelAIBehaviour Behaviour_type = TLevelAIBehaviour.NONE, int BehaviourOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBehaviour(builder, BehaviourOffset);
		AddCondition(builder, ConditionOffset);
		AddStateName(builder, StateNameOffset);
		AddStateId(builder, StateId);
		AddBehaviourType(builder, Behaviour_type);
		return EndILevelAIState(builder);
	}

	public static void StartILevelAIState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(0, stateId, 0);
	}

	public static void AddStateName(FlatBufferBuilder builder, StringOffset stateNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateNameOffset.Value, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionOffset.Value, 0);
	}

	public static void AddBehaviourType(FlatBufferBuilder builder, TLevelAIBehaviour behaviourType)
	{
		builder.AddByte(3, (byte)behaviourType, (byte)0);
	}

	public static void AddBehaviour(FlatBufferBuilder builder, int behaviourOffset)
	{
		builder.AddOffset(4, behaviourOffset, 0);
	}

	public static Offset<ILevelAIState> EndILevelAIState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAIState>(builder.EndTable());
	}

	public ILevelAIStateT UnPack()
	{
		ILevelAIStateT levelAIStateT = new ILevelAIStateT();
		UnPackTo(levelAIStateT);
		return levelAIStateT;
	}

	public void UnPackTo(ILevelAIStateT _o)
	{
		_o.StateId = StateId;
		_o.StateName = StateName;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Behaviour = new TLevelAIBehaviourUnion();
		_o.Behaviour.Type = BehaviourType;
		switch (BehaviourType)
		{
		case TLevelAIBehaviour.IInteractBehaviourActions:
			_o.Behaviour.Value = (this.Behaviour<IInteractBehaviourActions>().HasValue ? this.Behaviour<IInteractBehaviourActions>().Value.UnPack() : null);
			break;
		case TLevelAIBehaviour.ILevelAIBehaviourSpline:
			_o.Behaviour.Value = (this.Behaviour<ILevelAIBehaviourSpline>().HasValue ? this.Behaviour<ILevelAIBehaviourSpline>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILevelAIState> Pack(FlatBufferBuilder builder, ILevelAIStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateNameOffset = ((_o.StateName == null) ? default(StringOffset) : builder.CreateString(_o.StateName));
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TLevelAIBehaviour behaviour_type = ((_o.Behaviour != null) ? _o.Behaviour.Type : TLevelAIBehaviour.NONE);
		int behaviourOffset = ((_o.Behaviour != null) ? TLevelAIBehaviourUnion.Pack(builder, _o.Behaviour) : 0);
		return CreateILevelAIState(builder, _o.StateId, stateNameOffset, conditionOffset, behaviour_type, behaviourOffset);
	}
}
