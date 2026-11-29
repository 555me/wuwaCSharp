using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.Popup;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBlackFlowerPreviewView : UiViewBase
{
	private class ERewardPreviewComponents
	{
		public const int TxtTitle = 1;

		public const int RewardScrollList = 2;
	}

	private int ExchangeRewardId;

	private GenericScrollViewNew<BlackFlowerRewardPreviewListItem, TLevelDropReward>? RewardScroll;

	public RoguelikeBlackFlowerPreviewView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<BlackFlowerRewardPreviewListItem, TLevelDropReward>(GetScrollViewWithScrollbar(2), RewardPreviewItemCreateFunc);
		ExchangeRewardId = (OpenParam as RoguelikeBlackFlowerOpenParam).DropId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BlackFlower_RewardInfo");
	}

	protected override void OnBeforeShow()
	{
		ShowReward();
	}

	private void ShowReward()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigExchangeRewardById.GetConfig(ExchangeRewardId, true);
		List<TLevelDropReward> list = new List<TLevelDropReward>();
		ExchangeReward value = config.Value;
		foreach (DicIntInt item2 in value.RewardIdIter())
		{
			DicIntInt current = item2;
			TLevelDropReward item = new TLevelDropReward
			{
				WorldLevel = current.Key,
				DropId = current.Value
			};
			list.Add(item);
		}
		list.Sort((TLevelDropReward a, TLevelDropReward b) => a.WorldLevel - b.WorldLevel);
		List<(int, int)> list2 = new List<(int, int)>();
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int num = 0;
		int selectIndex = 0;
		foreach (TLevelDropReward item3 in list)
		{
			int worldLevel = item3.WorldLevel;
			int dropId = item3.DropId;
			list2.Add((worldLevel, dropId));
			if (num < worldLevel && curWorldLevel >= worldLevel)
			{
				num = worldLevel;
				selectIndex = list2.Count - 1;
			}
		}
		GenericScrollViewNew<BlackFlowerRewardPreviewListItem, TLevelDropReward>? rewardScroll = RewardScroll;
		if (rewardScroll == null)
		{
			return;
		}
		TTimerAction val2 = default;
		UniTaskExtensions.ContinueWith(rewardScroll.RefreshByDataAsync(list), (Action)(() =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					RewardScroll.ScrollToTop(selectIndex);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
		}));
	}

	private BlackFlowerRewardPreviewListItem RewardPreviewItemCreateFunc()
	{
		return new BlackFlowerRewardPreviewListItem();
	}
}
