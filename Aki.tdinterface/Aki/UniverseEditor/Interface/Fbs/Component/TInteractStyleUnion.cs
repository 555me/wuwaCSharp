using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInteractStyleUnion
{
	public TInteractStyle Type { get; set; }

	public object Value { get; set; }

	public TInteractStyleUnion()
	{
		Type = TInteractStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractStyleDarkTideDropItemT AsIInteractStyleDarkTideDropItem()
	{
		return As<IInteractStyleDarkTideDropItemT>();
	}

	public static TInteractStyleUnion FromIInteractStyleDarkTideDropItem(IInteractStyleDarkTideDropItemT _iinteractstyledarktidedropitem)
	{
		return new TInteractStyleUnion
		{
			Type = TInteractStyle.IInteractStyleDarkTideDropItem,
			Value = _iinteractstyledarktidedropitem
		};
	}

	public IInteractStyleEntityPartT AsIInteractStyleEntityPart()
	{
		return As<IInteractStyleEntityPartT>();
	}

	public static TInteractStyleUnion FromIInteractStyleEntityPart(IInteractStyleEntityPartT _iinteractstyleentitypart)
	{
		return new TInteractStyleUnion
		{
			Type = TInteractStyle.IInteractStyleEntityPart,
			Value = _iinteractstyleentitypart
		};
	}

	public IInteractStylePanoramaT AsIInteractStylePanorama()
	{
		return As<IInteractStylePanoramaT>();
	}

	public static TInteractStyleUnion FromIInteractStylePanorama(IInteractStylePanoramaT _iinteractstylepanorama)
	{
		return new TInteractStyleUnion
		{
			Type = TInteractStyle.IInteractStylePanorama,
			Value = _iinteractstylepanorama
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractStyleUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractStyle.IInteractStyleDarkTideDropItem => IInteractStyleDarkTideDropItem.Pack(builder, _o.AsIInteractStyleDarkTideDropItem()).Value, 
			TInteractStyle.IInteractStyleEntityPart => IInteractStyleEntityPart.Pack(builder, _o.AsIInteractStyleEntityPart()).Value, 
			TInteractStyle.IInteractStylePanorama => IInteractStylePanorama.Pack(builder, _o.AsIInteractStylePanorama()).Value, 
			_ => 0, 
		};
	}
}
