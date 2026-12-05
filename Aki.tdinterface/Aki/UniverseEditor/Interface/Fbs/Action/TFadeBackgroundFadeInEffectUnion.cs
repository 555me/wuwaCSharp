using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFadeBackgroundFadeInEffectUnion
{
	public TFadeBackgroundFadeInEffect Type { get; set; }

	public object Value { get; set; }

	public TFadeBackgroundFadeInEffectUnion()
	{
		Type = TFadeBackgroundFadeInEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundFadeInEffectBlackT AsIFadeBackgroundFadeInEffectBlack()
	{
		return As<IFadeBackgroundFadeInEffectBlackT>();
	}

	public static TFadeBackgroundFadeInEffectUnion FromIFadeBackgroundFadeInEffectBlack(IFadeBackgroundFadeInEffectBlackT _ifadebackgroundfadeineffectblack)
	{
		return new TFadeBackgroundFadeInEffectUnion
		{
			Type = TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectBlack,
			Value = _ifadebackgroundfadeineffectblack
		};
	}

	public IFadeBackgroundFadeInEffectScreenEffectT AsIFadeBackgroundFadeInEffectScreenEffect()
	{
		return As<IFadeBackgroundFadeInEffectScreenEffectT>();
	}

	public static TFadeBackgroundFadeInEffectUnion FromIFadeBackgroundFadeInEffectScreenEffect(IFadeBackgroundFadeInEffectScreenEffectT _ifadebackgroundfadeineffectscreeneffect)
	{
		return new TFadeBackgroundFadeInEffectUnion
		{
			Type = TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectScreenEffect,
			Value = _ifadebackgroundfadeineffectscreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFadeBackgroundFadeInEffectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectBlack => IFadeBackgroundFadeInEffectBlack.Pack(builder, _o.AsIFadeBackgroundFadeInEffectBlack()).Value, 
			TFadeBackgroundFadeInEffect.IFadeBackgroundFadeInEffectScreenEffect => IFadeBackgroundFadeInEffectScreenEffect.Pack(builder, _o.AsIFadeBackgroundFadeInEffectScreenEffect()).Value, 
			_ => 0, 
		};
	}
}
