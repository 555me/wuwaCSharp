using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GiftPackageItem : UiPanelBase
{
	private class EGiftPackageItem
	{
		public const int CommonItemSimpleGrid = 0;

		public const int Name = 1;

		public const int Count = 2;
	}

	protected CommonItemSmallItemGrid? CommonItemSimpleGrid;

	protected int ItemId;

	public void Initialize(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CommonItemSimpleGrid = new CommonItemSmallItemGrid();
		CommonItemSimpleGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
	}

	public void SetBelongViewName(EUiViewName viewName)
	{
	}

	public void UpdateItem(int itemId, int count)
	{
		ItemId = itemId;
		CommonItemSimpleGrid.RefreshByConfigId(itemId);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		GetText(1).ShowTextNew(itemConfigData.Name);
		LguiUtil.Instance.SetLocalText(GetText(2), "Quantity", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
	}

	protected override void OnBeforeDestroy()
	{
	}
}
