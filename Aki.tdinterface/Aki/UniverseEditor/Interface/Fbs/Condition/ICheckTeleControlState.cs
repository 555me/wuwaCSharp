using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTeleControlState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public ECompare CompareType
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

	public ETeleControlState State
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ETeleControlState.Hold;
			}
			return (ETeleControlState)__p.bb.Get(num + __p.bb_pos);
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

	public static ICheckTeleControlState GetRootAsICheckTeleControlState(ByteBuffer _bb)
	{
		return GetRootAsICheckTeleControlState(_bb, default);
	}

	public static ICheckTeleControlState GetRootAsICheckTeleControlState(ByteBuffer _bb, ICheckTeleControlState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTeleControlState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckTeleControlState> CreateICheckTeleControlState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, ECompare CompareType = ECompare.Eq, ETeleControlState State = ETeleControlState.Hold, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddState(builder, State);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndICheckTeleControlState(builder);
	}

	public static void StartICheckTeleControlState(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, ECompare compareType)
	{
		builder.AddByte(2, (byte)compareType, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, ETeleControlState state)
	{
		builder.AddByte(3, (byte)state, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICheckTeleControlState> EndICheckTeleControlState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTeleControlState>(builder.EndTable());
	}

	public ICheckTeleControlStateT UnPack()
	{
		ICheckTeleControlStateT checkTeleControlStateT = new ICheckTeleControlStateT();
		UnPackTo(checkTeleControlStateT);
		return checkTeleControlStateT;
	}

	public void UnPackTo(ICheckTeleControlStateT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.CompareType = CompareType;
		_o.State = State;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckTeleControlState> Pack(FlatBufferBuilder builder, ICheckTeleControlStateT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckTeleControlState(builder, _o.Type, _o.EntityId, _o.CompareType, _o.State, _o.NullMask);
	}
}
