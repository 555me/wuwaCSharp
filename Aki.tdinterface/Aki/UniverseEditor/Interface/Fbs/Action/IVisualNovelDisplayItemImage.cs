using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelDisplayItemImage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelDisplayItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelDisplayItemType.Image;
			}
			return (EVisualNovelDisplayItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DisplayImageId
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

	public static IVisualNovelDisplayItemImage GetRootAsIVisualNovelDisplayItemImage(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelDisplayItemImage(_bb, default);
	}

	public static IVisualNovelDisplayItemImage GetRootAsIVisualNovelDisplayItemImage(ByteBuffer _bb, IVisualNovelDisplayItemImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelDisplayItemImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelDisplayItemImage> CreateIVisualNovelDisplayItemImage(FlatBufferBuilder builder, EVisualNovelDisplayItemType Type = EVisualNovelDisplayItemType.Image, int DisplayImageId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisplayImageId(builder, DisplayImageId);
		AddType(builder, Type);
		return EndIVisualNovelDisplayItemImage(builder);
	}

	public static void StartIVisualNovelDisplayItemImage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelDisplayItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayImageId(FlatBufferBuilder builder, int displayImageId)
	{
		builder.AddInt(1, displayImageId, 0);
	}

	public static Offset<IVisualNovelDisplayItemImage> EndIVisualNovelDisplayItemImage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelDisplayItemImage>(builder.EndTable());
	}

	public IVisualNovelDisplayItemImageT UnPack()
	{
		IVisualNovelDisplayItemImageT visualNovelDisplayItemImageT = new IVisualNovelDisplayItemImageT();
		UnPackTo(visualNovelDisplayItemImageT);
		return visualNovelDisplayItemImageT;
	}

	public void UnPackTo(IVisualNovelDisplayItemImageT _o)
	{
		_o.Type = Type;
		_o.DisplayImageId = DisplayImageId;
	}

	public static Offset<IVisualNovelDisplayItemImage> Pack(FlatBufferBuilder builder, IVisualNovelDisplayItemImageT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelDisplayItemImage(builder, _o.Type, _o.DisplayImageId);
	}
}
