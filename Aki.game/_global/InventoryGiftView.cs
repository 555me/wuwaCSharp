using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InventoryGiftView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EInventoryGiftViewDefine
	{
		TitleText,
		ConfirmButton,
		ConfirmErrorButton,
		LoopScrollView,
		LoopScrollItem,
		DescText,
		CancelButton,
		NumberSelect
	}

	private LoopScrollView<InventoryGiftItem, GiftItemData>? LoopScrollView;

	private GiftItemData[] ItemList = Array.Empty<GiftItemData>();

	private List<GiftItemData> SelectedItemList = new List<GiftItemData>();

	private InventoryGiftData? InventoryGiftData;

	private UUIInteractionGroup? ConfirmButtonInteractionGroup;

	private UUIButtonComponent? ConfirmButton;

	private UUIButtonComponent? ConfirmErrorButton;

	private UUIText? DescText;

	private UUIText? TitleText;

	private NumberSelectComponent? NumberSelect;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickConfirm));
		num++;
		span2[num] = (2, new Action(OnClickErrorConfirm));
		num++;
		span2[num] = (6, new Action(ClickClose));
		BtnBindInfo = list2;
	}

	protected void ClickClose()
	{
		UiManager.Instance.CloseView(EUiViewName.InventoryGiftView);
	}

	protected void OnClickConfirm()
	{
		List<int> list = new List<int>();
		int count = SelectedItemList.Count;
		for (int i = 0; i < count; i++)
		{
			list.Add(SelectedItemList[i].ItemId);
		}
		InventoryGiftController.Instance.SendItemGiftUseRequest(InventoryGiftData.ConfigId, NumberSelect?.GetSelectNumber() ?? 1, list.ToArray());
	}

	protected void OnClickErrorConfirm()
	{
		int availableNum = InventoryGiftData.GiftPackage.AvailableNum;
		ScrollingTipsController.Instance.ShowTipsById("SelectGiftItem", availableNum);
	}

	protected override void OnStart()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		InventoryGiftData = OpenParam as InventoryGiftData;
		ItemList = InventoryGiftData.ItemList;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		LoopScrollView = new LoopScrollView<InventoryGiftItem, GiftItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		LoopScrollView.ReloadProxyData(GetScrollViewData, ItemList.Length, cacheData: false);
		ConfirmButton = GetButton(1);
		ConfirmErrorButton = GetButton(2);
		UActorComponent componentByClass = ((UActorComponent)ConfirmButton).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		ConfirmButtonInteractionGroup = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		DescText = GetText(5);
		TitleText = GetText(0);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(InventoryGiftData.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(TitleText, itemConfigData.Name);
		NumberSelect = new NumberSelectComponent(GetItem(7));
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = InventoryModel.Instance.GetItemCountByConfigId(InventoryGiftData.ConfigId),
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = (int _) =>
			{
			}
		};
		if (CheckIfGiftItem())
		{
			NumberSelect.SetLimitMaxValue(CommonConfig.Instance.GetGiftMaxNineNineNine());
		}
		NumberSelect.Init(data);
		if (InventoryGiftData.InitializedSelectedId.HasValue)
		{
			for (int num = 0; num < ItemList.Length; num++)
			{
				GiftItemData giftItemData = ItemList[num];
				if (giftItemData.ItemId == InventoryGiftData.InitializedSelectedId)
				{
					SelectedItemList.Add(giftItemData);
					LoopScrollView.ScrollToGridIndex(num, playGridAnim: false);
					LoopScrollView.SelectGridProxy(num, fireEvent: true);
					break;
				}
			}
		}
		if (InventoryGiftData.SelectedCount.HasValue)
		{
			NumberSelect.ChangeValue(InventoryGiftData.SelectedCount.Value);
		}
		RefreshSelectCountInfo();
	}

	private bool CheckIfGiftItem()
	{
		int configId = InventoryGiftData.ConfigId;
		if (configId == 0)
		{
			return false;
		}
		return InventoryConfig.Instance.GetItemConfigData(configId).ItemType == InventoryDefine.EItemType.Gift;
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("ItemUseCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	protected override void OnAfterShow()
	{
		if (InventoryGiftData == null)
		{
			SetConfirmButtonState(isShow: false);
			return;
		}
		int availableNum = InventoryGiftData.GiftPackage.AvailableNum;
		bool confirmButtonState = SelectedItemList.Count == availableNum;
		SetConfirmButtonState(confirmButtonState);
	}

	protected override void OnAfterHide()
	{
		UiBlurLogic.Instance.ResumeTopUiRenderAfterBlur();
	}

	protected override void OnBeforeDestroy()
	{
		LoopScrollView = null;
		ItemList = Array.Empty<GiftItemData>();
		SelectedItemList = new List<GiftItemData>();
		InventoryGiftData = null;
		ConfirmButtonInteractionGroup = null;
		ConfirmButton = null;
		ConfirmErrorButton = null;
		DescText = null;
		TitleText = null;
		NumberSelect?.Destroy();
		NumberSelect = null;
	}

	private InventoryGiftItem InitItem()
	{
		InventoryGiftItem inventoryGiftItem = new InventoryGiftItem();
		inventoryGiftItem.Initialize();
		inventoryGiftItem.SetOnToggleStateChangeFunction(OnToggleStateChangeFunction);
		inventoryGiftItem.SetOnReduceFunction(OnReduceFunction);
		inventoryGiftItem.SetIsSelectOn(OnIsSelectOnFunction);
		return inventoryGiftItem;
	}

	private GiftItemData GetScrollViewData(int gridIndex)
	{
		return ItemList[gridIndex];
	}

	protected void OnToggleStateChangeFunction(UUIExtendToggle toggle, UUIButtonComponent reduceButton, bool isSelected, GiftItemData itemData)
	{
		int availableNum = InventoryGiftData.GiftPackage.AvailableNum;
		if (isSelected)
		{
			if (SelectedItemList.Count == availableNum)
			{
				GiftItemData giftItemData = SelectedItemList[0];
				SelectedItemList.RemoveAt(0);
				LoopScrollView?.UnsafeGetGridProxy(ListExtensions.IndexOf<GiftItemData>((IReadOnlyList<GiftItemData>)ItemList, giftItemData))?.RefreshSelectState();
			}
			SelectedItemList.Add(itemData);
		}
		else
		{
			int index = SelectedItemList.IndexOf(itemData);
			SelectedItemList.RemoveAt(index);
		}
		RefreshSelectCountInfo();
	}

	protected void OnReduceFunction(GiftItemData itemData)
	{
		int num = SelectedItemList.IndexOf(itemData);
		if (num != -1)
		{
			SelectedItemList.RemoveAt(num);
			RefreshSelectCountInfo();
		}
	}

	protected bool OnIsSelectOnFunction(GiftItemData itemData)
	{
		return SelectedItemList.Contains(itemData);
	}

	protected void RefreshSelectCountInfo()
	{
		int availableNum = InventoryGiftData.GiftPackage.AvailableNum;
		int count = SelectedItemList.Count;
		LguiUtil.Instance.SetLocalText(DescText, "SelectRewardFromPool", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { availableNum, count, availableNum }));
		bool confirmButtonState = count == availableNum;
		SetConfirmButtonState(confirmButtonState);
	}

	private void SetConfirmButtonState(bool isShow)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ConfirmButtonInteractionGroup.SetInteractable(isShow);
		((ULGUIBehaviour)ConfirmErrorButton).RootUIComp.Get().SetUIActive(!isShow);
	}
}
