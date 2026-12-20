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
}
