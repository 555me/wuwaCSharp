using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerLimitRewardItem : GridProxyAbstract<int>
{
	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private Action? OnClickReceiveCallback;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickReceive));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new CommonItemSmallItemGrid());
	}

	public override void Refresh(int rewardId, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Nullable rewardConfigById = WheelTowerConfig.Instance.GetRewardConfigById(rewardId);
		if (!rewardConfigById.HasValue)
		{
			return;
		}
		UUIText? text = GetText(0);
		NewTowerScoreReward value;
		if (text != null)
		{
			value = rewardConfigById.Value;
			text.ShowTextNew(value.Desc);
		}
		GenericLayout<CommonItemSmallItemGrid, TItem>? rewardLayout = RewardLayout;
		if (rewardLayout != null)
		{
			RewardConfig instance = RewardConfig.Instance;
			value = rewardConfigById.Value;
			rewardLayout.RefreshByData(instance.GetDropPackagePreviewItemList(value.DropId));
		}
		WheelTowerData? activityData = WheelTowerModel.Instance.ActivityData;
		bool flag = activityData.IsRewardCanReceive(rewardId);
		bool flag2 = activityData.IsRewardCompleted(rewardId);
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag && !flag2);
		}
		ActivityTaskData task = activityData.GetTask(rewardId);
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{task.Current}/{task.Target}", true);
		}
	}

	public void SetOnClickReceiveCallback(Action callback)
	{
		OnClickReceiveCallback = callback;
	}

	private void OnClickReceive()
	{
		OnClickReceiveCallback?.Invoke();
	}
}
