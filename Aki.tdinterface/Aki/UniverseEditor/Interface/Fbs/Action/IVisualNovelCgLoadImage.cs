using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelCgLoadImage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelCgType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return (EVisualNovelCgType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ImageId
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

	public static IVisualNovelCgLoadImage GetRootAsIVisualNovelCgLoadImage(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelCgLoadImage(_bb, default);
	}

	public static IVisualNovelCgLoadImage GetRootAsIVisualNovelCgLoadImage(ByteBuffer _bb, IVisualNovelCgLoadImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelCgLoadImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelCgLoadImage> CreateIVisualNovelCgLoadImage(FlatBufferBuilder builder, EVisualNovelCgType Type = EVisualNovelCgType.LoadPrefab, int ImageId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddImageId(builder, ImageId);
		AddType(builder, Type);
		return EndIVisualNovelCgLoadImage(builder);
	}

	public static void StartIVisualNovelCgLoadImage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelCgType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddImageId(FlatBufferBuilder builder, int imageId)
	{
		builder.AddInt(1, imageId, 0);
	}

	public static Offset<IVisualNovelCgLoadImage> EndIVisualNovelCgLoadImage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelCgLoadImage>(builder.EndTable());
	}

	public IVisualNovelCgLoadImageT UnPack()
	{
		IVisualNovelCgLoadImageT visualNovelCgLoadImageT = new IVisualNovelCgLoadImageT();
		UnPackTo(visualNovelCgLoadImageT);
		return visualNovelCgLoadImageT;
	}

	public void UnPackTo(IVisualNovelCgLoadImageT _o)
	{
		_o.Type = Type;
		_o.ImageId = ImageId;
	}

	public static Offset<IVisualNovelCgLoadImage> Pack(FlatBufferBuilder builder, IVisualNovelCgLoadImageT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelCgLoadImage(builder, _o.Type, _o.ImageId);
	}
}
