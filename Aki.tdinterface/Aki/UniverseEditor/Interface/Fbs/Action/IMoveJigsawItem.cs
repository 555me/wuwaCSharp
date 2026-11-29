using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveJigsawItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetJigsawItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetJigsawItemType.MoveJigsawItem;
			}
			return (ESetJigsawItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemEntityId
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

	public int FoundationEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IPieceIndex? Destination
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPieceIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveJigsawItem GetRootAsIMoveJigsawItem(ByteBuffer _bb)
	{
		return GetRootAsIMoveJigsawItem(_bb, default);
	}

	public static IMoveJigsawItem GetRootAsIMoveJigsawItem(ByteBuffer _bb, IMoveJigsawItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveJigsawItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveJigsawItem> CreateIMoveJigsawItem(FlatBufferBuilder builder, ESetJigsawItemType Type = ESetJigsawItemType.MoveJigsawItem, int ItemEntityId = 0, int FoundationEntityId = 0, Offset<IPieceIndex> DestinationOffset = default(Offset<IPieceIndex>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDestination(builder, DestinationOffset);
		AddFoundationEntityId(builder, FoundationEntityId);
		AddItemEntityId(builder, ItemEntityId);
		AddType(builder, Type);
		return EndIMoveJigsawItem(builder);
	}

	public static void StartIMoveJigsawItem(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESetJigsawItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemEntityId(FlatBufferBuilder builder, int itemEntityId)
	{
		builder.AddInt(1, itemEntityId, 0);
	}

	public static void AddFoundationEntityId(FlatBufferBuilder builder, int foundationEntityId)
	{
		builder.AddInt(2, foundationEntityId, 0);
	}

	public static void AddDestination(FlatBufferBuilder builder, Offset<IPieceIndex> destinationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, destinationOffset.Value, 0);
	}

	public static Offset<IMoveJigsawItem> EndIMoveJigsawItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveJigsawItem>(builder.EndTable());
	}

	public IMoveJigsawItemT UnPack()
	{
		IMoveJigsawItemT moveJigsawItemT = new IMoveJigsawItemT();
		UnPackTo(moveJigsawItemT);
		return moveJigsawItemT;
	}

	public void UnPackTo(IMoveJigsawItemT _o)
	{
		_o.Type = Type;
		_o.ItemEntityId = ItemEntityId;
		_o.FoundationEntityId = FoundationEntityId;
		_o.Destination = (Destination.HasValue ? Destination.Value.UnPack() : null);
	}

	public static Offset<IMoveJigsawItem> Pack(FlatBufferBuilder builder, IMoveJigsawItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> destinationOffset = ((_o.Destination == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.Destination));
		return CreateIMoveJigsawItem(builder, _o.Type, _o.ItemEntityId, _o.FoundationEntityId, destinationOffset);
	}
}
