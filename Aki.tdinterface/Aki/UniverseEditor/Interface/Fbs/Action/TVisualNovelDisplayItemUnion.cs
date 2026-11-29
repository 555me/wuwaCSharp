using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVisualNovelDisplayItemUnion
{
	public TVisualNovelDisplayItem Type { get; set; }

	public object Value { get; set; }

	public TVisualNovelDisplayItemUnion()
	{
		Type = TVisualNovelDisplayItem.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisualNovelDisplayItemCloseT AsIVisualNovelDisplayItemClose()
	{
		return As<IVisualNovelDisplayItemCloseT>();
	}

	public static TVisualNovelDisplayItemUnion FromIVisualNovelDisplayItemClose(IVisualNovelDisplayItemCloseT _ivisualnoveldisplayitemclose)
	{
		return new TVisualNovelDisplayItemUnion
		{
			Type = TVisualNovelDisplayItem.IVisualNovelDisplayItemClose,
			Value = _ivisualnoveldisplayitemclose
		};
	}

	public IVisualNovelDisplayItemImageT AsIVisualNovelDisplayItemImage()
	{
		return As<IVisualNovelDisplayItemImageT>();
	}

	public static TVisualNovelDisplayItemUnion FromIVisualNovelDisplayItemImage(IVisualNovelDisplayItemImageT _ivisualnoveldisplayitemimage)
	{
		return new TVisualNovelDisplayItemUnion
		{
			Type = TVisualNovelDisplayItem.IVisualNovelDisplayItemImage,
			Value = _ivisualnoveldisplayitemimage
		};
	}

	public IVisualNovelDisplayItemPrefabT AsIVisualNovelDisplayItemPrefab()
	{
		return As<IVisualNovelDisplayItemPrefabT>();
	}

	public static TVisualNovelDisplayItemUnion FromIVisualNovelDisplayItemPrefab(IVisualNovelDisplayItemPrefabT _ivisualnoveldisplayitemprefab)
	{
		return new TVisualNovelDisplayItemUnion
		{
			Type = TVisualNovelDisplayItem.IVisualNovelDisplayItemPrefab,
			Value = _ivisualnoveldisplayitemprefab
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisualNovelDisplayItemUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisualNovelDisplayItem.IVisualNovelDisplayItemClose => IVisualNovelDisplayItemClose.Pack(builder, _o.AsIVisualNovelDisplayItemClose()).Value, 
			TVisualNovelDisplayItem.IVisualNovelDisplayItemImage => IVisualNovelDisplayItemImage.Pack(builder, _o.AsIVisualNovelDisplayItemImage()).Value, 
			TVisualNovelDisplayItem.IVisualNovelDisplayItemPrefab => IVisualNovelDisplayItemPrefab.Pack(builder, _o.AsIVisualNovelDisplayItemPrefab()).Value, 
			_ => 0, 
		};
	}
}
