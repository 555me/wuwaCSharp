using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FishingRewardTaskItem : GridProxyAbstract<FishingTaskData>
{
	private class EComponents
	{
		public const int GetBtn = 0;

		public const int JumpBtn = 1;

		public const int DoingText = 2;

		public const int FinishItem = 3;

		public const int TxtName = 4;

		public const int ProgressText = 5;

		public const int RewardScroll = 6;

		public const int Item = 7;
	}

	private const float FINISHED_ITEM_ALPHA = 0.6f;

	private const float NORMAL_ITEM_ALPHA = 1f;

	private FishingTaskData TaskData;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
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
		span2[num] = (1, new Action(OnClickJump));
		num++;
		span2[num] = (0, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), CreatePropItem);
	}

	private ActivitySmallItemGrid CreatePropItem()
	{
		return new ActivitySmallItemGrid();
	}

	private void OnClickJump()
	{
		SkipTaskManager.RunByConfigId(TaskData.JumpId);
	}

	private void OnClickGetButton()
	{
		TaskData.ReceiveDelegate?.Invoke(TaskData.TaskId);
	}

	public override void Refresh(FishingTaskData data, bool isSelected, int gridIndex)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		bool flag = data.Status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive = data.Status == EActivityTaskState.FinishedAndUnclaimed;
		bool flag2 = data.Status == EActivityTaskState.Active;
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem reward in data.RewardList)
		{
			ItemGridData item = new ItemGridData
			{
				Item = reward,
				HasClaimed = flag
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(uIActive);
		GetItem(3).SetUIActive(flag);
		((UUIItem)GetText(2)).SetUIActive(flag2 && data.JumpId == 0);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(flag2 && data.JumpId != 0);
		float alpha = (flag ? 0.6f : 1f);
		GetItem(7).SetAlpha(alpha);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TitleTextId);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText($"{data.Current}/{data.Target}", true);
		}
	}
}
