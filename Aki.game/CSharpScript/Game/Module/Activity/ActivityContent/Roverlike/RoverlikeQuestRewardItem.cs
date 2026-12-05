using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeQuestRewardItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int JumpBtn = 0;

		public const int DoingText = 1;

		public const int SpriteDone = 2;

		public const int ItemDone = 3;

		public const int NameText = 4;

		public const int RewardScroll = 5;

		public const int GetBtn = 7;

		public const int ProgressText = 8;
	}

	private int TaskId;

	private bool IsTaken;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private ButtonItem? GetBtnItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickJumpBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(5), CreateRewardItem);
		GetBtnItem = new ButtonItem(GetItem(7));
		GetBtnItem.SetFunction((int _) =>
		{
			OnClickGetBtn();
		});
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsTaken
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		TaskId = data;
		ConditionTask val = RoverlikeActivityController.Instance.GetCurrentActivityData()?.QuestData.GetTask(TaskId);
		Nullable rewardConfig = RoverlikeConfig.Instance.GetRewardConfig(TaskId);
		if (val == null || !rewardConfig.HasValue)
		{
			return;
		}
		RoverRogueReward value = rewardConfig.Value;
		bool flag = (int)val.Status == 2;
		bool flag2 = (int)val.Status == 1;
		bool uIActive = (int)val.Status == 0;
		IsTaken = flag;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value.Name);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"{val.Current}/{val.Target}", true);
		}
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
		RewardScroll.RefreshByData(dropPackagePreviewItemList);
		UUIText text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).useChangeColor = flag;
			text2.outlineSize = ((!flag) ? 3 : 0);
		}
		UUIText text3 = GetText(8);
		if (text3 != null)
		{
			((UUIItem)text3).useChangeColor = flag;
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		GetBtnItem?.SetUiActive(flag2);
		GetBtnItem?.SetRedDotVisible(flag2);
		UUIText? text4 = GetText(1);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
	}

	public override void Clear()
	{
		RewardScroll?.RefreshByData(new List<TItem>());
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	private void OnClickGetBtn()
	{
		List<int> list = (RoverlikeActivityController.Instance?.GetCurrentActivityData())?.QuestData.GetAllTakeableTaskIds() ?? new List<int>();
		if (list.Count != 0)
		{
			RoverlikeController.Instance.RequestTaskRewardTake(list);
		}
	}

	private void OnClickJumpBtn()
	{
	}
}
