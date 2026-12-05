using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckJigsawItemMove : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckJigsawItemMove GetRootAsICheckJigsawItemMove(ByteBuffer _bb)
	{
		return GetRootAsICheckJigsawItemMove(_bb, default);
	}

	public static ICheckJigsawItemMove GetRootAsICheckJigsawItemMove(ByteBuffer _bb, ICheckJigsawItemMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckJigsawItemMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckJigsawItemMove> CreateICheckJigsawItemMove(FlatBufferBuilder builder, ECheckJigsawInfoType Type = ECheckJigsawInfoType.CheckJigsawItemPlaceIndex, int ItemEntityId = 0, ECompare Compare = ECompare.Eq)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddItemEntityId(builder, ItemEntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckJigsawItemMove(builder);
	}

	public static void StartICheckJigsawItemMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckJigsawInfoType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemEntityId(FlatBufferBuilder builder, int itemEntityId)
	{
		builder.AddInt(1, itemEntityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static Offset<ICheckJigsawItemMove> EndICheckJigsawItemMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckJigsawItemMove>(builder.EndTable());
	}

	public ICheckJigsawItemMoveT UnPack()
	{
		ICheckJigsawItemMoveT checkJigsawItemMoveT = new ICheckJigsawItemMoveT();
		UnPackTo(checkJigsawItemMoveT);
		return checkJigsawItemMoveT;
	}

	public void UnPackTo(ICheckJigsawItemMoveT _o)
	{
		_o.Type = Type;
		_o.ItemEntityId = ItemEntityId;
		_o.Compare = Compare;
	}

	public static Offset<ICheckJigsawItemMove> Pack(FlatBufferBuilder builder, ICheckJigsawItemMoveT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckJigsawItemMove(builder, _o.Type, _o.ItemEntityId, _o.Compare);
	}
}
