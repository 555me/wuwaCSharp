using System;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class HonamiStoryEquipItemGridItem : HonamiStoryItemGridItem
{
	private UiPanelBase? ReplaceItem;

	public HonamiStoryEquipItemGridItem(HonamiStoryItemDataBase? itemData)
		: base(itemData)
	{
		ItemData = itemData;
	}

	protected override void RefreshLogicData()
	{
		SetLockItemEnable(ItemData.IsLock(), needMask: false);
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		SetReplaceEnable(backpackLogicState == EHonamiStoryBackpackLogicState.Instead);
	}

	protected override void ExecuteDoubleClickLogic()
	{
		EHonamiStoryBackpack toBackpack = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		if (!HonamiStoryModel.Instance.SetItemIntoBag(ItemData, EHonamiStoryBackpack.Player, toBackpack))
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
			}
			else
			{
				HonamiStoryModel.Instance.SetItemIntoBag(ItemData, EHonamiStoryBackpack.Player, EHonamiStoryBackpack.PickUpBox);
			}
		}
	}

	protected override void DoLogicStateFunc(EHonamiStoryBackpackLogicState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Instead:
		{
			HonamiStoryBackpackLogicController? backpackLogic2 = HonamiStoryModel.Instance.GetBackpackLogic();
			int position = ItemData.GetPosition();
			backpackLogic2.DoTipsWithPluginsInstead(position, ItemData);
			CancelToggleSelect();
			break;
		}
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
		{
			HonamiStoryBackpackLogicController? backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
			HonamiStoryItemTipsBase tipsItem = backpackLogic.TipsItem;
			HonamiStoryItemDataBase itemDataOut = tipsItem.GetItemDataOut();
			backpackLogic?.CloseTips();
			if (ItemData == itemDataOut)
			{
				tipsItem.SetItemDataOut(itemDataOut);
			}
			OnClickedToggle((EToggleState)0);
			break;
		}
		}
	}

	protected void SetReplaceEnable(bool isEnable)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ReplaceItem?.SetUiActive(isEnable);
		if (isEnable && ReplaceItem == null)
		{
			ReplaceItem = new UiPanelBase();
			UniTaskExtensions.ContinueWith(ReplaceItem.CreateThenShowByResourceIdAsync("SprChange", RootItem), (Action)(() =>
			{
				bool uiActive = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Instead;
				ReplaceItem?.SetUiActive(uiActive);
			}));
		}
	}
}
