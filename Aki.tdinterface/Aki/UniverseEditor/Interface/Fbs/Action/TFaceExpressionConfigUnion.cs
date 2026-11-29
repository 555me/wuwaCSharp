using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFaceExpressionConfigUnion
{
	public TFaceExpressionConfig Type { get; set; }

	public object Value { get; set; }

	public TFaceExpressionConfigUnion()
	{
		Type = TFaceExpressionConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFaceExpressionAnimSequenceConfigT AsIFaceExpressionAnimSequenceConfig()
	{
		return As<IFaceExpressionAnimSequenceConfigT>();
	}

	public static TFaceExpressionConfigUnion FromIFaceExpressionAnimSequenceConfig(IFaceExpressionAnimSequenceConfigT _ifaceexpressionanimsequenceconfig)
	{
		return new TFaceExpressionConfigUnion
		{
			Type = TFaceExpressionConfig.IFaceExpressionAnimSequenceConfig,
			Value = _ifaceexpressionanimsequenceconfig
		};
	}

	public IFaceExpressionMorphConfigT AsIFaceExpressionMorphConfig()
	{
		return As<IFaceExpressionMorphConfigT>();
	}

	public static TFaceExpressionConfigUnion FromIFaceExpressionMorphConfig(IFaceExpressionMorphConfigT _ifaceexpressionmorphconfig)
	{
		return new TFaceExpressionConfigUnion
		{
			Type = TFaceExpressionConfig.IFaceExpressionMorphConfig,
			Value = _ifaceexpressionmorphconfig
		};
	}

	public IFaceExpressionTextureConfigT AsIFaceExpressionTextureConfig()
	{
		return As<IFaceExpressionTextureConfigT>();
	}

	public static TFaceExpressionConfigUnion FromIFaceExpressionTextureConfig(IFaceExpressionTextureConfigT _ifaceexpressiontextureconfig)
	{
		return new TFaceExpressionConfigUnion
		{
			Type = TFaceExpressionConfig.IFaceExpressionTextureConfig,
			Value = _ifaceexpressiontextureconfig
		};
	}

	public IFaceExpressionTextureMultiSlotConfigT AsIFaceExpressionTextureMultiSlotConfig()
	{
		return As<IFaceExpressionTextureMultiSlotConfigT>();
	}

	public static TFaceExpressionConfigUnion FromIFaceExpressionTextureMultiSlotConfig(IFaceExpressionTextureMultiSlotConfigT _ifaceexpressiontexturemultislotconfig)
	{
		return new TFaceExpressionConfigUnion
		{
			Type = TFaceExpressionConfig.IFaceExpressionTextureMultiSlotConfig,
			Value = _ifaceexpressiontexturemultislotconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFaceExpressionConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFaceExpressionConfig.IFaceExpressionAnimSequenceConfig => IFaceExpressionAnimSequenceConfig.Pack(builder, _o.AsIFaceExpressionAnimSequenceConfig()).Value, 
			TFaceExpressionConfig.IFaceExpressionMorphConfig => IFaceExpressionMorphConfig.Pack(builder, _o.AsIFaceExpressionMorphConfig()).Value, 
			TFaceExpressionConfig.IFaceExpressionTextureConfig => IFaceExpressionTextureConfig.Pack(builder, _o.AsIFaceExpressionTextureConfig()).Value, 
			TFaceExpressionConfig.IFaceExpressionTextureMultiSlotConfig => IFaceExpressionTextureMultiSlotConfig.Pack(builder, _o.AsIFaceExpressionTextureMultiSlotConfig()).Value, 
			_ => 0, 
		};
	}
}
