using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelCgUnion
{
	public TVisualNovelCg Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelCgUnion()
	{
		Type = TVisualNovelCg.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelCgCleanT AsIVisualNovelCgClean()
	{
		return As<IVisualNovelCgCleanT>();
	}

	public static TVisualNovelCgUnion FromIVisualNovelCgClean(IVisualNovelCgCleanT _ivisualnovelcgclean)
	{
		return new TVisualNovelCgUnion
		{
			Type = TVisualNovelCg.IVisualNovelCgClean,
			Value = _ivisualnovelcgclean
		};
	}

	public IVisualNovelCgLoadImageT AsIVisualNovelCgLoadImage()
	{
		return As<IVisualNovelCgLoadImageT>();
	}

	public static TVisualNovelCgUnion FromIVisualNovelCgLoadImage(IVisualNovelCgLoadImageT _ivisualnovelcgloadimage)
	{
		return new TVisualNovelCgUnion
		{
			Type = TVisualNovelCg.IVisualNovelCgLoadImage,
			Value = _ivisualnovelcgloadimage
		};
	}

	public IVisualNovelCgLoadPrefabT AsIVisualNovelCgLoadPrefab()
	{
		return As<IVisualNovelCgLoadPrefabT>();
	}

	public static TVisualNovelCgUnion FromIVisualNovelCgLoadPrefab(IVisualNovelCgLoadPrefabT _ivisualnovelcgloadprefab)
	{
		return new TVisualNovelCgUnion
		{
			Type = TVisualNovelCg.IVisualNovelCgLoadPrefab,
			Value = _ivisualnovelcgloadprefab
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelCgUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelCg.IVisualNovelCgClean => IVisualNovelCgClean.Pack(builder, _o.AsIVisualNovelCgClean()).Value, 
			TVisualNovelCg.IVisualNovelCgLoadImage => IVisualNovelCgLoadImage.Pack(builder, _o.AsIVisualNovelCgLoadImage()).Value, 
			TVisualNovelCg.IVisualNovelCgLoadPrefab => IVisualNovelCgLoadPrefab.Pack(builder, _o.AsIVisualNovelCgLoadPrefab()).Value, 
			_ => 0, 
		};
	}
}
