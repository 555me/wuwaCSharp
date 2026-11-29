using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFadeBackgroundUnion
{
	public TFadeBackground Type { get; set; }

	public object Value { get; set; }

	public TFadeBackgroundUnion()
	{
		Type = TFadeBackground.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundImageT AsIFadeBackgroundImage()
	{
		return As<IFadeBackgroundImageT>();
	}

	public static TFadeBackgroundUnion FromIFadeBackgroundImage(IFadeBackgroundImageT _ifadebackgroundimage)
	{
		return new TFadeBackgroundUnion
		{
			Type = TFadeBackground.IFadeBackgroundImage,
			Value = _ifadebackgroundimage
		};
	}

	public IFadeBackgroundSpineT AsIFadeBackgroundSpine()
	{
		return As<IFadeBackgroundSpineT>();
	}

	public static TFadeBackgroundUnion FromIFadeBackgroundSpine(IFadeBackgroundSpineT _ifadebackgroundspine)
	{
		return new TFadeBackgroundUnion
		{
			Type = TFadeBackground.IFadeBackgroundSpine,
			Value = _ifadebackgroundspine
		};
	}

	public IFadeBackgroundUiPrefabT AsIFadeBackgroundUiPrefab()
	{
		return As<IFadeBackgroundUiPrefabT>();
	}

	public static TFadeBackgroundUnion FromIFadeBackgroundUiPrefab(IFadeBackgroundUiPrefabT _ifadebackgrounduiprefab)
	{
		return new TFadeBackgroundUnion
		{
			Type = TFadeBackground.IFadeBackgroundUiPrefab,
			Value = _ifadebackgrounduiprefab
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFadeBackgroundUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFadeBackground.IFadeBackgroundImage => IFadeBackgroundImage.Pack(builder, _o.AsIFadeBackgroundImage()).Value, 
			TFadeBackground.IFadeBackgroundSpine => IFadeBackgroundSpine.Pack(builder, _o.AsIFadeBackgroundSpine()).Value, 
			TFadeBackground.IFadeBackgroundUiPrefab => IFadeBackgroundUiPrefab.Pack(builder, _o.AsIFadeBackgroundUiPrefab()).Value, 
			_ => 0, 
		};
	}
}
