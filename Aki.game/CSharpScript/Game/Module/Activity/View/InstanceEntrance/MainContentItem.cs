using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

internal class MainContentItem : UiPanelBase
{
	private enum EMainContentComponent
	{
		Toggle,
		OffsetItem,
		IconTexture,
		Title,
		DisplayGridItem,
		PointItem,
		FinishItem,
		LockItem,
		SubTitle,
		RedDotItem
	}

	private ActivityEntranceItemData? ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickExtendToggle));
		BtnBindInfo = list2;
	}

	public void RefreshView(ActivityEntranceItemData data)
	{
		ItemData = data;
		RefreshToggleState(data);
		RefreshPointItem(data);
		RefreshLockItem(data);
		RefreshFinishItem(data);
		RefreshOffsetItem(data);
		RefreshDifficultIcon(data);
		RefreshTitle(data);
		RefreshSubTitle(data);
		RefreshDisplayGrid(data);
		RefreshRedDotState(data);
	}

	private void RefreshToggleState(ActivityEntranceItemData data)
	{
		bool selectState = data.GetSelectState();
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selectState ? 1 : 0), false, false, false);
		}
	}

	private void OnClickExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			bool flag = ItemData.HaveChildData();
			ItemData.GetSelectCallBack()?.Invoke(ItemData.GetSelectDataIndex());
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.RefreshActivityEntranceScroller, ItemData.GetSelectUiLogicIndex());
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.RefreshActivityEntranceItemContent, ItemData.GetSelectUiLogicIndex());
			}
		}
	}

	private void RefreshPointItem(ActivityEntranceItemData data)
	{
		bool selectState = data.GetSelectState();
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(selectState);
		}
	}

	private void RefreshLockItem(ActivityEntranceItemData data)
	{
		bool lockState = data.GetLockState();
		GetItem(7).SetUIActive(lockState);
	}

	private void RefreshFinishItem(ActivityEntranceItemData data)
	{
		bool finishState = data.GetFinishState();
		GetItem(6).SetUIActive(finishState);
	}

	private void RefreshOffsetItem(ActivityEntranceItemData data)
	{
		bool flag = data.HaveChildData();
		bool selectState = data.GetSelectState();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag & selectState);
		}
	}

	private void RefreshDifficultIcon(ActivityEntranceItemData data)
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		string instanceDifficultIconPath = data.GetInstanceDifficultIconPath();
		if (instanceDifficultIconPath != null)
		{
			SetTextureByPath(instanceDifficultIconPath, GetTexture(2));
		}
	}

	private void RefreshTitle(ActivityEntranceItemData data)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText("", true);
		}
		string instanceName = data.GetInstanceName();
		if (!(instanceName == ""))
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(instanceName, true);
			}
		}
	}

	private void RefreshSubTitle(ActivityEntranceItemData data)
	{
		if (data.GetLockState())
		{
			string unLockDesc = data.GetUnLockDesc();
			UUIText? text = GetText(8);
			if (text != null)
			{
				text.SetText(unLockDesc, true);
			}
		}
		else
		{
			string subTitle = data.GetSubTitle();
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText(subTitle, true);
			}
		}
	}

	private void RefreshDisplayGrid(ActivityEntranceItemData data)
	{
		bool uIActive = data.HaveChildData();
		GetItem(4).SetUIActive(uIActive);
	}

	private void RefreshRedDotState(ActivityEntranceItemData data)
	{
		bool redDotState = data.GetRedDotState();
		GetItem(9).SetUIActive(redDotState);
	}
}
