using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IEntityEventCondition : IFlatbufferObject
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

	public bool IsDead
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLocked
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

	public static IEntityEventCondition GetRootAsIEntityEventCondition(ByteBuffer _bb)
	{
		return GetRootAsIEntityEventCondition(_bb, default);
	}

	public static IEntityEventCondition GetRootAsIEntityEventCondition(ByteBuffer _bb, IEntityEventCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityEventCondition __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IEntityEventCondition> CreateIEntityEventCondition(FlatBufferBuilder builder, int EntityId = 0, StringOffset StateOffset = default(StringOffset), bool IsDead = false, bool IsLocked = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddIsLocked(builder, IsLocked);
		AddIsDead(builder, IsDead);
		return EndIEntityEventCondition(builder);
	}

	public static void StartIEntityEventCondition(FlatBufferBuilder builder)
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

	public static void AddIsDead(FlatBufferBuilder builder, bool isDead)
	{
		builder.AddBool(2, isDead, false);
	}

	public static void AddIsLocked(FlatBufferBuilder builder, bool isLocked)
	{
		builder.AddBool(3, isLocked, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityEventCondition> EndIEntityEventCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityEventCondition>(builder.EndTable());
	}

	public IEntityEventConditionT UnPack()
	{
		IEntityEventConditionT entityEventConditionT = new IEntityEventConditionT();
		UnPackTo(entityEventConditionT);
		return entityEventConditionT;
	}

	public void UnPackTo(IEntityEventConditionT _o)
	{
		_o.EntityId = EntityId;
		_o.State = State;
		_o.IsDead = IsDead;
		_o.IsLocked = IsLocked;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityEventCondition> Pack(FlatBufferBuilder builder, IEntityEventConditionT _o)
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
		return CreateIEntityEventCondition(builder, _o.EntityId, stateOffset, _o.IsDead, _o.IsLocked, _o.NullMask);
	}
}
