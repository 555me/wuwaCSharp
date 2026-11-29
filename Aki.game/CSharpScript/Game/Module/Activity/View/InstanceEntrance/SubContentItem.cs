using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

internal class SubContentItem : UiPanelBase
{
	private enum ESubContentComponent
	{
		Toggle,
		IconTexture,
		DescText,
		LockItem,
		FinishItem
	}

	private ActivityEntranceItemData? ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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
		RefreshToggleState(ItemData);
		RefreshLockItem(ItemData);
		RefreshFinishItem(ItemData);
		RefreshDifficultIcon(ItemData);
		RefreshDescText(ItemData);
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

	private void RefreshLockItem(ActivityEntranceItemData data)
	{
		bool lockState = data.GetLockState();
		GetItem(3).SetUIActive(lockState);
	}

	private void RefreshFinishItem(ActivityEntranceItemData data)
	{
		bool finishState = data.GetFinishState();
		GetItem(4).SetUIActive(finishState);
	}

	private void RefreshDifficultIcon(ActivityEntranceItemData data)
	{
		string instanceDifficultIconPath = data.GetInstanceDifficultIconPath();
		if (instanceDifficultIconPath != null)
		{
			SetTextureByPath(instanceDifficultIconPath, GetTexture(1));
		}
	}

	private void RefreshDescText(ActivityEntranceItemData data)
	{
		if (data.GetLockState())
		{
			string unLockDesc = data.GetUnLockDesc();
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(unLockDesc, true);
			}
		}
		else
		{
			string desc = data.GetDesc();
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(desc, true);
			}
		}
	}

	public void OnClickExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ItemData.GetSelectCallBack()?.Invoke(ItemData.GetSelectDataIndex());
		}
	}
}
