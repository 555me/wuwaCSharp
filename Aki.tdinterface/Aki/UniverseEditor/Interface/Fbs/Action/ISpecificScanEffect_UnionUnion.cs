using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpecificScanEffect_UnionUnion
{
	public ISpecificScanEffect_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecificScanEffect_UnionUnion()
	{
		Type = ISpecificScanEffect_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecificScanEffectT AsISpecificScanEffect()
	{
		return As<ISpecificScanEffectT>();
	}

	public static ISpecificScanEffect_UnionUnion FromISpecificScanEffect(ISpecificScanEffectT _ispecificscaneffect)
	{
		return new ISpecificScanEffect_UnionUnion
		{
			Type = ISpecificScanEffect_Union.ISpecificScanEffect,
			Value = _ispecificscaneffect
		};
	}

	public IChargeSlashScanEffectT AsIChargeSlashScanEffect()
	{
		return As<IChargeSlashScanEffectT>();
	}

	public static ISpecificScanEffect_UnionUnion FromIChargeSlashScanEffect(IChargeSlashScanEffectT _ichargeslashscaneffect)
	{
		return new ISpecificScanEffect_UnionUnion
		{
			Type = ISpecificScanEffect_Union.IChargeSlashScanEffect,
			Value = _ichargeslashscaneffect
		};
	}

	public IFlyingFeatherScanEffectT AsIFlyingFeatherScanEffect()
	{
		return As<IFlyingFeatherScanEffectT>();
	}

	public static ISpecificScanEffect_UnionUnion FromIFlyingFeatherScanEffect(IFlyingFeatherScanEffectT _iflyingfeatherscaneffect)
	{
		return new ISpecificScanEffect_UnionUnion
		{
			Type = ISpecificScanEffect_Union.IFlyingFeatherScanEffect,
			Value = _iflyingfeatherscaneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecificScanEffect_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecificScanEffect_Union.ISpecificScanEffect => ISpecificScanEffect.Pack(builder, _o.AsISpecificScanEffect()).Value, 
			ISpecificScanEffect_Union.IChargeSlashScanEffect => IChargeSlashScanEffect.Pack(builder, _o.AsIChargeSlashScanEffect()).Value, 
			ISpecificScanEffect_Union.IFlyingFeatherScanEffect => IFlyingFeatherScanEffect.Pack(builder, _o.AsIFlyingFeatherScanEffect()).Value, 
			_ => 0, 
		};
	}
}
