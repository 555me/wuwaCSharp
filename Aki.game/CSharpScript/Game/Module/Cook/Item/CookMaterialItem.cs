using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.Item;

public class CookMaterialItem : UiPanelBase
{
	private enum ECookMaterialItemWrapComponents
	{
		ContentItem
	}

	private CookMaterialItemContent? ContentItem;

	private int Index;

	private Action<ISingleItemInfo, int>? OnClickedCallback;

	private ISingleItemInfo? CookItemData;

	public void BindOnClickedCallback(Action<ISingleItemInfo, int> onClicked)
	{
		OnClickedCallback = null;
		OnClickedCallback = onClicked;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ContentItem = new CookMaterialItemContent();
		ContentItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
		ContentItem.ClickDelegate = null;
		ContentItem.ClickDelegate = OnClick;
	}

	public void Update(ISingleItemInfo data, int index)
	{
		CookItemData = data;
		ContentItem.Update(data);
		Index = index;
	}

	private void OnClick()
	{
		OnClickedCallback?.Invoke(CookItemData, Index);
	}

	public void UpdateSelectedState(int index)
	{
		if (index == Index)
		{
			ContentItem.SetSelect();
		}
		else
		{
			ContentItem.SetDelect();
		}
	}

	public void RefreshNeed(int num = 1)
	{
		ContentItem.RefreshNeed(num);
	}

	protected override void OnBeforeDestroy()
	{
		ContentItem.Destroy();
	}
}
