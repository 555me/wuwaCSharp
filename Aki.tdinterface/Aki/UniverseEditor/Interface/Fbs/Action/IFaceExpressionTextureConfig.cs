using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceExpressionTextureConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFaceExpressionConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFaceExpressionConfigType.Morph;
			}
			return (EFaceExpressionConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FaceIndex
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

	public static IFaceExpressionTextureConfig GetRootAsIFaceExpressionTextureConfig(ByteBuffer _bb)
	{
		return GetRootAsIFaceExpressionTextureConfig(_bb, default);
	}

	public static IFaceExpressionTextureConfig GetRootAsIFaceExpressionTextureConfig(ByteBuffer _bb, IFaceExpressionTextureConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceExpressionTextureConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFaceExpressionTextureConfig> CreateIFaceExpressionTextureConfig(FlatBufferBuilder builder, EFaceExpressionConfigType Type = EFaceExpressionConfigType.Morph, int FaceIndex = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFaceIndex(builder, FaceIndex);
		AddType(builder, Type);
		return EndIFaceExpressionTextureConfig(builder);
	}

	public static void StartIFaceExpressionTextureConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFaceExpressionConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFaceIndex(FlatBufferBuilder builder, int faceIndex)
	{
		builder.AddInt(1, faceIndex, 0);
	}

	public static Offset<IFaceExpressionTextureConfig> EndIFaceExpressionTextureConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceExpressionTextureConfig>(builder.EndTable());
	}

	public IFaceExpressionTextureConfigT UnPack()
	{
		IFaceExpressionTextureConfigT faceExpressionTextureConfigT = new IFaceExpressionTextureConfigT();
		UnPackTo(faceExpressionTextureConfigT);
		return faceExpressionTextureConfigT;
	}

	public void UnPackTo(IFaceExpressionTextureConfigT _o)
	{
		_o.Type = Type;
		_o.FaceIndex = FaceIndex;
	}

	public static Offset<IFaceExpressionTextureConfig> Pack(FlatBufferBuilder builder, IFaceExpressionTextureConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFaceExpressionTextureConfig(builder, _o.Type, _o.FaceIndex);
	}
}
