using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemId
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

	public int Count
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IItemData GetRootAsIItemData(ByteBuffer _bb)
	{
		return GetRootAsIItemData(_bb, default);
	}

	public static IItemData GetRootAsIItemData(ByteBuffer _bb, IItemData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IItemData> CreateIItemData(FlatBufferBuilder builder, int ItemId = 0, int Count = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCount(builder, Count);
		AddItemId(builder, ItemId);
		return EndIItemData(builder);
	}

	public static void StartIItemData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(0, itemId, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static Offset<IItemData> EndIItemData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemData>(builder.EndTable());
	}

	public IItemDataT UnPack()
	{
		IItemDataT itemDataT = new IItemDataT();
		UnPackTo(itemDataT);
		return itemDataT;
	}

	public void UnPackTo(IItemDataT _o)
	{
		_o.ItemId = ItemId;
		_o.Count = Count;
	}

	public static Offset<IItemData> Pack(FlatBufferBuilder builder, IItemDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIItemData(builder, _o.ItemId, _o.Count);
	}
}
