using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechascoutDragLongPress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechascoutDragType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechascoutDragType.Instant;
			}
			return (EMechascoutDragType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float LongPressDuration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechascoutDragLongPress GetRootAsIMechascoutDragLongPress(ByteBuffer _bb)
	{
		return GetRootAsIMechascoutDragLongPress(_bb, default);
	}

	public static IMechascoutDragLongPress GetRootAsIMechascoutDragLongPress(ByteBuffer _bb, IMechascoutDragLongPress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechascoutDragLongPress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechascoutDragLongPress> CreateIMechascoutDragLongPress(FlatBufferBuilder builder, EMechascoutDragType Type = EMechascoutDragType.Instant, float LongPressDuration = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLongPressDuration(builder, LongPressDuration);
		AddType(builder, Type);
		return EndIMechascoutDragLongPress(builder);
	}

	public static void StartIMechascoutDragLongPress(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMechascoutDragType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLongPressDuration(FlatBufferBuilder builder, float longPressDuration)
	{
		builder.AddFloat(1, longPressDuration, 0.0);
	}

	public static Offset<IMechascoutDragLongPress> EndIMechascoutDragLongPress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechascoutDragLongPress>(builder.EndTable());
	}

	public IMechascoutDragLongPressT UnPack()
	{
		IMechascoutDragLongPressT mechascoutDragLongPressT = new IMechascoutDragLongPressT();
		UnPackTo(mechascoutDragLongPressT);
		return mechascoutDragLongPressT;
	}

	public void UnPackTo(IMechascoutDragLongPressT _o)
	{
		_o.Type = Type;
		_o.LongPressDuration = LongPressDuration;
	}

	public static Offset<IMechascoutDragLongPress> Pack(FlatBufferBuilder builder, IMechascoutDragLongPressT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechascoutDragLongPress(builder, _o.Type, _o.LongPressDuration);
	}
}
