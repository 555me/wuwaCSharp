using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreBarList : UiPanelBase
{
	private class EChildType
	{
		public const int BarVerticalItem = 0;

		public const int RewardExploreBarItem = 1;
	}

	private UUIItem? BarVerticalItem;

	private UUIItem? RewardExploreBarItem;

	private readonly List<TrainingItem> RewardExploreBarListItem = new List<TrainingItem>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		BarVerticalItem = GetItem(0);
		RewardExploreBarItem = GetItem(1);
		UUIItem? rewardExploreBarItem = RewardExploreBarItem;
		if (rewardExploreBarItem != null)
		{
			rewardExploreBarItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		BarVerticalItem = null;
		RewardExploreBarItem = null;
		ClearAllRewardExploreBar();
	}

	public void Refresh(string tipsTextId, IReadOnlyList<IRewardExploreBar> exploreBarDataList)
	{
		bool flag = !StringUtils.IsEmpty(tipsTextId);
		if (flag)
		{
			SetTitleText(tipsTextId);
		}
		SetTitleTextVisible(flag);
		SetBarList(exploreBarDataList);
	}

	private void SetBarList(IReadOnlyList<IRewardExploreBar> exploreBarDataList)
	{
		ClearAllRewardExploreBar();
		UUIItem item = GetItem(0);
		if (exploreBarDataList == null || exploreBarDataList.Count == 0)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		foreach (IRewardExploreBar exploreBarData in exploreBarDataList)
		{
			NewRewardExploreBar(exploreBarData);
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void SetTitleText(string titleTextId)
	{
	}

	private void SetTitleTextVisible(bool bVisible)
	{
	}

	private void NewRewardExploreBar(IRewardExploreBar rewardExploreBarData)
	{
		TrainingItem trainingItem = new TrainingItem(LguiUtil.Instance.CopyItem(RewardExploreBarItem, (USceneComponent?)(object)BarVerticalItem));
		trainingItem.SetData(rewardExploreBarData.TrainingData);
		trainingItem.SetActive(visibility: true);
		RewardExploreBarListItem.Add(trainingItem);
	}

	private void ClearAllRewardExploreBar()
	{
		foreach (TrainingItem item in RewardExploreBarListItem)
		{
			item.Destroy();
		}
		RewardExploreBarListItem.Clear();
	}
}
