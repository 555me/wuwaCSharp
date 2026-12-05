using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreTargetReachedList : UiPanelBase
{
	private class EChildType
	{
		public const int BarVerticalItem = 0;

		public const int RewardTargetReachedItem = 1;
	}

	private UUIItem RewardExploreBarItem;

	private UUIItem BarVerticalItem;

	private readonly List<RewardExploreTargetReached> RewardExploreBarList = new List<RewardExploreTargetReached>();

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
	}

	protected override void OnStart()
	{
		BarVerticalItem = GetItem(0);
		RewardExploreBarItem = GetItem(1);
		UUIItem rewardExploreBarItem = RewardExploreBarItem;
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

	public void SetBarList(IRewardExploreTargetReached[] exploreBarDataList)
	{
		ClearAllRewardExploreBar();
		UUIItem item = GetItem(0);
		if (exploreBarDataList == null || exploreBarDataList.Length == 0)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		foreach (IRewardExploreTargetReached rewardTargetReachedData in exploreBarDataList)
		{
			NewRewardExploreBar(rewardTargetReachedData);
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void NewRewardExploreBar(IRewardExploreTargetReached rewardTargetReachedData)
	{
		LguiUtil instance = LguiUtil.Instance;
		UUIItem rewardExploreBarItem = RewardExploreBarItem;
		RewardExploreTargetReached rewardExploreTargetReached = new RewardExploreTargetReached(instance.DuplicateActor((rewardExploreBarItem != null) ? ((UActorComponent)rewardExploreBarItem).GetOwner() : null, (USceneComponent?)(object)BarVerticalItem));
		rewardExploreTargetReached.Refresh(rewardTargetReachedData);
		rewardExploreTargetReached.SetActive(visibility: true);
		RewardExploreBarList.Add(rewardExploreTargetReached);
	}

	private void ClearAllRewardExploreBar()
	{
		foreach (RewardExploreTargetReached rewardExploreBar in RewardExploreBarList)
		{
			rewardExploreBar.Destroy();
		}
		RewardExploreBarList.Clear();
	}
}
