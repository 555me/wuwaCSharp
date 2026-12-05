using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCustomScreenUnion
{
	public TCustomScreen Type { get; set; }

	public object Value { get; set; }

	public TCustomScreenUnion()
	{
		Type = TCustomScreen.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomScreenBackgroundImageT AsICustomScreenBackgroundImage()
	{
		return As<ICustomScreenBackgroundImageT>();
	}

	public static TCustomScreenUnion FromICustomScreenBackgroundImage(ICustomScreenBackgroundImageT _icustomscreenbackgroundimage)
	{
		return new TCustomScreenUnion
		{
			Type = TCustomScreen.ICustomScreenBackgroundImage,
			Value = _icustomscreenbackgroundimage
		};
	}

	public ICustomScreenLoadingT AsICustomScreenLoading()
	{
		return As<ICustomScreenLoadingT>();
	}

	public static TCustomScreenUnion FromICustomScreenLoading(ICustomScreenLoadingT _icustomscreenloading)
	{
		return new TCustomScreenUnion
		{
			Type = TCustomScreen.ICustomScreenLoading,
			Value = _icustomscreenloading
		};
	}

	public ICustomScreenSpineT AsICustomScreenSpine()
	{
		return As<ICustomScreenSpineT>();
	}

	public static TCustomScreenUnion FromICustomScreenSpine(ICustomScreenSpineT _icustomscreenspine)
	{
		return new TCustomScreenUnion
		{
			Type = TCustomScreen.ICustomScreenSpine,
			Value = _icustomscreenspine
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCustomScreenUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCustomScreen.ICustomScreenBackgroundImage => ICustomScreenBackgroundImage.Pack(builder, _o.AsICustomScreenBackgroundImage()).Value, 
			TCustomScreen.ICustomScreenLoading => ICustomScreenLoading.Pack(builder, _o.AsICustomScreenLoading()).Value, 
			TCustomScreen.ICustomScreenSpine => ICustomScreenSpine.Pack(builder, _o.AsICustomScreenSpine()).Value, 
			_ => 0, 
		};
	}
}
