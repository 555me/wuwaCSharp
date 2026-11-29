using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFadeBackgroundFadeOutEffectUnion
{
	public TFadeBackgroundFadeOutEffect Type { get; set; }

	public object Value { get; set; }

	public TFadeBackgroundFadeOutEffectUnion()
	{
		Type = TFadeBackgroundFadeOutEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundFadeOutEffectBlackT AsIFadeBackgroundFadeOutEffectBlack()
	{
		return As<IFadeBackgroundFadeOutEffectBlackT>();
	}

	public static TFadeBackgroundFadeOutEffectUnion FromIFadeBackgroundFadeOutEffectBlack(IFadeBackgroundFadeOutEffectBlackT _ifadebackgroundfadeouteffectblack)
	{
		return new TFadeBackgroundFadeOutEffectUnion
		{
			Type = TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectBlack,
			Value = _ifadebackgroundfadeouteffectblack
		};
	}

	public IFadeBackgroundFadeOutEffectScreenEffectT AsIFadeBackgroundFadeOutEffectScreenEffect()
	{
		return As<IFadeBackgroundFadeOutEffectScreenEffectT>();
	}

	public static TFadeBackgroundFadeOutEffectUnion FromIFadeBackgroundFadeOutEffectScreenEffect(IFadeBackgroundFadeOutEffectScreenEffectT _ifadebackgroundfadeouteffectscreeneffect)
	{
		return new TFadeBackgroundFadeOutEffectUnion
		{
			Type = TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectScreenEffect,
			Value = _ifadebackgroundfadeouteffectscreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFadeBackgroundFadeOutEffectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectBlack => IFadeBackgroundFadeOutEffectBlack.Pack(builder, _o.AsIFadeBackgroundFadeOutEffectBlack()).Value, 
			TFadeBackgroundFadeOutEffect.IFadeBackgroundFadeOutEffectScreenEffect => IFadeBackgroundFadeOutEffectScreenEffect.Pack(builder, _o.AsIFadeBackgroundFadeOutEffectScreenEffect()).Value, 
			_ => 0, 
		};
	}
}
