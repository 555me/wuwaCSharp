using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeEntityStateDirectly : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeEntityState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeEntityState.Directly;
			}
			return (EChangeEntityState)__p.bb.Get(num + __p.bb_pos);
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

	public string State
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool DelayChange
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

	public static IChangeEntityStateDirectly GetRootAsIChangeEntityStateDirectly(ByteBuffer _bb)
	{
		return GetRootAsIChangeEntityStateDirectly(_bb, default);
	}

	public static IChangeEntityStateDirectly GetRootAsIChangeEntityStateDirectly(ByteBuffer _bb, IChangeEntityStateDirectly obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeEntityStateDirectly __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IChangeEntityStateDirectly> CreateIChangeEntityStateDirectly(FlatBufferBuilder builder, EChangeEntityState Type = EChangeEntityState.Directly, int EntityId = 0, StringOffset StateOffset = default(StringOffset), bool DelayChange = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddDelayChange(builder, DelayChange);
		AddType(builder, Type);
		return EndIChangeEntityStateDirectly(builder);
	}

	public static void StartIChangeEntityStateDirectly(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeEntityState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stateOffset.Value, 0);
	}

	public static void AddDelayChange(FlatBufferBuilder builder, bool delayChange)
	{
		builder.AddBool(3, delayChange, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IChangeEntityStateDirectly> EndIChangeEntityStateDirectly(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeEntityStateDirectly>(builder.EndTable());
	}

	public IChangeEntityStateDirectlyT UnPack()
	{
		IChangeEntityStateDirectlyT changeEntityStateDirectlyT = new IChangeEntityStateDirectlyT();
		UnPackTo(changeEntityStateDirectlyT);
		return changeEntityStateDirectlyT;
	}

	public void UnPackTo(IChangeEntityStateDirectlyT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.State = State;
		_o.DelayChange = DelayChange;
		_o.NullMask = NullMask;
	}

	public static Offset<IChangeEntityStateDirectly> Pack(FlatBufferBuilder builder, IChangeEntityStateDirectlyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIChangeEntityStateDirectly(builder, _o.Type, _o.EntityId, stateOffset, _o.DelayChange, _o.NullMask);
	}
}
