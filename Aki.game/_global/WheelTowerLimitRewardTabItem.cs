using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerLimitRewardTabItem : UiPanelBase
{
	private int Diff = -1;

	private Action<int, UUIExtendToggle>? ToggleClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle toggle = GetExtendToggle(0);
		toggle.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)toggle.ToggleState != 1;
		}));
		WheelTowerModel.Instance.ActivityData.RecordReadReward();
	}

	public void Refresh(int diff)
	{
		Diff = diff;
		bool flag = diff == 1;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(flag ? "WheelBattleMode_Endless" : "WheelBattleMode_Normal");
		}
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		EFilterMode filterMode = ((!flag) ? EFilterMode.Normal : EFilterMode.Endless);
		int totalRewardProgress = activityData.GetTotalRewardProgress(filterMode);
		int currentRewardProgress = activityData.GetCurrentRewardProgress(filterMode);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelBattleMode_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentRewardProgress, totalRewardProgress }));
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(activityData.HasAnyRewardCanReceive(filterMode));
		}
	}

	public void SetToggleClickCallback(Action<int, UUIExtendToggle> callback)
	{
		ToggleClickCallback = callback;
	}

	public void SetToggleStateForce(bool isSelected, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		SetToggleStateForce(isSelected: false, fireEvent: false);
	}

	private void OnClickToggle(EToggleState state)
	{
		ToggleClickCallback?.Invoke(Diff, GetExtendToggle(0));
	}
}
