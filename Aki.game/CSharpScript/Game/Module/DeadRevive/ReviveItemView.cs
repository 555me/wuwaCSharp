using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveItemView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EConfirmBoxViewDefine
	{
		public const int SecondaryContentText = 0;

		public const int ConfirmButton = 1;

		public const int PropScrollView = 2;
	}

	protected GenericScrollView<ReviveSmallItemGrid>? PropScrollView;

	protected Dictionary<int, int>? ItemIdMap;

	protected int SelectedItemId = -1;

	private int RoleId = -1;

	private ReviveSmallItemGrid? SelectedItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ButtonOnClick));
		BtnBindInfo = list2;
	}

	private void OnClose()
	{
		ConfirmBoxButtonClick();
	}

	protected override void OnStart()
	{
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		ReviveItemData reviveItemData = OpenParam as ReviveItemData;
		RoleId = reviveItemData.PlayerId;
		SelectedItemId = reviveItemData.ChoseId;
		ItemIdMap = new Dictionary<int, int>();
		foreach (int itemId in reviveItemData.ItemIdList)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			if (itemCountByConfigId > 0)
			{
				ItemIdMap.Add(itemId, itemCountByConfigId);
			}
		}
		PropScrollView = new GenericScrollView<ReviveSmallItemGrid>(GetScrollViewWithScrollbar(2), CreatePropItem);
		InitPropItem();
	}

	protected void InitPropItem()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		int count = ItemIdMap.Count;
		((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(count > 0);
		if (count == 0)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		int index = 0;
		foreach (KeyValuePair<int, int> item in ItemIdMap)
		{
			int key = item.Key;
			int value = item.Value;
			list.Add((key, value));
			if (SelectedItemId == key)
			{
				index = list.Count - 1;
			}
		}
		PropScrollView.RefreshByData(list);
		ReviveSmallItemGrid reviveSmallItemGrid = PropScrollView.GetScrollItemList()[index];
		reviveSmallItemGrid.SetSelected(bSelected: true);
		SetSelectedItemGrid(reviveSmallItemGrid);
	}

	private ILayoutItem<ReviveSmallItemGrid> CreatePropItem(object tempData, UUIItem uiItem, int index)
	{
		(int, int)? tuple = tempData as (int, int)?;
		ReviveSmallItemGrid reviveSmallItemGrid = new ReviveSmallItemGrid();
		reviveSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		reviveSmallItemGrid.BindOnExtendToggleStateChanged(OnItemExtendToggleStateChanged);
		reviveSmallItemGrid.Refresh(tuple.Value.Item1, tuple.Value.Item2);
		return new LayoutItem<ReviveSmallItemGrid>
		{
			Key = index,
			Value = reviveSmallItemGrid
		};
	}

	protected override void OnBeforeDestroy()
	{
		if (ItemIdMap != null)
		{
			ItemIdMap.Clear();
		}
		SelectedItemId = -1;
		RoleId = -1;
		PropScrollView.ClearChildren();
	}

	protected void ConfirmBoxButtonClick()
	{
		CloseMe();
	}

	private void OnItemExtendToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		ReviveSmallItemGrid selectedItemGrid = callbackParameter.MediumItemGrid as ReviveSmallItemGrid;
		SetSelectedItemGrid(selectedItemGrid);
	}

	private void SetSelectedItemGrid(ReviveSmallItemGrid itemGrid)
	{
		if (itemGrid != null)
		{
			SelectedItemGrid?.SetSelected(bSelected: false);
			SelectedItemGrid = itemGrid;
			SelectedItemId = itemGrid.ItemId.Value;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(SelectedItemId);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), itemConfigData.AttributesDescription);
		}
	}

	private void ButtonOnClick()
	{
		if (SelectedItemId == -1)
		{
			ScrollingTipsController.Instance.ShowTipsById("ReviveItemNotClick");
			return;
		}
		BuffItemControl.Instance.RequestUseBuffItem(SelectedItemId, 1, RoleId);
		CloseMe();
	}
}
