using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDragInteractPointInteraction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractPointInteractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractPointInteractionType.Drag;
			}
			return (EInteractPointInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DragItemTag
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

	public float CheckDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDragInteractPointInteraction GetRootAsIDragInteractPointInteraction(ByteBuffer _bb)
	{
		return GetRootAsIDragInteractPointInteraction(_bb, default);
	}

	public static IDragInteractPointInteraction GetRootAsIDragInteractPointInteraction(ByteBuffer _bb, IDragInteractPointInteraction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDragInteractPointInteraction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDragInteractPointInteraction> CreateIDragInteractPointInteraction(FlatBufferBuilder builder, EInteractPointInteractionType Type = EInteractPointInteractionType.Drag, int DragItemTag = 0, float CheckDistance = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCheckDistance(builder, CheckDistance);
		AddDragItemTag(builder, DragItemTag);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDragInteractPointInteraction(builder);
	}

	public static void StartIDragInteractPointInteraction(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractPointInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDragItemTag(FlatBufferBuilder builder, int dragItemTag)
	{
		builder.AddInt(1, dragItemTag, 0);
	}

	public static void AddCheckDistance(FlatBufferBuilder builder, float checkDistance)
	{
		builder.AddFloat(2, checkDistance, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDragInteractPointInteraction> EndIDragInteractPointInteraction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDragInteractPointInteraction>(builder.EndTable());
	}

	public IDragInteractPointInteractionT UnPack()
	{
		IDragInteractPointInteractionT dragInteractPointInteractionT = new IDragInteractPointInteractionT();
		UnPackTo(dragInteractPointInteractionT);
		return dragInteractPointInteractionT;
	}

	public void UnPackTo(IDragInteractPointInteractionT _o)
	{
		_o.Type = Type;
		_o.DragItemTag = DragItemTag;
		_o.CheckDistance = CheckDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<IDragInteractPointInteraction> Pack(FlatBufferBuilder builder, IDragInteractPointInteractionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDragInteractPointInteraction(builder, _o.Type, _o.DragItemTag, _o.CheckDistance, _o.NullMask);
	}
}
