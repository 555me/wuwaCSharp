using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int ItemId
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

	public static IDollGrabItem GetRootAsIDollGrabItem(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabItem(_bb, default);
	}

	public static IDollGrabItem GetRootAsIDollGrabItem(ByteBuffer _bb, IDollGrabItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabItem> CreateIDollGrabItem(FlatBufferBuilder builder, int Id = 0, int ItemId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItemId(builder, ItemId);
		AddId(builder, Id);
		return EndIDollGrabItem(builder);
	}

	public static void StartIDollGrabItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static Offset<IDollGrabItem> EndIDollGrabItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabItem>(builder.EndTable());
	}

	public IDollGrabItemT UnPack()
	{
		IDollGrabItemT dollGrabItemT = new IDollGrabItemT();
		UnPackTo(dollGrabItemT);
		return dollGrabItemT;
	}

	public void UnPackTo(IDollGrabItemT _o)
	{
		_o.Id = Id;
		_o.ItemId = ItemId;
	}

	public static Offset<IDollGrabItem> Pack(FlatBufferBuilder builder, IDollGrabItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrabItem(builder, _o.Id, _o.ItemId);
	}
}
