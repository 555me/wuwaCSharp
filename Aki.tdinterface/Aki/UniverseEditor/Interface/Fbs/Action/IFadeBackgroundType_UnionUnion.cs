using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFadeBackgroundType_UnionUnion
{
	public IFadeBackgroundType_Union Type { get; set; }

	public object Value { get; set; }

	public IFadeBackgroundType_UnionUnion()
	{
		Type = IFadeBackgroundType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFadeBackgroundTypeT AsIFadeBackgroundType()
	{
		return As<IFadeBackgroundTypeT>();
	}

	public static IFadeBackgroundType_UnionUnion FromIFadeBackgroundType(IFadeBackgroundTypeT _ifadebackgroundtype)
	{
		return new IFadeBackgroundType_UnionUnion
		{
			Type = IFadeBackgroundType_Union.IFadeBackgroundType,
			Value = _ifadebackgroundtype
		};
	}

	public IFadeBackgroundSpineT AsIFadeBackgroundSpine()
	{
		return As<IFadeBackgroundSpineT>();
	}

	public static IFadeBackgroundType_UnionUnion FromIFadeBackgroundSpine(IFadeBackgroundSpineT _ifadebackgroundspine)
	{
		return new IFadeBackgroundType_UnionUnion
		{
			Type = IFadeBackgroundType_Union.IFadeBackgroundSpine,
			Value = _ifadebackgroundspine
		};
	}

	public IFadeBackgroundImageT AsIFadeBackgroundImage()
	{
		return As<IFadeBackgroundImageT>();
	}

	public static IFadeBackgroundType_UnionUnion FromIFadeBackgroundImage(IFadeBackgroundImageT _ifadebackgroundimage)
	{
		return new IFadeBackgroundType_UnionUnion
		{
			Type = IFadeBackgroundType_Union.IFadeBackgroundImage,
			Value = _ifadebackgroundimage
		};
	}

	public IFadeBackgroundUiPrefabT AsIFadeBackgroundUiPrefab()
	{
		return As<IFadeBackgroundUiPrefabT>();
	}

	public static IFadeBackgroundType_UnionUnion FromIFadeBackgroundUiPrefab(IFadeBackgroundUiPrefabT _ifadebackgrounduiprefab)
	{
		return new IFadeBackgroundType_UnionUnion
		{
			Type = IFadeBackgroundType_Union.IFadeBackgroundUiPrefab,
			Value = _ifadebackgrounduiprefab
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFadeBackgroundType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFadeBackgroundType_Union.IFadeBackgroundType => IFadeBackgroundType.Pack(builder, _o.AsIFadeBackgroundType()).Value, 
			IFadeBackgroundType_Union.IFadeBackgroundSpine => IFadeBackgroundSpine.Pack(builder, _o.AsIFadeBackgroundSpine()).Value, 
			IFadeBackgroundType_Union.IFadeBackgroundImage => IFadeBackgroundImage.Pack(builder, _o.AsIFadeBackgroundImage()).Value, 
			IFadeBackgroundType_Union.IFadeBackgroundUiPrefab => IFadeBackgroundUiPrefab.Pack(builder, _o.AsIFadeBackgroundUiPrefab()).Value, 
			_ => 0, 
		};
	}
}
