using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPortraitTransform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PosX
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

	public int PosY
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

	public float Scale
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelPortraitTransform GetRootAsIVisualNovelPortraitTransform(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPortraitTransform(_bb, default);
	}

	public static IVisualNovelPortraitTransform GetRootAsIVisualNovelPortraitTransform(ByteBuffer _bb, IVisualNovelPortraitTransform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPortraitTransform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPortraitTransform> CreateIVisualNovelPortraitTransform(FlatBufferBuilder builder, int PosX = 0, int PosY = 0, float Scale = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddScale(builder, Scale);
		AddPosY(builder, PosY);
		AddPosX(builder, PosX);
		AddNullMask(builder, NullMask);
		return EndIVisualNovelPortraitTransform(builder);
	}

	public static void StartIVisualNovelPortraitTransform(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPosX(FlatBufferBuilder builder, int posX)
	{
		builder.AddInt(0, posX, 0);
	}

	public static void AddPosY(FlatBufferBuilder builder, int posY)
	{
		builder.AddInt(1, posY, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(2, scale, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPortraitTransform> EndIVisualNovelPortraitTransform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPortraitTransform>(builder.EndTable());
	}

	public IVisualNovelPortraitTransformT UnPack()
	{
		IVisualNovelPortraitTransformT visualNovelPortraitTransformT = new IVisualNovelPortraitTransformT();
		UnPackTo(visualNovelPortraitTransformT);
		return visualNovelPortraitTransformT;
	}

	public void UnPackTo(IVisualNovelPortraitTransformT _o)
	{
		_o.PosX = PosX;
		_o.PosY = PosY;
		_o.Scale = Scale;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPortraitTransform> Pack(FlatBufferBuilder builder, IVisualNovelPortraitTransformT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelPortraitTransform(builder, _o.PosX, _o.PosY, _o.Scale, _o.NullMask);
	}
}
