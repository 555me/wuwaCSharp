using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeOutEffectTypeBase_UnionUnion
{
	public IFadeBackgroundFadeOutEffectTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFadeBackgroundFadeOutEffectTypeBase_UnionUnion()
	{
		Type = IFadeBackgroundFadeOutEffectTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundFadeOutEffectTypeBaseT AsIFadeBackgroundFadeOutEffectTypeBase()
	{
		return As<IFadeBackgroundFadeOutEffectTypeBaseT>();
	}

	public static IFadeBackgroundFadeOutEffectTypeBase_UnionUnion FromIFadeBackgroundFadeOutEffectTypeBase(IFadeBackgroundFadeOutEffectTypeBaseT _ifadebackgroundfadeouteffecttypebase)
	{
		return new IFadeBackgroundFadeOutEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectTypeBase,
			Value = _ifadebackgroundfadeouteffecttypebase
		};
	}

	public IFadeBackgroundFadeOutEffectBlackT AsIFadeBackgroundFadeOutEffectBlack()
	{
		return As<IFadeBackgroundFadeOutEffectBlackT>();
	}

	public static IFadeBackgroundFadeOutEffectTypeBase_UnionUnion FromIFadeBackgroundFadeOutEffectBlack(IFadeBackgroundFadeOutEffectBlackT _ifadebackgroundfadeouteffectblack)
	{
		return new IFadeBackgroundFadeOutEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectBlack,
			Value = _ifadebackgroundfadeouteffectblack
		};
	}

	public IFadeBackgroundFadeOutEffectScreenEffectT AsIFadeBackgroundFadeOutEffectScreenEffect()
	{
		return As<IFadeBackgroundFadeOutEffectScreenEffectT>();
	}

	public static IFadeBackgroundFadeOutEffectTypeBase_UnionUnion FromIFadeBackgroundFadeOutEffectScreenEffect(IFadeBackgroundFadeOutEffectScreenEffectT _ifadebackgroundfadeouteffectscreeneffect)
	{
		return new IFadeBackgroundFadeOutEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectScreenEffect,
			Value = _ifadebackgroundfadeouteffectscreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFadeBackgroundFadeOutEffectTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectTypeBase => IFadeBackgroundFadeOutEffectTypeBase.Pack(builder, _o.AsIFadeBackgroundFadeOutEffectTypeBase()).Value, 
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectBlack => IFadeBackgroundFadeOutEffectBlack.Pack(builder, _o.AsIFadeBackgroundFadeOutEffectBlack()).Value, 
			IFadeBackgroundFadeOutEffectTypeBase_Union.IFadeBackgroundFadeOutEffectScreenEffect => IFadeBackgroundFadeOutEffectScreenEffect.Pack(builder, _o.AsIFadeBackgroundFadeOutEffectScreenEffect()).Value, 
			_ => 0, 
		};
	}
}
