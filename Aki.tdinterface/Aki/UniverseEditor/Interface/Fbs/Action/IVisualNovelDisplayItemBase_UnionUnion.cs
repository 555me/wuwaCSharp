using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelDisplayItemBase_UnionUnion
{
	public IVisualNovelDisplayItemBase_Union Type { get; set; }

	public object Value { get; set; }

	public IVisualNovelDisplayItemBase_UnionUnion()
	{
		Type = IVisualNovelDisplayItemBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelDisplayItemBaseT AsIVisualNovelDisplayItemBase()
	{
		return As<IVisualNovelDisplayItemBaseT>();
	}

	public static IVisualNovelDisplayItemBase_UnionUnion FromIVisualNovelDisplayItemBase(IVisualNovelDisplayItemBaseT _ivisualnoveldisplayitembase)
	{
		return new IVisualNovelDisplayItemBase_UnionUnion
		{
			Type = IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemBase,
			Value = _ivisualnoveldisplayitembase
		};
	}

	public IVisualNovelDisplayItemImageT AsIVisualNovelDisplayItemImage()
	{
		return As<IVisualNovelDisplayItemImageT>();
	}

	public static IVisualNovelDisplayItemBase_UnionUnion FromIVisualNovelDisplayItemImage(IVisualNovelDisplayItemImageT _ivisualnoveldisplayitemimage)
	{
		return new IVisualNovelDisplayItemBase_UnionUnion
		{
			Type = IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemImage,
			Value = _ivisualnoveldisplayitemimage
		};
	}

	public IVisualNovelDisplayItemPrefabT AsIVisualNovelDisplayItemPrefab()
	{
		return As<IVisualNovelDisplayItemPrefabT>();
	}

	public static IVisualNovelDisplayItemBase_UnionUnion FromIVisualNovelDisplayItemPrefab(IVisualNovelDisplayItemPrefabT _ivisualnoveldisplayitemprefab)
	{
		return new IVisualNovelDisplayItemBase_UnionUnion
		{
			Type = IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemPrefab,
			Value = _ivisualnoveldisplayitemprefab
		};
	}

	public IVisualNovelDisplayItemCloseT AsIVisualNovelDisplayItemClose()
	{
		return As<IVisualNovelDisplayItemCloseT>();
	}

	public static IVisualNovelDisplayItemBase_UnionUnion FromIVisualNovelDisplayItemClose(IVisualNovelDisplayItemCloseT _ivisualnoveldisplayitemclose)
	{
		return new IVisualNovelDisplayItemBase_UnionUnion
		{
			Type = IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemClose,
			Value = _ivisualnoveldisplayitemclose
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisualNovelDisplayItemBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemBase => IVisualNovelDisplayItemBase.Pack(builder, _o.AsIVisualNovelDisplayItemBase()).Value, 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemImage => IVisualNovelDisplayItemImage.Pack(builder, _o.AsIVisualNovelDisplayItemImage()).Value, 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemPrefab => IVisualNovelDisplayItemPrefab.Pack(builder, _o.AsIVisualNovelDisplayItemPrefab()).Value, 
			IVisualNovelDisplayItemBase_Union.IVisualNovelDisplayItemClose => IVisualNovelDisplayItemClose.Pack(builder, _o.AsIVisualNovelDisplayItemClose()).Value, 
			_ => 0, 
		};
	}
}
