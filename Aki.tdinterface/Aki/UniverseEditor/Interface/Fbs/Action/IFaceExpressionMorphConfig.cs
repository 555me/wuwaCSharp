using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceExpressionMorphConfig : IFlatbufferObject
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

	public string MorphData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFaceExpressionMorphConfig GetRootAsIFaceExpressionMorphConfig(ByteBuffer _bb)
	{
		return GetRootAsIFaceExpressionMorphConfig(_bb, default);
	}

	public static IFaceExpressionMorphConfig GetRootAsIFaceExpressionMorphConfig(ByteBuffer _bb, IFaceExpressionMorphConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceExpressionMorphConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMorphDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMorphDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFaceExpressionMorphConfig> CreateIFaceExpressionMorphConfig(FlatBufferBuilder builder, EFaceExpressionConfigType Type = EFaceExpressionConfigType.Morph, StringOffset MorphDataOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMorphData(builder, MorphDataOffset);
		AddType(builder, Type);
		return EndIFaceExpressionMorphConfig(builder);
	}

	public static void StartIFaceExpressionMorphConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFaceExpressionConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMorphData(FlatBufferBuilder builder, StringOffset morphDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, morphDataOffset.Value, 0);
	}

	public static Offset<IFaceExpressionMorphConfig> EndIFaceExpressionMorphConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceExpressionMorphConfig>(builder.EndTable());
	}

	public IFaceExpressionMorphConfigT UnPack()
	{
		IFaceExpressionMorphConfigT faceExpressionMorphConfigT = new IFaceExpressionMorphConfigT();
		UnPackTo(faceExpressionMorphConfigT);
		return faceExpressionMorphConfigT;
	}

	public void UnPackTo(IFaceExpressionMorphConfigT _o)
	{
		_o.Type = Type;
		_o.MorphData = MorphData;
	}

	public static Offset<IFaceExpressionMorphConfig> Pack(FlatBufferBuilder builder, IFaceExpressionMorphConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset morphDataOffset = ((_o.MorphData == null) ? default(StringOffset) : builder.CreateString(_o.MorphData));
		return CreateIFaceExpressionMorphConfig(builder, _o.Type, morphDataOffset);
	}
}
