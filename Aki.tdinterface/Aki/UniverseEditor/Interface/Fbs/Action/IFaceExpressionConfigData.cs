using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFaceExpressionConfigData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public IFaceExpressionConfig_Union FaceExpressionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IFaceExpressionConfig_Union.NONE;
			}
			return (IFaceExpressionConfig_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFaceExpressionConfig_Union MaleVariantType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return IFaceExpressionConfig_Union.NONE;
			}
			return (IFaceExpressionConfig_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool CloseAutoBlink
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IFaceExpressionConfigData GetRootAsIFaceExpressionConfigData(ByteBuffer _bb)
	{
		return GetRootAsIFaceExpressionConfigData(_bb, default);
	}

	public static IFaceExpressionConfigData GetRootAsIFaceExpressionConfigData(ByteBuffer _bb, IFaceExpressionConfigData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceExpressionConfigData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FaceExpression<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFaceExpressionConfig FaceExpressionAsIFaceExpressionConfig()
	{
		return this.FaceExpression<IFaceExpressionConfig>().Value;
	}

	public IFaceExpressionMorphConfig FaceExpressionAsIFaceExpressionMorphConfig()
	{
		return this.FaceExpression<IFaceExpressionMorphConfig>().Value;
	}

	public IFaceExpressionTextureConfig FaceExpressionAsIFaceExpressionTextureConfig()
	{
		return this.FaceExpression<IFaceExpressionTextureConfig>().Value;
	}

	public IFaceExpressionAnimSequenceConfig FaceExpressionAsIFaceExpressionAnimSequenceConfig()
	{
		return this.FaceExpression<IFaceExpressionAnimSequenceConfig>().Value;
	}

	public IFaceExpressionTextureMultiSlotConfig FaceExpressionAsIFaceExpressionTextureMultiSlotConfig()
	{
		return this.FaceExpression<IFaceExpressionTextureMultiSlotConfig>().Value;
	}

	public TTable? MaleVariant<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFaceExpressionConfig MaleVariantAsIFaceExpressionConfig()
	{
		return this.MaleVariant<IFaceExpressionConfig>().Value;
	}

	public IFaceExpressionMorphConfig MaleVariantAsIFaceExpressionMorphConfig()
	{
		return this.MaleVariant<IFaceExpressionMorphConfig>().Value;
	}

	public IFaceExpressionTextureConfig MaleVariantAsIFaceExpressionTextureConfig()
	{
		return this.MaleVariant<IFaceExpressionTextureConfig>().Value;
	}

	public IFaceExpressionAnimSequenceConfig MaleVariantAsIFaceExpressionAnimSequenceConfig()
	{
		return this.MaleVariant<IFaceExpressionAnimSequenceConfig>().Value;
	}

	public IFaceExpressionTextureMultiSlotConfig MaleVariantAsIFaceExpressionTextureMultiSlotConfig()
	{
		return this.MaleVariant<IFaceExpressionTextureMultiSlotConfig>().Value;
	}

	public static Offset<IFaceExpressionConfigData> CreateIFaceExpressionConfigData(FlatBufferBuilder builder, int Id = 0, IFaceExpressionConfig_Union FaceExpression_type = IFaceExpressionConfig_Union.NONE, int FaceExpressionOffset = 0, IFaceExpressionConfig_Union MaleVariant_type = IFaceExpressionConfig_Union.NONE, int MaleVariantOffset = 0, bool CloseAutoBlink = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMaleVariant(builder, MaleVariantOffset);
		AddFaceExpression(builder, FaceExpressionOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddCloseAutoBlink(builder, CloseAutoBlink);
		AddMaleVariantType(builder, MaleVariant_type);
		AddFaceExpressionType(builder, FaceExpression_type);
		return EndIFaceExpressionConfigData(builder);
	}

	public static void StartIFaceExpressionConfigData(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddFaceExpressionType(FlatBufferBuilder builder, IFaceExpressionConfig_Union faceExpressionType)
	{
		builder.AddByte(1, (byte)faceExpressionType, (byte)0);
	}

	public static void AddFaceExpression(FlatBufferBuilder builder, int faceExpressionOffset)
	{
		builder.AddOffset(2, faceExpressionOffset, 0);
	}

	public static void AddMaleVariantType(FlatBufferBuilder builder, IFaceExpressionConfig_Union maleVariantType)
	{
		builder.AddByte(3, (byte)maleVariantType, (byte)0);
	}

	public static void AddMaleVariant(FlatBufferBuilder builder, int maleVariantOffset)
	{
		builder.AddOffset(4, maleVariantOffset, 0);
	}

	public static void AddCloseAutoBlink(FlatBufferBuilder builder, bool closeAutoBlink)
	{
		builder.AddBool(5, closeAutoBlink, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IFaceExpressionConfigData> EndIFaceExpressionConfigData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceExpressionConfigData>(builder.EndTable());
	}

	public IFaceExpressionConfigDataT UnPack()
	{
		IFaceExpressionConfigDataT faceExpressionConfigDataT = new IFaceExpressionConfigDataT();
		UnPackTo(faceExpressionConfigDataT);
		return faceExpressionConfigDataT;
	}

	public void UnPackTo(IFaceExpressionConfigDataT _o)
	{
		_o.Id = Id;
		_o.FaceExpression = new IFaceExpressionConfig_UnionUnion();
		_o.FaceExpression.Type = FaceExpressionType;
		switch (FaceExpressionType)
		{
		case IFaceExpressionConfig_Union.IFaceExpressionConfig:
			_o.FaceExpression.Value = (this.FaceExpression<IFaceExpressionConfig>().HasValue ? this.FaceExpression<IFaceExpressionConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionMorphConfig:
			_o.FaceExpression.Value = (this.FaceExpression<IFaceExpressionMorphConfig>().HasValue ? this.FaceExpression<IFaceExpressionMorphConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionTextureConfig:
			_o.FaceExpression.Value = (this.FaceExpression<IFaceExpressionTextureConfig>().HasValue ? this.FaceExpression<IFaceExpressionTextureConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionAnimSequenceConfig:
			_o.FaceExpression.Value = (this.FaceExpression<IFaceExpressionAnimSequenceConfig>().HasValue ? this.FaceExpression<IFaceExpressionAnimSequenceConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionTextureMultiSlotConfig:
			_o.FaceExpression.Value = (this.FaceExpression<IFaceExpressionTextureMultiSlotConfig>().HasValue ? this.FaceExpression<IFaceExpressionTextureMultiSlotConfig>().Value.UnPack() : null);
			break;
		}
		_o.MaleVariant = new IFaceExpressionConfig_UnionUnion();
		_o.MaleVariant.Type = MaleVariantType;
		switch (MaleVariantType)
		{
		case IFaceExpressionConfig_Union.IFaceExpressionConfig:
			_o.MaleVariant.Value = (this.MaleVariant<IFaceExpressionConfig>().HasValue ? this.MaleVariant<IFaceExpressionConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionMorphConfig:
			_o.MaleVariant.Value = (this.MaleVariant<IFaceExpressionMorphConfig>().HasValue ? this.MaleVariant<IFaceExpressionMorphConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionTextureConfig:
			_o.MaleVariant.Value = (this.MaleVariant<IFaceExpressionTextureConfig>().HasValue ? this.MaleVariant<IFaceExpressionTextureConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionAnimSequenceConfig:
			_o.MaleVariant.Value = (this.MaleVariant<IFaceExpressionAnimSequenceConfig>().HasValue ? this.MaleVariant<IFaceExpressionAnimSequenceConfig>().Value.UnPack() : null);
			break;
		case IFaceExpressionConfig_Union.IFaceExpressionTextureMultiSlotConfig:
			_o.MaleVariant.Value = (this.MaleVariant<IFaceExpressionTextureMultiSlotConfig>().HasValue ? this.MaleVariant<IFaceExpressionTextureMultiSlotConfig>().Value.UnPack() : null);
			break;
		}
		_o.CloseAutoBlink = CloseAutoBlink;
		_o.NullMask = NullMask;
	}

	public static Offset<IFaceExpressionConfigData> Pack(FlatBufferBuilder builder, IFaceExpressionConfigDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		IFaceExpressionConfig_Union faceExpression_type = ((_o.FaceExpression != null) ? _o.FaceExpression.Type : IFaceExpressionConfig_Union.NONE);
		int faceExpressionOffset = ((_o.FaceExpression != null) ? IFaceExpressionConfig_UnionUnion.Pack(builder, _o.FaceExpression) : 0);
		IFaceExpressionConfig_Union maleVariant_type = ((_o.MaleVariant != null) ? _o.MaleVariant.Type : IFaceExpressionConfig_Union.NONE);
		int maleVariantOffset = ((_o.MaleVariant != null) ? IFaceExpressionConfig_UnionUnion.Pack(builder, _o.MaleVariant) : 0);
		return CreateIFaceExpressionConfigData(builder, _o.Id, faceExpression_type, faceExpressionOffset, maleVariant_type, maleVariantOffset, _o.CloseAutoBlink, _o.NullMask);
	}
}
