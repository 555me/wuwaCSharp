using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceExpressionTextureMultiSlotConfig : IFlatbufferObject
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

	public int SlotIndex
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

	public int FaceIndex
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFaceExpressionTextureMultiSlotConfig GetRootAsIFaceExpressionTextureMultiSlotConfig(ByteBuffer _bb)
	{
		return GetRootAsIFaceExpressionTextureMultiSlotConfig(_bb, default);
	}

	public static IFaceExpressionTextureMultiSlotConfig GetRootAsIFaceExpressionTextureMultiSlotConfig(ByteBuffer _bb, IFaceExpressionTextureMultiSlotConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceExpressionTextureMultiSlotConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFaceExpressionTextureMultiSlotConfig> CreateIFaceExpressionTextureMultiSlotConfig(FlatBufferBuilder builder, EFaceExpressionConfigType Type = EFaceExpressionConfigType.Morph, int SlotIndex = 0, int FaceIndex = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFaceIndex(builder, FaceIndex);
		AddSlotIndex(builder, SlotIndex);
		AddType(builder, Type);
		return EndIFaceExpressionTextureMultiSlotConfig(builder);
	}

	public static void StartIFaceExpressionTextureMultiSlotConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EFaceExpressionConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSlotIndex(FlatBufferBuilder builder, int slotIndex)
	{
		builder.AddInt(1, slotIndex, 0);
	}

	public static void AddFaceIndex(FlatBufferBuilder builder, int faceIndex)
	{
		builder.AddInt(2, faceIndex, 0);
	}

	public static Offset<IFaceExpressionTextureMultiSlotConfig> EndIFaceExpressionTextureMultiSlotConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceExpressionTextureMultiSlotConfig>(builder.EndTable());
	}

	public IFaceExpressionTextureMultiSlotConfigT UnPack()
	{
		IFaceExpressionTextureMultiSlotConfigT faceExpressionTextureMultiSlotConfigT = new IFaceExpressionTextureMultiSlotConfigT();
		UnPackTo(faceExpressionTextureMultiSlotConfigT);
		return faceExpressionTextureMultiSlotConfigT;
	}

	public void UnPackTo(IFaceExpressionTextureMultiSlotConfigT _o)
	{
		_o.Type = Type;
		_o.SlotIndex = SlotIndex;
		_o.FaceIndex = FaceIndex;
	}

	public static Offset<IFaceExpressionTextureMultiSlotConfig> Pack(FlatBufferBuilder builder, IFaceExpressionTextureMultiSlotConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFaceExpressionTextureMultiSlotConfig(builder, _o.Type, _o.SlotIndex, _o.FaceIndex);
	}
}
