using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class HonamiStoryEquipGridItem : HonamiStoryGridItemBase
{
	private int Position;

	private bool IsFirstLock;

	private HonamiStorySlotLockStateItem? LockStateItem;

	private HonamiStoryItemGridPlacementItem? PlaceStateItem;

	public HonamiStoryEquipGridItem(bool needItem, HonamiStoryBackpackPanelBase? panel = null, HonamiStoryItemDataBase? itemData = null)
		: base(needItem, panel, itemData)
	{
	}

	public int GetPosition()
	{
		if (Data != null)
		{
			return Data.GetPosition();
		}
		return Position;
	}

	public bool GetIsUnlock()
	{
		HonamiStoryRoleEquipData? roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(GetPosition());
		List<HonamiStoryRoleEquipSlotData> slotList = roleItemDataByPosition.GetSlotList();
		int honamiStoryPluginIndex = roleItemDataByPosition.GetHonamiStoryPluginIndex(GetPosition());
		return slotList[honamiStoryPluginIndex].GetIsUnlock();
	}

	public (bool, bool) GetSlotUnlockConfig()
	{
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false);
		HonamiStoryRoleEquipData? roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(GetPosition());
		List<HonamiStoryRoleEquipSlotData> slotList = roleItemDataByPosition.GetSlotList();
		int honamiStoryPluginIndex = roleItemDataByPosition.GetHonamiStoryPluginIndex(GetPosition());
		HonamiStoryRoleEquipSlotData honamiStoryRoleEquipSlotData = slotList[honamiStoryPluginIndex];
		bool flag = activityData?.GetPreGuideQuestFinishState() ?? false;
		bool flag2 = !honamiStoryRoleEquipSlotData.GetIsUnlock() && (honamiStoryPluginIndex == 0 || slotList[honamiStoryPluginIndex - 1].GetIsUnlock());
		bool flag3 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		bool item = (flag & flag2) && !flag3;
		return (honamiStoryRoleEquipSlotData.GetIsUnlock(), item);
	}

	public void SetPosition(int position)
	{
		Position = position;
	}

	public override void Refresh(HonamiStoryItemDataBase? data, int position)
	{
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (data == null)
		{
			ItemGridItem?.SetUiActive(visibility: false);
			(bool, bool) slotUnlockConfig = GetSlotUnlockConfig();
			bool item = slotUnlockConfig.Item1;
			bool isFirstLock = (IsFirstLock = slotUnlockConfig.Item2);
			((UUIItem)SpriteBg).SetUIActive(item);
			SetLockEnable(!item, isFirstLock);
			if (item)
			{
				RefreshState();
			}
			ClearSequence();
			return;
		}
		SetLockEnable(isEnable: false, isFirstLock: false);
		SetCanPlaceEnable(isEnable: false);
		HonamiStoryRoleEquipData roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(GetPosition());
		if (roleItemDataByPosition == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("GetPos", GetPosition());
			buffer[1] = ("DataPos", data.GetPosition());
			buffer[2] = ("incId", data.GetIncId());
			buffer[3] = ("id", data.GetItemId());
			instance.Error((ELogModule)287, (ELogAuthor)78, "获取位置失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		bool isActive = roleItemDataByPosition.CheckRoleItemBuffIsActive((HonamiStoryEquipItemData)data);
		if (ItemGridItem == null)
		{
			UniTaskExtensions.ContinueWith(InitItemGridItem(data, -1), (Action)(() =>
			{
				PlayNewlyPickedUpSweepAnimation(data);
				UpdateActivateSequence(isActive);
			}));
			return;
		}
		ItemGridItem.SetUiActive(visibility: true);
		Nullable qualityConfig = data.GetQualityConfig();
		ItemGridItem.Refresh(data, position != -1);
		HonamiStoryItemQuality value = qualityConfig.Value;
		SetSpriteByPath(value.GridBg, SpriteBg, setSize: false);
		PlayNewlyPickedUpSweepAnimation(data);
		UpdateActivateSequence(isActive);
	}

	private void UpdateActivateSequence(bool isActive)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (isActive)
		{
			PlaySequenceByName("Activate");
		}
		else
		{
			ClearSequence();
		}
	}

	protected override HonamiStoryItemGridItem CreateGridItem(HonamiStoryItemDataBase? data)
	{
		return new HonamiStoryEquipItemGridItem(data);
	}

	protected void SetLockEnable(bool isEnable, bool isFirstLock)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (isEnable || LockStateItem != null)
		{
			if (LockStateItem == null)
			{
				LockStateItem = new HonamiStorySlotLockStateItem();
				UniTaskExtensions.ContinueWith(LockStateItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemStateAdd", RootItem), (Action)RefreshLockState);
			}
			else if (!LockStateItem.InAsyncLoading())
			{
				RefreshLockState();
			}
		}
	}

	public void RefreshLockState()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (LockStateItem != null)
		{
			(bool, bool) slotUnlockConfig = GetSlotUnlockConfig();
			bool item = slotUnlockConfig.Item1;
			bool item2 = slotUnlockConfig.Item2;
			int activityId = HonamiStoryModel.Instance.ActivityId;
			HonamiStoryRoleEquipData? roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(GetPosition());
			List<HonamiStoryRoleEquipSlotData> slotList = roleItemDataByPosition.GetSlotList();
			int honamiStoryPluginIndex = roleItemDataByPosition.GetHonamiStoryPluginIndex(GetPosition());
			HonamiStoryRoleEquipSlotData honamiStoryRoleEquipSlotData = slotList[honamiStoryPluginIndex];
			HonamiStoryPluginSlot value = HonamiStoryConfig.Instance.GetSlotUnlockConfig(honamiStoryRoleEquipSlotData.GetSlotId()).Value;
			HonamiStoryActivity value2 = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId).Value;
			int outCoinItemId = value2.OutCoinItemId;
			int num = value.ConsumeItems()[outCoinItemId];
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(outCoinItemId);
			LockStateItem.RefreshState(!item, item2, itemCountByConfigId >= num);
		}
	}

	protected void SetCanPlaceEnable(bool isEnable)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		PlaceStateItem?.SetUiActive(isEnable);
		if (isEnable)
		{
			PlaceStateItem?.Refresh();
		}
		if (!isEnable || PlaceStateItem != null)
		{
			return;
		}
		PlaceStateItem = new HonamiStoryItemGridPlacementItem();
		UniTaskExtensions.ContinueWith(PlaceStateItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemStatePut", RootItem), (Action)(() =>
		{
			EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
			bool flag = backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins || backpackLogicState == EHonamiStoryBackpackLogicState.DraggingPlugins;
			PlaceStateItem.SetUiActive(flag);
			if (flag)
			{
				PlaceStateItem.Refresh();
			}
		}));
	}

	protected override void DoClickedGridButton()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		switch (HonamiStoryModel.Instance.GetBackpackLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			if (GetIsUnlock())
			{
				break;
			}
			if (!IsFirstLock)
			{
				bool flag = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
				if (!HonamiStoryUtil.CheckInHonamiStoryDungeon() & flag)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_CantUnlockLastSlot");
				}
			}
			else
			{
				UnlockSlot();
			}
			break;
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			if (!GetIsUnlock())
			{
				HonamiStoryModel.Instance.GetBackpackLogic().CloseTips();
			}
			else
			{
				HonamiStoryModel.Instance.GetBackpackLogic().DoTipsWithPluginsInstead(GetPosition(), null);
			}
			break;
		case EHonamiStoryBackpackLogicState.Instead:
			if (!GetIsUnlock())
			{
				HonamiStoryModel.Instance.GetBackpackLogic().CloseTips();
			}
			else
			{
				HonamiStoryModel.Instance.GetBackpackLogic().DoTipsWithPluginsInstead(GetPosition(), null);
			}
			break;
		}
	}

	public void SetIsEnable(bool value)
	{
		ItemGridItem?.SetIsEnable(value);
	}

	private void UnlockSlot()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int activityId = HonamiStoryModel.Instance.ActivityId;
		HonamiStoryRoleEquipData roleEquipData = HonamiStoryModel.Instance.GetRoleItemDataByPosition(GetPosition());
		List<HonamiStoryRoleEquipSlotData> slotList = roleEquipData.GetSlotList();
		int honamiStoryPluginIndex = roleEquipData.GetHonamiStoryPluginIndex(GetPosition());
		HonamiStoryRoleEquipSlotData slotData = slotList[honamiStoryPluginIndex];
		HonamiStoryPluginSlot value = HonamiStoryConfig.Instance.GetSlotUnlockConfig(slotData.GetSlotId()).Value;
		HonamiStoryActivity value2 = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId).Value;
		int itemId = value2.OutCoinItemId;
		int needCount = value.ConsumeItems()[itemId];
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		string value3 = string.Empty;
		if (itemConfigData != null && !string.IsNullOrEmpty(itemConfigData.IconSmall))
		{
			value3 = itemConfigData.IconSmall;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<texture=");
		stringBuilder.Append(value3);
		stringBuilder.Append("/>");
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStorySlotUnlockConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, Cb);
		confirmBoxDataNew.SetTextArgs(needCount.ToString(), stringBuilder.ToString());
		if (InventoryModel.Instance.GetItemCountByConfigId(itemId) < needCount)
		{
			confirmBoxDataNew.SetTipsBgRed = true;
			confirmBoxDataNew.SetTableTextArgNew("Text_NotEnoughItem_Text");
			confirmBoxDataNew.InteractionMap[1] = false;
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Cb()
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			if (needCount > itemCountByConfigId)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughMoney");
			}
			else
			{
				UniTaskExtensions.ContinueWith<bool>(HonamiStoryController.Instance.RequestHonamiStoryUnlockSlot(slotData, roleEquipData.GetPosition()), (Action<bool>)((bool flag) =>
				{
					if (flag)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_SlotUnlock");
					}
				}));
			}
		}
	}

	public void RefreshState()
	{
		switch (HonamiStoryModel.Instance.GetBackpackLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity28/HonamiStory/HonamiStoryBackpack/SP_GridEmpty.SP_GridEmpty", SpriteBg, setSize: false);
			SetCanPlaceEnable(isEnable: false);
			break;
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
		case EHonamiStoryBackpackLogicState.DraggingPlugins:
			SetCanPlaceEnable(!Info.Instance.IsInGamepad());
			break;
		case EHonamiStoryBackpackLogicState.Tips:
			SetCanPlaceEnable(isEnable: false);
			break;
		case EHonamiStoryBackpackLogicState.Instead:
			SetCanPlaceEnable(isEnable: true);
			break;
		}
	}

	protected override void OnBtnPointDown()
	{
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "AddBtn" && LockStateItem != null && LockStateItem.IsUiActiveInHierarchy() && IsFirstLock)
		{
			UUIItem btnItem = GetBtnItem();
			if (btnItem == null)
			{
				return null;
			}
			return new UUIItem[2] { btnItem, btnItem };
		}
		return null;
	}
}
