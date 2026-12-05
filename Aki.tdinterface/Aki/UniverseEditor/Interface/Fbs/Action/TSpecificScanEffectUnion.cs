using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSpecificScanEffectUnion
{
	public TSpecificScanEffect Type { get; set; }

	public object Value { get; set; }

	public TSpecificScanEffectUnion()
	{
		Type = TSpecificScanEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChargeSlashScanEffectT AsIChargeSlashScanEffect()
	{
		return As<IChargeSlashScanEffectT>();
	}

	public static TSpecificScanEffectUnion FromIChargeSlashScanEffect(IChargeSlashScanEffectT _ichargeslashscaneffect)
	{
		return new TSpecificScanEffectUnion
		{
			Type = TSpecificScanEffect.IChargeSlashScanEffect,
			Value = _ichargeslashscaneffect
		};
	}

	public IFlyingFeatherScanEffectT AsIFlyingFeatherScanEffect()
	{
		return As<IFlyingFeatherScanEffectT>();
	}

	public static TSpecificScanEffectUnion FromIFlyingFeatherScanEffect(IFlyingFeatherScanEffectT _iflyingfeatherscaneffect)
	{
		return new TSpecificScanEffectUnion
		{
			Type = TSpecificScanEffect.IFlyingFeatherScanEffect,
			Value = _iflyingfeatherscaneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSpecificScanEffectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSpecificScanEffect.IChargeSlashScanEffect => IChargeSlashScanEffect.Pack(builder, _o.AsIChargeSlashScanEffect()).Value, 
			TSpecificScanEffect.IFlyingFeatherScanEffect => IFlyingFeatherScanEffect.Pack(builder, _o.AsIFlyingFeatherScanEffect()).Value, 
			_ => 0, 
		};
	}
}
