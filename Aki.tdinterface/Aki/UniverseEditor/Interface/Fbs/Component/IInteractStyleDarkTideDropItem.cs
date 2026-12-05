using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractStyleDarkTideDropItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractStyleType.Panorama;
			}
			return (EInteractStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TDarkTideDropItem DropItemTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDarkTideDropItem.NONE;
			}
			return (TDarkTideDropItem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractStyleDarkTideDropItem GetRootAsIInteractStyleDarkTideDropItem(ByteBuffer _bb)
	{
		return GetRootAsIInteractStyleDarkTideDropItem(_bb, default);
	}

	public static IInteractStyleDarkTideDropItem GetRootAsIInteractStyleDarkTideDropItem(ByteBuffer _bb, IInteractStyleDarkTideDropItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractStyleDarkTideDropItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DropItemType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDarkTideDropItemItem DropItemTypeAsIDarkTideDropItemItem()
	{
		return this.DropItemType<IDarkTideDropItemItem>().Value;
	}

	public IDarkTideDropItemPhantom DropItemTypeAsIDarkTideDropItemPhantom()
	{
		return this.DropItemType<IDarkTideDropItemPhantom>().Value;
	}

	public IDarkTideDropItemWeapon DropItemTypeAsIDarkTideDropItemWeapon()
	{
		return this.DropItemType<IDarkTideDropItemWeapon>().Value;
	}

	public static Offset<IInteractStyleDarkTideDropItem> CreateIInteractStyleDarkTideDropItem(FlatBufferBuilder builder, EInteractStyleType Type = EInteractStyleType.Panorama, TDarkTideDropItem DropItemType_type = TDarkTideDropItem.NONE, int DropItemTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDropItemType(builder, DropItemTypeOffset);
		AddDropItemTypeType(builder, DropItemType_type);
		AddType(builder, Type);
		return EndIInteractStyleDarkTideDropItem(builder);
	}

	public static void StartIInteractStyleDarkTideDropItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDropItemTypeType(FlatBufferBuilder builder, TDarkTideDropItem dropItemTypeType)
	{
		builder.AddByte(1, (byte)dropItemTypeType, (byte)0);
	}

	public static void AddDropItemType(FlatBufferBuilder builder, int dropItemTypeOffset)
	{
		builder.AddOffset(2, dropItemTypeOffset, 0);
	}

	public static Offset<IInteractStyleDarkTideDropItem> EndIInteractStyleDarkTideDropItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractStyleDarkTideDropItem>(builder.EndTable());
	}

	public IInteractStyleDarkTideDropItemT UnPack()
	{
		IInteractStyleDarkTideDropItemT interactStyleDarkTideDropItemT = new IInteractStyleDarkTideDropItemT();
		UnPackTo(interactStyleDarkTideDropItemT);
		return interactStyleDarkTideDropItemT;
	}

	public void UnPackTo(IInteractStyleDarkTideDropItemT _o)
	{
		_o.Type = Type;
		_o.DropItemType = new TDarkTideDropItemUnion();
		_o.DropItemType.Type = DropItemTypeType;
		switch (DropItemTypeType)
		{
		case TDarkTideDropItem.IDarkTideDropItemItem:
			_o.DropItemType.Value = (this.DropItemType<IDarkTideDropItemItem>().HasValue ? this.DropItemType<IDarkTideDropItemItem>().Value.UnPack() : null);
			break;
		case TDarkTideDropItem.IDarkTideDropItemPhantom:
			_o.DropItemType.Value = (this.DropItemType<IDarkTideDropItemPhantom>().HasValue ? this.DropItemType<IDarkTideDropItemPhantom>().Value.UnPack() : null);
			break;
		case TDarkTideDropItem.IDarkTideDropItemWeapon:
			_o.DropItemType.Value = (this.DropItemType<IDarkTideDropItemWeapon>().HasValue ? this.DropItemType<IDarkTideDropItemWeapon>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IInteractStyleDarkTideDropItem> Pack(FlatBufferBuilder builder, IInteractStyleDarkTideDropItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TDarkTideDropItem dropItemType_type = ((_o.DropItemType != null) ? _o.DropItemType.Type : TDarkTideDropItem.NONE);
		int dropItemTypeOffset = ((_o.DropItemType != null) ? TDarkTideDropItemUnion.Pack(builder, _o.DropItemType) : 0);
		return CreateIInteractStyleDarkTideDropItem(builder, _o.Type, dropItemType_type, dropItemTypeOffset);
	}
}
