using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundFadeInEffectTypeBase_UnionUnion
{
	public IFadeBackgroundFadeInEffectTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFadeBackgroundFadeInEffectTypeBase_UnionUnion()
	{
		Type = IFadeBackgroundFadeInEffectTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundFadeInEffectTypeBaseT AsIFadeBackgroundFadeInEffectTypeBase()
	{
		return As<IFadeBackgroundFadeInEffectTypeBaseT>();
	}

	public static IFadeBackgroundFadeInEffectTypeBase_UnionUnion FromIFadeBackgroundFadeInEffectTypeBase(IFadeBackgroundFadeInEffectTypeBaseT _ifadebackgroundfadeineffecttypebase)
	{
		return new IFadeBackgroundFadeInEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectTypeBase,
			Value = _ifadebackgroundfadeineffecttypebase
		};
	}

	public IFadeBackgroundFadeInEffectBlackT AsIFadeBackgroundFadeInEffectBlack()
	{
		return As<IFadeBackgroundFadeInEffectBlackT>();
	}

	public static IFadeBackgroundFadeInEffectTypeBase_UnionUnion FromIFadeBackgroundFadeInEffectBlack(IFadeBackgroundFadeInEffectBlackT _ifadebackgroundfadeineffectblack)
	{
		return new IFadeBackgroundFadeInEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectBlack,
			Value = _ifadebackgroundfadeineffectblack
		};
	}

	public IFadeBackgroundFadeInEffectScreenEffectT AsIFadeBackgroundFadeInEffectScreenEffect()
	{
		return As<IFadeBackgroundFadeInEffectScreenEffectT>();
	}

	public static IFadeBackgroundFadeInEffectTypeBase_UnionUnion FromIFadeBackgroundFadeInEffectScreenEffect(IFadeBackgroundFadeInEffectScreenEffectT _ifadebackgroundfadeineffectscreeneffect)
	{
		return new IFadeBackgroundFadeInEffectTypeBase_UnionUnion
		{
			Type = IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectScreenEffect,
			Value = _ifadebackgroundfadeineffectscreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFadeBackgroundFadeInEffectTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectTypeBase => IFadeBackgroundFadeInEffectTypeBase.Pack(builder, _o.AsIFadeBackgroundFadeInEffectTypeBase()).Value, 
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectBlack => IFadeBackgroundFadeInEffectBlack.Pack(builder, _o.AsIFadeBackgroundFadeInEffectBlack()).Value, 
			IFadeBackgroundFadeInEffectTypeBase_Union.IFadeBackgroundFadeInEffectScreenEffect => IFadeBackgroundFadeInEffectScreenEffect.Pack(builder, _o.AsIFadeBackgroundFadeInEffectScreenEffect()).Value, 
			_ => 0, 
		};
	}
}
