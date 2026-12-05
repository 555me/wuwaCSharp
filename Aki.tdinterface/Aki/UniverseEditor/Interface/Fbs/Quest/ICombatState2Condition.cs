using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICombatState2Condition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public string State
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDetectTarget DetectTarget
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDetectTarget.ControlledRole;
			}
			return (EDetectTarget)__p.bb.Get(num + __p.bb_pos);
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

	public static ICombatState2Condition GetRootAsICombatState2Condition(ByteBuffer _bb)
	{
		return GetRootAsICombatState2Condition(_bb, default);
	}

	public static ICombatState2Condition GetRootAsICombatState2Condition(ByteBuffer _bb, ICombatState2Condition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICombatState2Condition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICombatState2Condition> CreateICombatState2Condition(FlatBufferBuilder builder, int EntityId = 0, StringOffset StateOffset = default(StringOffset), ECompare Compare = ECompare.Eq, EDetectTarget DetectTarget = EDetectTarget.ControlledRole, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddDetectTarget(builder, DetectTarget);
		AddCompare(builder, Compare);
		return EndICombatState2Condition(builder);
	}

	public static void StartICombatState2Condition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddDetectTarget(FlatBufferBuilder builder, EDetectTarget detectTarget)
	{
		builder.AddByte(3, (byte)detectTarget, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICombatState2Condition> EndICombatState2Condition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICombatState2Condition>(builder.EndTable());
	}

	public ICombatState2ConditionT UnPack()
	{
		ICombatState2ConditionT combatState2ConditionT = new ICombatState2ConditionT();
		UnPackTo(combatState2ConditionT);
		return combatState2ConditionT;
	}

	public void UnPackTo(ICombatState2ConditionT _o)
	{
		_o.EntityId = EntityId;
		_o.State = State;
		_o.Compare = Compare;
		_o.DetectTarget = DetectTarget;
		_o.NullMask = NullMask;
	}

	public static Offset<ICombatState2Condition> Pack(FlatBufferBuilder builder, ICombatState2ConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateICombatState2Condition(builder, _o.EntityId, stateOffset, _o.Compare, _o.DetectTarget, _o.NullMask);
	}
}
