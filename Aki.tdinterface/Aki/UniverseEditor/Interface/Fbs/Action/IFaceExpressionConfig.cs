using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceExpressionConfig : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFaceExpressionConfig GetRootAsIFaceExpressionConfig(ByteBuffer _bb)
	{
		return GetRootAsIFaceExpressionConfig(_bb, default);
	}

	public static IFaceExpressionConfig GetRootAsIFaceExpressionConfig(ByteBuffer _bb, IFaceExpressionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceExpressionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFaceExpressionConfig> CreateIFaceExpressionConfig(FlatBufferBuilder builder, EFaceExpressionConfigType Type = EFaceExpressionConfigType.Morph)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFaceExpressionConfig(builder);
	}

	public static void StartIFaceExpressionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFaceExpressionConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFaceExpressionConfig> EndIFaceExpressionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceExpressionConfig>(builder.EndTable());
	}

	public IFaceExpressionConfigT UnPack()
	{
		IFaceExpressionConfigT faceExpressionConfigT = new IFaceExpressionConfigT();
		UnPackTo(faceExpressionConfigT);
		return faceExpressionConfigT;
	}

	public void UnPackTo(IFaceExpressionConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFaceExpressionConfig> Pack(FlatBufferBuilder builder, IFaceExpressionConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFaceExpressionConfig(builder, _o.Type);
	}
}
