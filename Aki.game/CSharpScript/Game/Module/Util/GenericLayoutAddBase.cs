using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class GenericLayoutAddBase
{
	protected readonly UUILayoutBase? ProxyLayout;

	protected readonly Dictionary<int, UUIItem> OriginalItemMap = new Dictionary<int, UUIItem>();

	protected readonly List<UUIItem> CopyListItem = new List<UUIItem>();

	protected readonly Dictionary<int, Dictionary<object, UiPanelBase>> ItemMap = new Dictionary<int, Dictionary<object, UiPanelBase>>();

	protected GenericLayoutAddBase(UUILayoutBase layout)
	{
		ProxyLayout = layout;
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

	protected UUIItem GetRootUiItem()
	{
		return ((ULGUIBehaviour)ProxyLayout).GetRootComponent();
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
