using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class HonamiStoryItemGridItem : UiPanelBase
{
	private enum EItem
	{
		Toggle,
		TexIcon,
		PanelState,
		PanelGrid,
		PanelTips,
		PanelOffset
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action? OnClickedGridTipsCb;

	public UUIExtendToggle DraggableComponent;

	protected EHonamiStoryBackpackType BackpackType = EHonamiStoryBackpackType.Backpack;

	protected HonamiStoryItemLockStateItem? LockItem;

	protected HonamiStoryItemSellAllItem? SellItem;

	protected HonamiStoryItemSellValueItem? SellValueItem;

	protected UiPanelBase? OverflowItem;

	protected HonamiStoryDragItemFrameItem? DragGridFrame;

	private bool IsForDrag;

	private bool CanOpenTips = true;

	protected HonamiStoryItemDataBase? ItemData;

	public HonamiStoryItemGridItem(HonamiStoryItemDataBase? itemData)
	{
		ItemData = itemData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickedToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (IsForDrag)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((ULGUIBehaviour)extendToggle).SetEnable(false);
			}
		}
		else
		{
			DraggableComponent = GetExtendToggle(0);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LockItem = null;
	}

	public void Refresh(HonamiStoryItemDataBase data, bool needCheckOverflow)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		HonamiStoryModel instance = HonamiStoryModel.Instance;
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			bool flag = (IsForDrag ? data.GetIsDragCross() : data.GetIsCross());
			int baseGridWidth = data.GetBaseGridWidth(flag);
			int baseGridHeight = data.GetBaseGridHeight(flag);
			int num = 0;
			int num2 = 0;
			if (BackpackType != EHonamiStoryBackpackType.Player)
			{
				EHonamiStoryBackpack backpackId = HonamiStoryDefine.Instance.HonamiBackpackTypeMap[BackpackType];
				HonamiStoryBackpackData backPackData = instance.GetBackPackData((int)backpackId);
				num = backPackData.GetCellWidth() * baseGridWidth + (baseGridWidth - 1) * backPackData.GetCellHorizontalInterval();
				num2 = backPackData.GetCellHeight() * baseGridHeight + (baseGridHeight - 1) * backPackData.GetCellVerticalInterval();
			}
			else
			{
				HonamiStoryPlayerBackpackData playerBackpackData = instance.GetPlayerBackpackData();
				num = playerBackpackData.GetCellWidth() * baseGridWidth + (baseGridWidth - 1) * playerBackpackData.GetCellHorizontalInterval();
				num2 = playerBackpackData.GetCellHeight() * baseGridHeight + (baseGridHeight - 1) * playerBackpackData.GetCellVerticalInterval();
			}
			RootItem.SetWidth((float)num);
			RootItem.SetHeight((float)num2);
			((UUIItem)texture).SetWidth((float)(flag ? num2 : num));
			((UUIItem)texture).SetHeight((float)(flag ? num : num2));
			SetTextureShowUntilLoaded(data.GetIconBackpack(), texture);
			((UUIItem)texture).SetUIActive(true);
			FRotator val = (flag ? instance.TransRotation : instance.NormalRotation);
			((UUIItem)texture).SetUIRelativeRotation(ref val);
			RefreshLogicData();
		}
	}

	public UUIItem GetPanelForHover()
	{
		return GetItem(5);
	}

	protected void SetLockItemEnable(bool isLock, bool needMask)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (IsForDrag)
		{
			return;
		}
		LockItem?.SetUiActive(isLock);
		if (ItemData != null)
		{
			LockItem?.RefreshMask(needMask, ItemData, BackpackType);
		}
		if (isLock && LockItem == null && ItemData != null)
		{
			LockItem = new HonamiStoryItemLockStateItem();
			UniTaskExtensions.ContinueWith(LockItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemTagLock", RootItem), (Action)(() =>
			{
				LockItem?.SetUiActive(isLock);
				LockItem?.RefreshMask(needMask, ItemData, BackpackType);
			}));
		}
	}

	protected void SetSellItemEnable(bool isSell)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		SellItem?.SetUiActive(isSell);
		if (ItemData != null)
		{
			SellItem?.SetSelected(ItemData.GetIsSelected());
		}
		SetSellItemValueEnable(isSell);
		if (isSell && SellItem == null && ItemData != null)
		{
			SellItem = new HonamiStoryItemSellAllItem();
			UniTaskExtensions.ContinueWith(SellItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemTagSell", GetItem(2)), (Action)(() =>
			{
				bool flag = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Sell && !ItemData.IsLock();
				SellItem?.SetUiActive(flag);
				SellItem?.SetSelected(flag && ItemData.GetIsSelected());
			}));
		}
	}

	protected void SetSellItemValueEnable(bool isSell)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SellValueItem?.SetUiActive(isSell);
		if (isSell && ItemData != null)
		{
			SellValueItem?.Refresh(ItemData);
		}
		if (!isSell || SellItem != null)
		{
			return;
		}
		SellValueItem = new HonamiStoryItemSellValueItem();
		UniTaskExtensions.ContinueWith(SellValueItem.CreateThenShowByResourceIdAsync("PnlItemCost", GetItem(2)), (Action)(() =>
		{
			bool flag = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Sell && ItemData != null && !ItemData.IsLock();
			SellValueItem?.SetUiActive(flag);
			if (flag && ItemData != null)
			{
				SellValueItem.Refresh(ItemData);
			}
		}));
	}

	public UUIItem GetTipsRoot()
	{
		return GetItem(4);
	}

	public HonamiStoryItemDataBase? GetData()
	{
		return ItemData;
	}

	public int GetIncId()
	{
		return ItemData?.GetIncId() ?? (-1);
	}

	public void SetBackpackType(EHonamiStoryBackpackType type)
	{
		BackpackType = type;
	}

	public EHonamiStoryBackpackType GetBackpackType()
	{
		return BackpackType;
	}

	public void SetIsForDrag(bool value)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		IsForDrag = value;
		if (value)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
			BackpackType = (flag ? EHonamiStoryBackpackType.Backpack : EHonamiStoryBackpackType.Inventory);
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
			}
			DragGridFrame = new HonamiStoryDragItemFrameItem();
			DragGridFrame.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemDrag", GetItem(2));
		}
	}

	public void SetCanOpenTips(bool value)
	{
		CanOpenTips = value;
	}

	public void SetOverFlowEnable(bool enable)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!enable)
		{
			OverflowItem?.SetUiActive(visibility: false);
		}
		else if (OverflowItem == null)
		{
			OverflowItem = new UiPanelBase();
			UniTaskExtensions.ContinueWith(OverflowItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemTagOverflow", GetItem(2)), (Action)(() =>
			{
				HonamiStoryBackpackData? backPackData = HonamiStoryModel.Instance.GetBackPackData(1);
				int row = ItemData.GetRow();
				int heightCount = backPackData.GetHeightCount(false);
				bool uiActive = row + ItemData.GetGridHeight() > heightCount;
				OverflowItem?.SetUiActive(uiActive);
			}));
		}
		else if (!OverflowItem.InAsyncLoading())
		{
			OverflowItem.SetUiActive(visibility: true);
		}
	}

	protected virtual void RefreshLogicData()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		if (ItemData != null)
		{
			SetLockItemEnable(ItemData.IsLock(), backpackLogicState == EHonamiStoryBackpackLogicState.Sell);
		}
		switch (backpackLogicState)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			SetSellItemEnable(isSell: false);
			SellItem?.SetUiActive(visibility: false);
			break;
		case EHonamiStoryBackpackLogicState.Sell:
			if (ItemData != null && ItemData.IsLock())
			{
				SetSellItemEnable(isSell: false);
			}
			else
			{
				SetSellItemEnable(isSell: true);
			}
			break;
		}
	}

	protected virtual void ExecuteDoubleClickLogic()
	{
		if (BackpackType == EHonamiStoryBackpackType.Inventory)
		{
			NormalBagDoubleClick();
		}
		else if (BackpackType == EHonamiStoryBackpackType.Backpack)
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) != null)
			{
				NormalBagDoubleClick();
			}
			else if (ItemData != null && ItemData.IsLock())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_TryDiscardLockItem");
			}
			else if (ItemData != null)
			{
				HonamiStoryModel.Instance.SetItemIntoBag(ItemData, EHonamiStoryBackpack.Backpack, EHonamiStoryBackpack.PickUpBox);
			}
		}
		else if (BackpackType == EHonamiStoryBackpackType.PickUpBox)
		{
			int position = ItemData.GetPosition();
			HonamiStoryModel.Instance.QuickPickUpFromPickUpBox(ItemData, position);
		}
	}

	protected void NormalBagDoubleClick()
	{
		if (ItemData.GetItemType() == EHonamiStoryItemType.Plugin)
		{
			int position = ItemData.GetPosition();
			if (!HonamiStoryModel.Instance.QuickEquipFromBackpack(ItemData, position))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_ShowTips_CantQuickEquip");
			}
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_CantEquipNormalItem");
		}
	}

	protected virtual void DoLogicStateFunc(EHonamiStoryBackpackLogicState state)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Sell:
			DoSellLogic();
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
		{
			HonamiStoryBackpackLogicController? backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
			HonamiStoryItemTipsBase tipsItem = backpackLogic.TipsItem;
			HonamiStoryItemDataBase itemDataOut = tipsItem.GetItemDataOut();
			backpackLogic.CloseTips();
			if (ItemData == itemDataOut)
			{
				tipsItem.SetItemDataOut(itemDataOut);
			}
			OnClickedToggle((EToggleState)0);
			break;
		}
		case EHonamiStoryBackpackLogicState.Instead:
		{
			UUIExtendToggle draggableComponent = DraggableComponent;
			if (draggableComponent != null)
			{
				draggableComponent.SetToggleState((EToggleState)0, false, false, false);
			}
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
			if (HonamiStoryModel.Instance.GetBackpackLogic().OnClickGrid(ItemData, OnTipsCallback, this))
			{
				ExecuteDoubleClickLogic();
			}
			break;
		}
		}
	}

	public void DoSellLogic()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData.IsLock())
		{
			DraggableComponent.SetToggleState((EToggleState)0, false, false, false);
			return;
		}
		HonamiStoryModel.Instance.GetBackpackLogic().RegisterSingleSellItem(ItemData);
		RefreshLogicData();
		UUIExtendToggle draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			draggableComponent.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void CancelToggleSelect()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		DraggableComponent.SetToggleState((EToggleState)0, false, false, false);
	}

	public void PlayMoveItemSeq()
	{
		if (IsForDrag && HonamiStoryUtil.IsMobileView())
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("MoveUp");
		}
	}

	protected void OnTipsCallback()
	{
		OnClickedGridTipsCb?.Invoke();
	}

	protected void OnClickedToggle(EToggleState _)
	{
		if (!CanOpenTips)
		{
			CancelToggleSelect();
			return;
		}
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		EHonamiStoryBackpackLogicState logicState = backpackLogic.GetLogicState();
		if (logicState == EHonamiStoryBackpackLogicState.Normal)
		{
			if (backpackLogic.OnClickGrid(ItemData, OnTipsCallback, this))
			{
				backpackLogic.TipsItem.SetItemDataOut(null);
				ExecuteDoubleClickLogic();
			}
		}
		else
		{
			DoLogicStateFunc(logicState);
		}
	}

	public void OnHideCallback()
	{
		CancelToggleSelect();
	}

	public void SetIsEnable(bool value)
	{
		UUIExtendToggle draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((UUISelectableComponent)draggableComponent).SetSelfInteractive(value);
		}
	}
}
