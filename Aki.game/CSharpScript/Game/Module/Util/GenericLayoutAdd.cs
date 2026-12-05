using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class GenericLayoutAdd<T> where T : UiPanelBase
{
	private readonly UUILayoutBase? ProxyLayout;

	private readonly TLayoutRefresh<T>? RefreshFunction;

	private readonly Dictionary<int, UUIItem> OriginalItemMap = new Dictionary<int, UUIItem>();

	private readonly List<UUIItem> CopyListItem = new List<UUIItem>();

	private readonly Dictionary<int, Dictionary<object, UiPanelBase>> ItemMap = new Dictionary<int, Dictionary<object, UiPanelBase>>();

	public GenericLayoutAdd(UUILayoutBase layout, TLayoutRefresh<T> refreshFunction)
	{
		ProxyLayout = layout;
		RefreshFunction = refreshFunction;
		SaveOriginal();
	}

	private void SaveOriginal()
	{
		if (ProxyLayout == null)
		{
			return;
		}
		TArray<UUIItem> attachUIChildren = GetRootUiItem().GetAttachUIChildren();
		int i = 0;
		for (int num = attachUIChildren.Num(); i < num; i++)
		{
			UUIItem val = attachUIChildren.Get(i);
			if (val != null)
			{
				val.SetUIActive(false);
			}
			OriginalItemMap[i] = val;
		}
	}

	private UUIItem GetRootUiItem()
	{
		return ((ULGUIBehaviour)ProxyLayout).GetRootComponent();
	}

	public void AddItemToLayout(object[] dataList, int hierarchyIndex = 0)
	{
		if (!OriginalItemMap.TryGetValue(hierarchyIndex, out UUIItem value))
		{
			Log.Instance.Error((ELogModule)70, (ELogAuthor)10, "查找不到对应HierarchyIndex的UIItem", default(ReadOnlySpan<(string, object)>));
			return;
		}
		value.SetUIActive(true);
		if (!ItemMap.TryGetValue(hierarchyIndex, out Dictionary<object, UiPanelBase> value2))
		{
			value2 = new Dictionary<object, UiPanelBase>();
			ItemMap[hierarchyIndex] = value2;
		}
		int i = 0;
		for (int num = dataList.Length; i < num; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(value, (USceneComponent?)(object)GetRootUiItem());
			ILayoutItem<T> layoutItem = RefreshFunction(dataList[i], val, i, hierarchyIndex);
			value2[layoutItem.Key] = layoutItem.Value;
			CopyListItem.Add(val);
		}
		value.SetUIActive(false);
	}

	public UiPanelBase? GetLayoutItemByKey(object key, int hierarchyIndex = 0)
	{
		if (ItemMap.TryGetValue(hierarchyIndex, out Dictionary<object, UiPanelBase> value))
		{
			value.TryGetValue(key, out var value2);
			return value2;
		}
		return null;
	}

	public Dictionary<object, UiPanelBase>? GetLayoutItemMap(int hierarchyIndex = 0)
	{
		ItemMap.TryGetValue(hierarchyIndex, out Dictionary<object, UiPanelBase> value);
		return value;
	}

	public void ClearChildren()
	{
		foreach (Dictionary<object, UiPanelBase> value in ItemMap.Values)
		{
			foreach (UiPanelBase value2 in value.Values)
			{
				value2.Destroy();
			}
			value.Clear();
		}
		ItemMap.Clear();
		foreach (UUIItem item in CopyListItem)
		{
			ActorSystem.Instance.Put("GenericLayoutAdd.ClearChildren", ((UActorComponent)item).GetOwner(), (TClearFunction)null);
		}
		CopyListItem.Clear();
	}
}
