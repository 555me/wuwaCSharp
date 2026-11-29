using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFaceExpressionConfig_UnionUnion
{
	public IFaceExpressionConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IFaceExpressionConfig_UnionUnion()
	{
		Type = IFaceExpressionConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFaceExpressionConfigT AsIFaceExpressionConfig()
	{
		return As<IFaceExpressionConfigT>();
	}

	public static IFaceExpressionConfig_UnionUnion FromIFaceExpressionConfig(IFaceExpressionConfigT _ifaceexpressionconfig)
	{
		return new IFaceExpressionConfig_UnionUnion
		{
			Type = IFaceExpressionConfig_Union.IFaceExpressionConfig,
			Value = _ifaceexpressionconfig
		};
	}

	public IFaceExpressionMorphConfigT AsIFaceExpressionMorphConfig()
	{
		return As<IFaceExpressionMorphConfigT>();
	}

	public static IFaceExpressionConfig_UnionUnion FromIFaceExpressionMorphConfig(IFaceExpressionMorphConfigT _ifaceexpressionmorphconfig)
	{
		return new IFaceExpressionConfig_UnionUnion
		{
			Type = IFaceExpressionConfig_Union.IFaceExpressionMorphConfig,
			Value = _ifaceexpressionmorphconfig
		};
	}

	public IFaceExpressionTextureConfigT AsIFaceExpressionTextureConfig()
	{
		return As<IFaceExpressionTextureConfigT>();
	}

	public static IFaceExpressionConfig_UnionUnion FromIFaceExpressionTextureConfig(IFaceExpressionTextureConfigT _ifaceexpressiontextureconfig)
	{
		return new IFaceExpressionConfig_UnionUnion
		{
			Type = IFaceExpressionConfig_Union.IFaceExpressionTextureConfig,
			Value = _ifaceexpressiontextureconfig
		};
	}

	public IFaceExpressionAnimSequenceConfigT AsIFaceExpressionAnimSequenceConfig()
	{
		return As<IFaceExpressionAnimSequenceConfigT>();
	}

	public static IFaceExpressionConfig_UnionUnion FromIFaceExpressionAnimSequenceConfig(IFaceExpressionAnimSequenceConfigT _ifaceexpressionanimsequenceconfig)
	{
		return new IFaceExpressionConfig_UnionUnion
		{
			Type = IFaceExpressionConfig_Union.IFaceExpressionAnimSequenceConfig,
			Value = _ifaceexpressionanimsequenceconfig
		};
	}

	public IFaceExpressionTextureMultiSlotConfigT AsIFaceExpressionTextureMultiSlotConfig()
	{
		return As<IFaceExpressionTextureMultiSlotConfigT>();
	}

	public static IFaceExpressionConfig_UnionUnion FromIFaceExpressionTextureMultiSlotConfig(IFaceExpressionTextureMultiSlotConfigT _ifaceexpressiontexturemultislotconfig)
	{
		return new IFaceExpressionConfig_UnionUnion
		{
			Type = IFaceExpressionConfig_Union.IFaceExpressionTextureMultiSlotConfig,
			Value = _ifaceexpressiontexturemultislotconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFaceExpressionConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFaceExpressionConfig_Union.IFaceExpressionConfig => IFaceExpressionConfig.Pack(builder, _o.AsIFaceExpressionConfig()).Value, 
			IFaceExpressionConfig_Union.IFaceExpressionMorphConfig => IFaceExpressionMorphConfig.Pack(builder, _o.AsIFaceExpressionMorphConfig()).Value, 
			IFaceExpressionConfig_Union.IFaceExpressionTextureConfig => IFaceExpressionTextureConfig.Pack(builder, _o.AsIFaceExpressionTextureConfig()).Value, 
			IFaceExpressionConfig_Union.IFaceExpressionAnimSequenceConfig => IFaceExpressionAnimSequenceConfig.Pack(builder, _o.AsIFaceExpressionAnimSequenceConfig()).Value, 
			IFaceExpressionConfig_Union.IFaceExpressionTextureMultiSlotConfig => IFaceExpressionTextureMultiSlotConfig.Pack(builder, _o.AsIFaceExpressionTextureMultiSlotConfig()).Value, 
			_ => 0, 
		};
	}
}
