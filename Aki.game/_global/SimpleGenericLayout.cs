using System;
using System.Collections.Generic;
using UnrealEngine;

public class SimpleGenericLayout
{
	public readonly UUILayoutBase? Layout;

	private readonly UUIItem? SrcItem;

	private readonly List<UUIItem> ItemList = new List<UUIItem>();

	private int DisplayCount;

	public SimpleGenericLayout(UUILayoutBase layout)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Layout = layout;
		UUIItem attachUIChild = ((ULGUIBehaviour)layout).RootUIComp.Get().GetAttachUIChild(0);
		if (attachUIChild == null || !((UnrealObject)attachUIChild).IsValid())
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)44, "Layout下不存在有效的子节点", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SrcItem = attachUIChild;
		ItemList.Add(SrcItem);
	}

	public void RebuildLayout(int length)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (SrcItem == null || !((UnrealObject)SrcItem).IsValid())
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)44, "Layout下不存在有效的子节点", default(ReadOnlySpan<(string, object)>));
		}
		DisplayCount = length;
		UUIItem parent = ((ULGUIBehaviour)Layout).RootUIComp.Get();
		for (int i = ItemList.Count; i < DisplayCount; i++)
		{
			UUIItem item = LguiUtil.Instance.CopyItem(SrcItem, (USceneComponent?)(object)parent);
			ItemList.Add(item);
		}
		for (int j = 0; j < DisplayCount; j++)
		{
			ItemList[j].SetUIActive(true);
		}
		for (int k = DisplayCount; k < ItemList.Count; k++)
		{
			ItemList[k].SetUIActive(false);
		}
	}

	public int GetDisplayCount()
	{
		return DisplayCount;
	}

	public List<UUIItem>? GetItemList()
	{
		return ItemList;
	}

	public void SetActive(bool active)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)Layout).RootUIComp.Get().SetUIActive(active);
	}
}
