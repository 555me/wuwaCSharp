using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckJigsawItemPlaceIndex : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckJigsawInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckJigsawInfoType.CheckJigsawItemPlaceIndex;
			}
			return (ECheckJigsawInfoType)__p.bb.Get(num + __p.bb_pos);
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

	public IPieceIndex? PlaceIndex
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckJigsawItemPlaceIndex GetRootAsICheckJigsawItemPlaceIndex(ByteBuffer _bb)
	{
		return GetRootAsICheckJigsawItemPlaceIndex(_bb, default);
	}

	public static ICheckJigsawItemPlaceIndex GetRootAsICheckJigsawItemPlaceIndex(ByteBuffer _bb, ICheckJigsawItemPlaceIndex obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckJigsawItemPlaceIndex __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckJigsawItemPlaceIndex> CreateICheckJigsawItemPlaceIndex(FlatBufferBuilder builder, ECheckJigsawInfoType Type = ECheckJigsawInfoType.CheckJigsawItemPlaceIndex, int ItemEntityId = 0, int FoundationEntityId = 0, Offset<IPieceIndex> PlaceIndexOffset = default(Offset<IPieceIndex>), ECompare Compare = ECompare.Eq)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPlaceIndex(builder, PlaceIndexOffset);
		AddFoundationEntityId(builder, FoundationEntityId);
		AddItemEntityId(builder, ItemEntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckJigsawItemPlaceIndex(builder);
	}

	public static void StartICheckJigsawItemPlaceIndex(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckJigsawInfoType type)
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

	public static void AddPlaceIndex(FlatBufferBuilder builder, Offset<IPieceIndex> placeIndexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, placeIndexOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(4, (byte)compare, (byte)0);
	}

	public static Offset<ICheckJigsawItemPlaceIndex> EndICheckJigsawItemPlaceIndex(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckJigsawItemPlaceIndex>(builder.EndTable());
	}

	public ICheckJigsawItemPlaceIndexT UnPack()
	{
		ICheckJigsawItemPlaceIndexT checkJigsawItemPlaceIndexT = new ICheckJigsawItemPlaceIndexT();
		UnPackTo(checkJigsawItemPlaceIndexT);
		return checkJigsawItemPlaceIndexT;
	}

	public void UnPackTo(ICheckJigsawItemPlaceIndexT _o)
	{
		_o.Type = Type;
		_o.ItemEntityId = ItemEntityId;
		_o.FoundationEntityId = FoundationEntityId;
		_o.PlaceIndex = (PlaceIndex.HasValue ? PlaceIndex.Value.UnPack() : null);
		_o.Compare = Compare;
	}

	public static Offset<ICheckJigsawItemPlaceIndex> Pack(FlatBufferBuilder builder, ICheckJigsawItemPlaceIndexT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> placeIndexOffset = ((_o.PlaceIndex == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.PlaceIndex));
		return CreateICheckJigsawItemPlaceIndex(builder, _o.Type, _o.ItemEntityId, _o.FoundationEntityId, placeIndexOffset, _o.Compare);
	}
}
