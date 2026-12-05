using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTemplateTransitionEffect_UnionUnion
{
	public IFlowTemplateTransitionEffect_Union Type { get; set; }

	public object Value { get; set; }

	public IFlowTemplateTransitionEffect_UnionUnion()
	{
		Type = IFlowTemplateTransitionEffect_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFlowTemplateTransitionEffectT AsIFlowTemplateTransitionEffect()
	{
		return As<IFlowTemplateTransitionEffectT>();
	}

	public static IFlowTemplateTransitionEffect_UnionUnion FromIFlowTemplateTransitionEffect(IFlowTemplateTransitionEffectT _iflowtemplatetransitioneffect)
	{
		return new IFlowTemplateTransitionEffect_UnionUnion
		{
			Type = IFlowTemplateTransitionEffect_Union.IFlowTemplateTransitionEffect,
			Value = _iflowtemplatetransitioneffect
		};
	}

	public IFlowTemplateBlurTransitionEffectT AsIFlowTemplateBlurTransitionEffect()
	{
		return As<IFlowTemplateBlurTransitionEffectT>();
	}

	public static IFlowTemplateTransitionEffect_UnionUnion FromIFlowTemplateBlurTransitionEffect(IFlowTemplateBlurTransitionEffectT _iflowtemplateblurtransitioneffect)
	{
		return new IFlowTemplateTransitionEffect_UnionUnion
		{
			Type = IFlowTemplateTransitionEffect_Union.IFlowTemplateBlurTransitionEffect,
			Value = _iflowtemplateblurtransitioneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFlowTemplateTransitionEffect_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFlowTemplateTransitionEffect_Union.IFlowTemplateTransitionEffect => IFlowTemplateTransitionEffect.Pack(builder, _o.AsIFlowTemplateTransitionEffect()).Value, 
			IFlowTemplateTransitionEffect_Union.IFlowTemplateBlurTransitionEffect => IFlowTemplateBlurTransitionEffect.Pack(builder, _o.AsIFlowTemplateBlurTransitionEffect()).Value, 
			_ => 0, 
		};
	}
}
