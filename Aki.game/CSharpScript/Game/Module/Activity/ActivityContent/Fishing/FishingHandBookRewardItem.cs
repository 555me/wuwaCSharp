using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookRewardItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int RewardBtn = 0;

		public const int JumpToBtn = 1;

		public const int DoingItem = 2;

		public const int FinishItem = 3;

		public const int TitleText = 4;

		public const int CountText = 5;

		public const int ItemScrollView = 6;

		public const int EmptyItem = 7;
	}

	private const float TAKEN_ALPHA = 0.6f;

	private int RewardId;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRewardBtn));
		num++;
		span2[num] = (1, new Action(OnClickJumpToBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), OnRewardLayoutUpdater);
	}

	private CommonItemSmallItemGrid OnRewardLayoutUpdater()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		RewardId = data;
		IFishingReward fishingReward = (FishingModel.Instance.FishingItemHandBookRewardMap.TryGetValue(RewardId, out IFishingReward value) ? value : null);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		if (fishingReward != null && fishingReward.IsTaken)
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			GetItem(7).SetAlpha(0.6f);
		}
		else if (fishingReward != null && fishingReward.IsFinished)
		{
			UUIButtonComponent? button3 = GetButton(0);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
			GetItem(7).SetAlpha(1f);
		}
		else
		{
			UUIButtonComponent? button4 = GetButton(1);
			if (button4 != null)
			{
				((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			}
			GetItem(7).SetAlpha(1f);
		}
		GetText(5).SetText($"{fishingReward?.Current}/{fishingReward?.Target}", true);
		FishingIllustratedReward fishingIllustratedRewardById = FishingConfig.Instance.GetFishingIllustratedRewardById(RewardId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), fishingIllustratedRewardById.Desc);
		Dictionary<int, int> dropShowInfo = AdventureGuideConfig.Instance.GetDropShowInfo(fishingIllustratedRewardById.DropId);
		List<TItem> list = new List<TItem>();
		foreach (int key in dropShowInfo.Keys)
		{
			TItem item3 = new TItem(new InventoryDefine.GetItemData(key, 0), dropShowInfo[key]);
			list.Add(item3);
		}
		RewardScrollView?.RefreshByData(list);
	}

	private void OnClickRewardBtn()
	{
		Dictionary<int, IFishingReward> fishingItemHandBookRewardMap = FishingModel.Instance.FishingItemHandBookRewardMap;
		List<int> list = new List<int>();
		foreach (IFishingReward value in fishingItemHandBookRewardMap.Values)
		{
			if (value.IsFinished && !value.IsTaken)
			{
				list.Add(value.Id);
			}
		}
		FishingController.Instance.RequestMultiFishingIllustratedRewardRequest(list.ToArray());
	}

	private void OnClickJumpToBtn()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		FishingIllustratedReward fishingIllustratedRewardById = FishingConfig.Instance.GetFishingIllustratedRewardById(RewardId);
		SkipTaskManager.RunByConfigId(fishingIllustratedRewardById.AccessPath);
	}
}
