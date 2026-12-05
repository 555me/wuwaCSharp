using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabStandbyPoolItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int UniqueId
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

	public static IDollGrabStandbyPoolItem GetRootAsIDollGrabStandbyPoolItem(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabStandbyPoolItem(_bb, default);
	}

	public static IDollGrabStandbyPoolItem GetRootAsIDollGrabStandbyPoolItem(ByteBuffer _bb, IDollGrabStandbyPoolItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabStandbyPoolItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabStandbyPoolItem> CreateIDollGrabStandbyPoolItem(FlatBufferBuilder builder, int UniqueId = 0, int ItemId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItemId(builder, ItemId);
		AddUniqueId(builder, UniqueId);
		return EndIDollGrabStandbyPoolItem(builder);
	}

	public static void StartIDollGrabStandbyPoolItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUniqueId(FlatBufferBuilder builder, int uniqueId)
	{
		builder.AddInt(0, uniqueId, 0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static Offset<IDollGrabStandbyPoolItem> EndIDollGrabStandbyPoolItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabStandbyPoolItem>(builder.EndTable());
	}

	public IDollGrabStandbyPoolItemT UnPack()
	{
		IDollGrabStandbyPoolItemT dollGrabStandbyPoolItemT = new IDollGrabStandbyPoolItemT();
		UnPackTo(dollGrabStandbyPoolItemT);
		return dollGrabStandbyPoolItemT;
	}

	public void UnPackTo(IDollGrabStandbyPoolItemT _o)
	{
		_o.UniqueId = UniqueId;
		_o.ItemId = ItemId;
	}

	public static Offset<IDollGrabStandbyPoolItem> Pack(FlatBufferBuilder builder, IDollGrabStandbyPoolItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrabStandbyPoolItem(builder, _o.UniqueId, _o.ItemId);
	}
}
