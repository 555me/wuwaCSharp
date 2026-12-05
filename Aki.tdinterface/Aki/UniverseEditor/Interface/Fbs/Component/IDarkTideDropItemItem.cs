using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDarkTideDropItemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideDropItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideDropItemType.Item;
			}
			return (EDarkTideDropItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideDropItemItem GetRootAsIDarkTideDropItemItem(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideDropItemItem(_bb, default);
	}

	public static IDarkTideDropItemItem GetRootAsIDarkTideDropItemItem(ByteBuffer _bb, IDarkTideDropItemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideDropItemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideDropItemItem> CreateIDarkTideDropItemItem(FlatBufferBuilder builder, EDarkTideDropItemType Type = EDarkTideDropItemType.Item)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideDropItemItem(builder);
	}

	public static void StartIDarkTideDropItemItem(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideDropItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideDropItemItem> EndIDarkTideDropItemItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideDropItemItem>(builder.EndTable());
	}

	public IDarkTideDropItemItemT UnPack()
	{
		IDarkTideDropItemItemT darkTideDropItemItemT = new IDarkTideDropItemItemT();
		UnPackTo(darkTideDropItemItemT);
		return darkTideDropItemItemT;
	}

	public void UnPackTo(IDarkTideDropItemItemT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideDropItemItem> Pack(FlatBufferBuilder builder, IDarkTideDropItemItemT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideDropItemItem(builder, _o.Type);
	}
}
