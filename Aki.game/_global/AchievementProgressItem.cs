using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AchievementProgressItem : UiPanelBase
{
	private enum EComponents
	{
		FinishIcon,
		ProgressingText,
		FinishText
	}

	public AchievementProgressItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshGroupState(AchievementGroupData data)
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		if (data.GetFinishState() == EAchievementStateEnum.HaveGetReward)
		{
			GetItem(0).SetUIActive(true);
			((UUIItem)GetText(2)).SetUIActive(true);
			GetText(2).SetText(TimeUtil.Instance.DateFormat4(new DateTime((data.GetFinishTime() * TimeUtil.Instance.InverseMillisecond).Value)), true);
		}
		else if (data.GetFinishState() == EAchievementStateEnum.UnFinished)
		{
			GetItem(1).SetUIActive(true);
		}
	}

	public void RefreshState(AchievementData data)
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		if (data.GetFinishState() == EAchievementStateEnum.HaveGetReward)
		{
			GetItem(0).SetUIActive(true);
			((UUIItem)GetText(2)).SetUIActive(true);
		}
		else if (data.GetFinishState() == EAchievementStateEnum.UnFinished)
		{
			GetItem(1).SetUIActive(true);
		}
	}
}
