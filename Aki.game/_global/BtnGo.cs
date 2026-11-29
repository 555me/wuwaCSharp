using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BtnGo : UiPanelBase
{
	private int NeedCount;

	private int CostItemId;

	private HonamiStoryLevelInfoView? PnlSelectLv;

	private bool IsFreeSelect;

	private Dictionary<int, int> ItemCountMap = new Dictionary<int, int>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnGoBtnClick));
		BtnBindInfo = list2;
	}

	public void SetPnlSelectLv(HonamiStoryLevelInfoView panel)
	{
		PnlSelectLv = panel;
		IsFreeSelect = FunctionModel.Instance.IsOpen(10121);
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData != null)
		{
			CostItemId = activityData.OutCoinItemId;
		}
	}

	public void SetCostData(Dictionary<int, int> itemCountMap)
	{
		ItemCountMap = itemCountMap;
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(3);
		UUIText text = GetText(4);
		UUIItem? item = GetItem(5);
		int num = PnlSelectLv.GetCurSafeLeavePrice();
		if (IsFreeSelect && ItemCountMap.TryGetValue(CostItemId, out var value))
		{
			num += value;
		}
		bool uIActive = num > 0;
		item.SetUIActive(uIActive);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(CostItemId);
		if (itemConfigData != null)
		{
			SetTextureByPath(itemConfigData.Icon, texture);
			NeedCount = num;
			text.SetText(NeedCount.ToString(), true);
			bool flag = InventoryModel.Instance.GetItemCountByConfigId(CostItemId) >= NeedCount;
			bool flag2 = !flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}

	private void SetLoadingPerform(bool isTower)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (isTower)
		{
			HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.Tower);
			return;
		}
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData();
		if (activityData == null)
		{
			return;
		}
		if (activityData.IsAllAreaPass())
		{
			HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByTimingOnly(EHonamiStoryLoadingTimingType.FreeExplore);
			return;
		}
		int currentProgressAreaDataId = activityData.GetCurrentProgressAreaDataId();
		HonamiStoryAreaData honamiStoryAreaData = activityData.GetHonamiStoryAreaData(currentProgressAreaDataId);
		if (honamiStoryAreaData != null && honamiStoryAreaData.IsAreaCanEnter)
		{
			HonamiStoryArea value = honamiStoryAreaData.Config.Value;
			int mainBTId = value.MainBTId;
			HonamiStoryController.Instance.SetHonamiStoryLoadingInfoByBtId(mainBTId);
		}
	}

	private void OnGoBtnClick()
	{
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		if (allRoleIdList == null || allRoleIdList.Length == 0 || Array.TrueForAll(allRoleIdList, (int id) => id == 0))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_Tips_TeamUnderstaffed");
		}
		else
		{
			if (PnlSelectLv == null)
			{
				return;
			}
			if (HonamiStoryModel.Instance.GetBackPackData(1).GetOverflowCapacity() > 0)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStoryStorageFullConfirm);
				confirmBoxDataNew.FunctionMap.Add(2, OnTeamBtnClick);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
			if (InventoryModel.Instance.GetItemCountByConfigId(CostItemId) < NeedCount)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_InsufficientBalance");
				return;
			}
			bool flag = PnlSelectLv.GetCurTarget == ETarget.Tower;
			bool isBuy = PnlSelectLv.GetIsBuySafe;
			if (flag)
			{
				isBuy = false;
				if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockBtnGoRedDot, defaultValue: false))
				{
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockBtnGoRedDot, value: false);
				}
			}
			SetLoadingPerform(flag);
			HonamiStoryController.Instance.SendHonamiStoryItemEnterRequest(flag, PnlSelectLv.GetCurDangerLv, isBuy);
		}
	}

	public void SetRedDotShow(bool isShow)
	{
		GetItem(2).SetUIActive(isShow);
	}

	private void OnTeamBtnClick()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryController.Instance.OpenHonamiStoryBag();
	}
}
