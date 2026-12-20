using System.Collections;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util.Layout;

public class GenericLayoutNew<TGenericLayoutNewItem> : GenericLayoutNewBase
{
	private readonly Dictionary<object, TGenericLayoutNewItem> ItemMap = new Dictionary<object, TGenericLayoutNewItem>();

	private readonly List<TGenericLayoutNewItem> ItemList = new List<TGenericLayoutNewItem>();

	private readonly TLayoutRefresh<TGenericLayoutNewItem>? RefreshFunction;

	protected override IDictionary GenericItemMap => ItemMap;

	protected override IList GenericItemList => ItemList;

	public GenericLayoutNew(UUILayoutBase layout, TLayoutRefresh<TGenericLayoutNewItem>? refreshFunction, UUIItem? originalItem = null)
		: base(layout, originalItem)
	{
		RefreshFunction = refreshFunction;
	}

	protected override bool RefreshAndAdd(object data, UUIItem uiItem, int index)
	{
		ILayoutItem<TGenericLayoutNewItem> layoutItem = RefreshFunction?.Invoke(data, uiItem, index);
		if (layoutItem != null && layoutItem.Value != null)
		{
			ItemMap.Add(layoutItem.Key, layoutItem.Value);
			ItemList.Add(layoutItem.Value);
			return true;
		}
		return false;
	}

	public void RebuildLayoutByDataNew(IList? data, int? length = null)
	{
		RebuildLayoutByDataNewInternal(data, data?.Count ?? 0, length);
	}

	public TGenericLayoutNewItem? GetLayoutItemByKey(object key)
	{
		return ItemMap.GetValueOrDefault(key);
	}

	public Dictionary<object, TGenericLayoutNewItem> GetLayoutItemMap()
	{
		return ItemMap;
	}

	public List<TGenericLayoutNewItem> GetLayoutItemList()
	{
		return ItemList;
	}

	public TGenericLayoutNewItem? GetLayoutItemByIndex(int index)
	{
		if (index >= 0 && index < ItemList.Count)
		{
			return ItemList[index];
		}
		return default;
	}
}
