using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushSelectView : UiTabViewBase
{
	public class EComponent
	{
		public const int RewardButton = 0;

		public const int RewardText = 1;

		public const int LoopScrollView = 2;

		public const int LoopItem = 3;

		public const int RedDot = 4;
	}

	private BossRushData BossRushData;

	private LoopScrollView<BossRushMainViewScrollItem, BossRushLevelDetailInfo> LoopScrollView;

	private LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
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
		span2[num] = (0, new Action(OnClickRewardButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		BossRushData bossRushData = ActivityModel.Instance.GetActivityById(BossRushModel.Instance.CurrentSelectActivityId) as BossRushData;
		BossRushData = bossRushData;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		LoopScrollView = new LoopScrollView<BossRushMainViewScrollItem, BossRushLevelDetailInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TryShowNewUnlockTips();
	}

	private void BindRedDot()
	{
		UUIItem item = GetItem(4);
		RedDotController.Instance.BindRedDot(ERedDotName.BossRushReward, item, null, BossRushData?.Id ?? 0);
	}

	private void UnBindRedDot()
	{
		UUIItem item = GetItem(4);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BossRushReward, item);
	}

	private BossRushMainViewScrollItem CreateLoopItem()
	{
		return new BossRushMainViewScrollItem();
	}

	private void OnClickRewardButton()
	{
		EventSystem.Instance.Emit(EEventName.RequestChangeBossRushView, EUiTabViewName.BossRushRewardView);
	}

	private void RefreshScrollView()
	{
		if (LoopScrollView != null)
		{
			LoopScrollView.RefreshByData(BossRushData.GetBossRushLevelDetailInfo());
		}
	}

	protected override void OnBeforeShow()
	{
		TryShowAnimation();
		RefreshScrollView();
		RefreshPoint();
		BindRedDot();
	}

	private void TryShowAnimation()
	{
		string sequenceName = "Start";
		if (BossRushModel.Instance.PlayBackAnimation)
		{
			sequenceName = "ShowView";
		}
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
		BossRushModel.Instance.PlayBackAnimation = false;
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	private void RefreshPoint()
	{
		GetText(1).SetText(BossRushData.GetFullScore().ToString(), true);
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1 || !int.TryParse(configParams[0], out var result))
		{
			return null;
		}
		UUIItem buttonItem = LoopScrollView.UnsafeGetGridProxy(result).GetButtonItem();
		if (buttonItem == null)
		{
			return null;
		}
		return new UUIItem[2] { buttonItem, buttonItem };
	}

	private void TryShowNewUnlockTips()
	{
		if (BossRushData.GetNewUnlockState())
		{
			BossRushData.CacheNewUnlock();
			DifficultUnlockTipsData difficultUnlockTipsData = new DifficultUnlockTipsData();
			difficultUnlockTipsData.Text = "BossRushUnlockTips";
			UiManager.Instance.OpenView(EUiViewName.DifficultUnlockTipView, difficultUnlockTipsData);
		}
	}
}
