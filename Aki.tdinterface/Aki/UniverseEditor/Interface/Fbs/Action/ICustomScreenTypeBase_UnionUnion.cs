using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomScreenTypeBase_UnionUnion
{
	public ICustomScreenTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICustomScreenTypeBase_UnionUnion()
	{
		Type = ICustomScreenTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomScreenTypeBaseT AsICustomScreenTypeBase()
	{
		return As<ICustomScreenTypeBaseT>();
	}

	public static ICustomScreenTypeBase_UnionUnion FromICustomScreenTypeBase(ICustomScreenTypeBaseT _icustomscreentypebase)
	{
		return new ICustomScreenTypeBase_UnionUnion
		{
			Type = ICustomScreenTypeBase_Union.ICustomScreenTypeBase,
			Value = _icustomscreentypebase
		};
	}

	public ICustomScreenSpineT AsICustomScreenSpine()
	{
		return As<ICustomScreenSpineT>();
	}

	public static ICustomScreenTypeBase_UnionUnion FromICustomScreenSpine(ICustomScreenSpineT _icustomscreenspine)
	{
		return new ICustomScreenTypeBase_UnionUnion
		{
			Type = ICustomScreenTypeBase_Union.ICustomScreenSpine,
			Value = _icustomscreenspine
		};
	}

	public ICustomScreenBackgroundImageT AsICustomScreenBackgroundImage()
	{
		return As<ICustomScreenBackgroundImageT>();
	}

	public static ICustomScreenTypeBase_UnionUnion FromICustomScreenBackgroundImage(ICustomScreenBackgroundImageT _icustomscreenbackgroundimage)
	{
		return new ICustomScreenTypeBase_UnionUnion
		{
			Type = ICustomScreenTypeBase_Union.ICustomScreenBackgroundImage,
			Value = _icustomscreenbackgroundimage
		};
	}

	public ICustomScreenLoadingT AsICustomScreenLoading()
	{
		return As<ICustomScreenLoadingT>();
	}

	public static ICustomScreenTypeBase_UnionUnion FromICustomScreenLoading(ICustomScreenLoadingT _icustomscreenloading)
	{
		return new ICustomScreenTypeBase_UnionUnion
		{
			Type = ICustomScreenTypeBase_Union.ICustomScreenLoading,
			Value = _icustomscreenloading
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICustomScreenTypeBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICustomScreenTypeBase_Union.ICustomScreenTypeBase => ICustomScreenTypeBase.Pack(builder, _o.AsICustomScreenTypeBase()).Value, 
			ICustomScreenTypeBase_Union.ICustomScreenSpine => ICustomScreenSpine.Pack(builder, _o.AsICustomScreenSpine()).Value, 
			ICustomScreenTypeBase_Union.ICustomScreenBackgroundImage => ICustomScreenBackgroundImage.Pack(builder, _o.AsICustomScreenBackgroundImage()).Value, 
			ICustomScreenTypeBase_Union.ICustomScreenLoading => ICustomScreenLoading.Pack(builder, _o.AsICustomScreenLoading()).Value, 
			_ => 0, 
		};
	}
}
