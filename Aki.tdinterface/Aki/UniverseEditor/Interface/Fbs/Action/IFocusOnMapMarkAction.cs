using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusOnMapMarkAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFocusOnMapMarkTypeConfig MapMarkTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFocusOnMapMarkTypeConfig.NONE;
			}
			return (TFocusOnMapMarkTypeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFocusOnMapMarkAction GetRootAsIFocusOnMapMarkAction(ByteBuffer _bb)
	{
		return GetRootAsIFocusOnMapMarkAction(_bb, default);
	}

	public static IFocusOnMapMarkAction GetRootAsIFocusOnMapMarkAction(ByteBuffer _bb, IFocusOnMapMarkAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusOnMapMarkAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MapMarkType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFocusOnCustomMapMark MapMarkTypeAsIFocusOnCustomMapMark()
	{
		return this.MapMarkType<IFocusOnCustomMapMark>().Value;
	}

	public IFocusOnQuestMapMark MapMarkTypeAsIFocusOnQuestMapMark()
	{
		return this.MapMarkType<IFocusOnQuestMapMark>().Value;
	}

	public static Offset<IFocusOnMapMarkAction> CreateIFocusOnMapMarkAction(FlatBufferBuilder builder, TFocusOnMapMarkTypeConfig MapMarkType_type = TFocusOnMapMarkTypeConfig.NONE, int MapMarkTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMapMarkType(builder, MapMarkTypeOffset);
		AddMapMarkTypeType(builder, MapMarkType_type);
		return EndIFocusOnMapMarkAction(builder);
	}

	public static void StartIFocusOnMapMarkAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMapMarkTypeType(FlatBufferBuilder builder, TFocusOnMapMarkTypeConfig mapMarkTypeType)
	{
		builder.AddByte(0, (byte)mapMarkTypeType, (byte)0);
	}

	public static void AddMapMarkType(FlatBufferBuilder builder, int mapMarkTypeOffset)
	{
		builder.AddOffset(1, mapMarkTypeOffset, 0);
	}

	public static Offset<IFocusOnMapMarkAction> EndIFocusOnMapMarkAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusOnMapMarkAction>(builder.EndTable());
	}

	public IFocusOnMapMarkActionT UnPack()
	{
		IFocusOnMapMarkActionT focusOnMapMarkActionT = new IFocusOnMapMarkActionT();
		UnPackTo(focusOnMapMarkActionT);
		return focusOnMapMarkActionT;
	}

	public void UnPackTo(IFocusOnMapMarkActionT _o)
	{
		_o.MapMarkType = new TFocusOnMapMarkTypeConfigUnion();
		_o.MapMarkType.Type = MapMarkTypeType;
		switch (MapMarkTypeType)
		{
		case TFocusOnMapMarkTypeConfig.IFocusOnCustomMapMark:
			_o.MapMarkType.Value = (this.MapMarkType<IFocusOnCustomMapMark>().HasValue ? this.MapMarkType<IFocusOnCustomMapMark>().Value.UnPack() : null);
			break;
		case TFocusOnMapMarkTypeConfig.IFocusOnQuestMapMark:
			_o.MapMarkType.Value = (this.MapMarkType<IFocusOnQuestMapMark>().HasValue ? this.MapMarkType<IFocusOnQuestMapMark>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFocusOnMapMarkAction> Pack(FlatBufferBuilder builder, IFocusOnMapMarkActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFocusOnMapMarkTypeConfig mapMarkType_type = ((_o.MapMarkType != null) ? _o.MapMarkType.Type : TFocusOnMapMarkTypeConfig.NONE);
		int mapMarkTypeOffset = ((_o.MapMarkType != null) ? TFocusOnMapMarkTypeConfigUnion.Pack(builder, _o.MapMarkType) : 0);
		return CreateIFocusOnMapMarkAction(builder, mapMarkType_type, mapMarkTypeOffset);
	}
}
