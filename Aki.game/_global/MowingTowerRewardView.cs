using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MowingTowerRewardView : UiViewBase
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int TabContentItem = 1;

		public const int TabItem = 2;

		public const int RewardContentItem = 3;

		public const int RewardItem = 4;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MowingTowerRewardTabItem, MowingTowerLevelDetailInfo>? TabDataLayout;

	private MowingTowerRewardTabItem? CurrentSelectTabItem;

	private GenericLayout<MowingTowerRewardItem, IActivityRewardData>? RewardLayout;

	private MowingTowerData? MowingTowerData;

	private LevelSequencePlayer? LevelSequencePlayer;

	public MowingTowerRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetTitleByTextIdAndArgNew("MowingTowerRewardViewTitle");
		EventSystem.Instance.Add(EEventName.RefreshMowingTowerReward, (Action)RefreshRewardLayout);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TabDataLayout = new GenericLayout<MowingTowerRewardTabItem, MowingTowerLevelDetailInfo>((UUILayoutBase)(object)GetVerticalLayout(1), CreateMowingTowerRewardTabItem);
		RewardLayout = new GenericLayout<MowingTowerRewardItem, IActivityRewardData>((UUILayoutBase)(object)GetVerticalLayout(3), CreateMowingTowerRewardItem);
		MowingTowerData mowingTowerData = ActivityModel.Instance.GetActivityById(MowingTowerModel.Instance.CurrentSelectActivityId) as MowingTowerData;
		MowingTowerData = mowingTowerData;
	}

	protected override void OnBeforeShow()
	{
		List<MowingTowerLevelDetailInfo> data = new List<MowingTowerLevelDetailInfo>(MowingTowerData.GetMowingTowerLevelDetailInfo());
		TabDataLayout?.RefreshByData(data, () =>
		{
			List<MowingTowerRewardTabItem> list = TabDataLayout?.GetLayoutItemList();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					MowingTowerRewardTabItem mowingTowerRewardTabItem = list[i];
					mowingTowerRewardTabItem.SetRedDotActive(MowingTowerData.HaveLevelRewardCanTake(mowingTowerRewardTabItem.GetLevelId().GetValueOrDefault()));
				}
			}
		});
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	private MowingTowerRewardTabItem CreateMowingTowerRewardTabItem()
	{
		MowingTowerRewardTabItem mowingTowerRewardTabItem = new MowingTowerRewardTabItem();
		mowingTowerRewardTabItem.SetClickCallBack(ClickTabToggle);
		return mowingTowerRewardTabItem;
	}

	private MowingTowerRewardItem CreateMowingTowerRewardItem()
	{
		return new MowingTowerRewardItem();
	}

	private void ClickTabToggle(MowingTowerRewardTabItem item)
	{
		CurrentSelectTabItem?.SetToggleUnCheck();
		CurrentSelectTabItem = item;
		RefreshRewardLayout();
	}

	private void RefreshRewardLayout()
	{
		List<IActivityRewardData> rewardByLevelId = MowingTowerData.GetRewardByLevelId(CurrentSelectTabItem?.GetLevelId());
		RewardLayout?.RefreshByData(rewardByLevelId, () =>
		{
			List<MowingTowerRewardTabItem> list = TabDataLayout?.GetLayoutItemList();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					MowingTowerRewardTabItem mowingTowerRewardTabItem = list[i];
					mowingTowerRewardTabItem.SetRedDotActive(MowingTowerData.HaveLevelRewardCanTake(mowingTowerRewardTabItem.GetLevelId().GetValueOrDefault()));
				}
			}
		}, playGridAnim: true);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RefreshMowingTowerReward, (Action)RefreshRewardLayout);
	}
}
