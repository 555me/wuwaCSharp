using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockBlockTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockBlockType BlockType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockBlockType.Block1;
			}
			return (ERollBlockBlockType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TemplateId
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

	public string PhantomTemplateId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Size
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockBlockTemplate GetRootAsIRollBlockBlockTemplate(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockBlockTemplate(_bb, default);
	}

	public static IRollBlockBlockTemplate GetRootAsIRollBlockBlockTemplate(ByteBuffer _bb, IRollBlockBlockTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockBlockTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTemplateIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetPhantomTemplateIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPhantomTemplateIdArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IRollBlockBlockTemplate> CreateIRollBlockBlockTemplate(FlatBufferBuilder builder, ERollBlockBlockType BlockType = ERollBlockBlockType.Block1, StringOffset TemplateIdOffset = default(StringOffset), StringOffset PhantomTemplateIdOffset = default(StringOffset), Offset<IVectorInfo> SizeOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSize(builder, SizeOffset);
		AddPhantomTemplateId(builder, PhantomTemplateIdOffset);
		AddTemplateId(builder, TemplateIdOffset);
		AddBlockType(builder, BlockType);
		return EndIRollBlockBlockTemplate(builder);
	}

	public static void StartIRollBlockBlockTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddBlockType(FlatBufferBuilder builder, ERollBlockBlockType blockType)
	{
		builder.AddByte(0, (byte)blockType, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, StringOffset templateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, templateIdOffset.Value, 0);
	}

	public static void AddPhantomTemplateId(FlatBufferBuilder builder, StringOffset phantomTemplateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, phantomTemplateIdOffset.Value, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVectorInfo> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, sizeOffset.Value, 0);
	}

	public static Offset<IRollBlockBlockTemplate> EndIRollBlockBlockTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockBlockTemplate>(builder.EndTable());
	}

	public IRollBlockBlockTemplateT UnPack()
	{
		IRollBlockBlockTemplateT rollBlockBlockTemplateT = new IRollBlockBlockTemplateT();
		UnPackTo(rollBlockBlockTemplateT);
		return rollBlockBlockTemplateT;
	}

	public void UnPackTo(IRollBlockBlockTemplateT _o)
	{
		_o.BlockType = BlockType;
		_o.TemplateId = TemplateId;
		_o.PhantomTemplateId = PhantomTemplateId;
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
	}

	public static Offset<IRollBlockBlockTemplate> Pack(FlatBufferBuilder builder, IRollBlockBlockTemplateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset templateIdOffset = ((_o.TemplateId == null) ? default(StringOffset) : builder.CreateString(_o.TemplateId));
		StringOffset phantomTemplateIdOffset = ((_o.PhantomTemplateId == null) ? default(StringOffset) : builder.CreateString(_o.PhantomTemplateId));
		Offset<IVectorInfo> sizeOffset = ((_o.Size == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Size));
		return CreateIRollBlockBlockTemplate(builder, _o.BlockType, templateIdOffset, phantomTemplateIdOffset, sizeOffset);
	}
}
