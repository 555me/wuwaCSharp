using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractStyleBase_UnionUnion
{
	public IInteractStyleBase_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractStyleBase_UnionUnion()
	{
		Type = IInteractStyleBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractStyleBaseT AsIInteractStyleBase()
	{
		return As<IInteractStyleBaseT>();
	}

	public static IInteractStyleBase_UnionUnion FromIInteractStyleBase(IInteractStyleBaseT _iinteractstylebase)
	{
		return new IInteractStyleBase_UnionUnion
		{
			Type = IInteractStyleBase_Union.IInteractStyleBase,
			Value = _iinteractstylebase
		};
	}

	public IInteractStylePanoramaT AsIInteractStylePanorama()
	{
		return As<IInteractStylePanoramaT>();
	}

	public static IInteractStyleBase_UnionUnion FromIInteractStylePanorama(IInteractStylePanoramaT _iinteractstylepanorama)
	{
		return new IInteractStyleBase_UnionUnion
		{
			Type = IInteractStyleBase_Union.IInteractStylePanorama,
			Value = _iinteractstylepanorama
		};
	}

	public IInteractStyleDarkTideDropItemT AsIInteractStyleDarkTideDropItem()
	{
		return As<IInteractStyleDarkTideDropItemT>();
	}

	public static IInteractStyleBase_UnionUnion FromIInteractStyleDarkTideDropItem(IInteractStyleDarkTideDropItemT _iinteractstyledarktidedropitem)
	{
		return new IInteractStyleBase_UnionUnion
		{
			Type = IInteractStyleBase_Union.IInteractStyleDarkTideDropItem,
			Value = _iinteractstyledarktidedropitem
		};
	}

	public IInteractStyleEntityPartT AsIInteractStyleEntityPart()
	{
		return As<IInteractStyleEntityPartT>();
	}

	public static IInteractStyleBase_UnionUnion FromIInteractStyleEntityPart(IInteractStyleEntityPartT _iinteractstyleentitypart)
	{
		return new IInteractStyleBase_UnionUnion
		{
			Type = IInteractStyleBase_Union.IInteractStyleEntityPart,
			Value = _iinteractstyleentitypart
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractStyleBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractStyleBase_Union.IInteractStyleBase => IInteractStyleBase.Pack(builder, _o.AsIInteractStyleBase()).Value, 
			IInteractStyleBase_Union.IInteractStylePanorama => IInteractStylePanorama.Pack(builder, _o.AsIInteractStylePanorama()).Value, 
			IInteractStyleBase_Union.IInteractStyleDarkTideDropItem => IInteractStyleDarkTideDropItem.Pack(builder, _o.AsIInteractStyleDarkTideDropItem()).Value, 
			IInteractStyleBase_Union.IInteractStyleEntityPart => IInteractStyleEntityPart.Pack(builder, _o.AsIInteractStyleEntityPart()).Value, 
			_ => 0, 
		};
	}
}
