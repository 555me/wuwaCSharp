using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushRewardView : UiTabViewBase
{
	private class EComponent
	{
		public const int TabContentItem = 0;

		public const int TabItem = 1;

		public const int RewardContentItem = 2;

		public const int RewardItem = 3;
	}

	private GenericLayout<BossRushRewardTabItem, BossRushTaskTab> TabDataLayout;

	private BossRushRewardTabItem CurrentSelectTabItem;

	private GenericLayout<BossRushRewardItem, RewardContentData> RewardLayout;

	private BossRushData BossRushData;

	private LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BossRefreshBossRushReward, (Action)RefreshRewardLayout);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BossRefreshBossRushReward, (Action)RefreshRewardLayout);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TabDataLayout = new GenericLayout<BossRushRewardTabItem, BossRushTaskTab>((UUILayoutBase)(object)GetVerticalLayout(0), CreateBossRushRewardTabItem);
		RewardLayout = new GenericLayout<BossRushRewardItem, RewardContentData>((UUILayoutBase)(object)GetVerticalLayout(2), CreateBossRushRewardItem);
		BossRushData bossRushData = ActivityModel.Instance.GetActivityById(BossRushModel.Instance.CurrentSelectActivityId) as BossRushData;
		BossRushData = bossRushData;
	}

	protected override void OnBeforeShow()
	{
		RefreshTabLayout();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	private void RefreshTabLayout()
	{
		TabDataLayout?.RefreshByData(BossRushData.GetBossRushAllTabData());
	}

	private BossRushRewardTabItem CreateBossRushRewardTabItem()
	{
		BossRushRewardTabItem bossRushRewardTabItem = new BossRushRewardTabItem();
		bossRushRewardTabItem.SetClickCallBack(ClickTabToggle);
		return bossRushRewardTabItem;
	}

	private BossRushRewardItem CreateBossRushRewardItem()
	{
		return new BossRushRewardItem();
	}

	private void ClickTabToggle(BossRushRewardTabItem item)
	{
		CurrentSelectTabItem?.SetToggleUnCheck();
		CurrentSelectTabItem = item;
		RefreshRewardLayout();
	}

	private void RefreshRewardLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		BossRushData bossRushData = BossRushData;
		BossRushRewardTabItem currentSelectTabItem = CurrentSelectTabItem;
		int tabId;
		if (currentSelectTabItem != null)
		{
			BossRushTaskTab tab = currentSelectTabItem.GetTab();
			_ = tab.TabId;
			if (true)
			{
				tab = CurrentSelectTabItem.GetTab();
				tabId = tab.TabId;
				goto IL_003a;
			}
		}
		tabId = 0;
		goto IL_003a;
		IL_003a:
		List<IActivityRewardData> tabRewardData = bossRushData.GetTabRewardData(tabId);
		List<RewardContentData> list = new List<RewardContentData>();
		foreach (IActivityRewardData item in tabRewardData)
		{
			RewardContentData rewardContentData = new RewardContentData();
			rewardContentData.RewardData = item;
			list.Add(rewardContentData);
		}
		RewardLayout?.RefreshByData(list, null, playGridAnim: true);
		List<BossRushRewardTabItem> list2 = TabDataLayout?.GetLayoutItemList();
		if (list2 == null)
		{
			return;
		}
		foreach (BossRushRewardTabItem item2 in list2)
		{
			item2.RefreshRedDot();
		}
	}

	protected override void OnBeforeDestroy()
	{
	}
}
