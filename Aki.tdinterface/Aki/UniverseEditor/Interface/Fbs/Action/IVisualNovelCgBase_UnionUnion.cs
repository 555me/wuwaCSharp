using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelCgBase_UnionUnion
{
	public IVisualNovelCgBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelCgBase_UnionUnion()
	{
		Type = IVisualNovelCgBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelCgBaseT AsIVisualNovelCgBase()
	{
		return As<IVisualNovelCgBaseT>();
	}

	public static IVisualNovelCgBase_UnionUnion FromIVisualNovelCgBase(IVisualNovelCgBaseT _ivisualnovelcgbase)
	{
		return new IVisualNovelCgBase_UnionUnion
		{
			Type = IVisualNovelCgBase_Union.IVisualNovelCgBase,
			Value = _ivisualnovelcgbase
		};
	}

	public IVisualNovelCgLoadPrefabT AsIVisualNovelCgLoadPrefab()
	{
		return As<IVisualNovelCgLoadPrefabT>();
	}

	public static IVisualNovelCgBase_UnionUnion FromIVisualNovelCgLoadPrefab(IVisualNovelCgLoadPrefabT _ivisualnovelcgloadprefab)
	{
		return new IVisualNovelCgBase_UnionUnion
		{
			Type = IVisualNovelCgBase_Union.IVisualNovelCgLoadPrefab,
			Value = _ivisualnovelcgloadprefab
		};
	}

	public IVisualNovelCgLoadImageT AsIVisualNovelCgLoadImage()
	{
		return As<IVisualNovelCgLoadImageT>();
	}

	public static IVisualNovelCgBase_UnionUnion FromIVisualNovelCgLoadImage(IVisualNovelCgLoadImageT _ivisualnovelcgloadimage)
	{
		return new IVisualNovelCgBase_UnionUnion
		{
			Type = IVisualNovelCgBase_Union.IVisualNovelCgLoadImage,
			Value = _ivisualnovelcgloadimage
		};
	}

	public IVisualNovelCgCleanT AsIVisualNovelCgClean()
	{
		return As<IVisualNovelCgCleanT>();
	}

	public static IVisualNovelCgBase_UnionUnion FromIVisualNovelCgClean(IVisualNovelCgCleanT _ivisualnovelcgclean)
	{
		return new IVisualNovelCgBase_UnionUnion
		{
			Type = IVisualNovelCgBase_Union.IVisualNovelCgClean,
			Value = _ivisualnovelcgclean
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelCgBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelCgBase_Union.IVisualNovelCgBase => IVisualNovelCgBase.Pack(builder, _o.AsIVisualNovelCgBase()).Value, 
			IVisualNovelCgBase_Union.IVisualNovelCgLoadPrefab => IVisualNovelCgLoadPrefab.Pack(builder, _o.AsIVisualNovelCgLoadPrefab()).Value, 
			IVisualNovelCgBase_Union.IVisualNovelCgLoadImage => IVisualNovelCgLoadImage.Pack(builder, _o.AsIVisualNovelCgLoadImage()).Value, 
			IVisualNovelCgBase_Union.IVisualNovelCgClean => IVisualNovelCgClean.Pack(builder, _o.AsIVisualNovelCgClean()).Value, 
			_ => 0, 
		};
	}
}
