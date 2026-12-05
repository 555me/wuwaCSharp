using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards;

public class DangoBrawlRewardItem : GridProxyAbstract<DangoBrawlTaskData>
{
	private enum EComponents
	{
		TxtName,
		TxtNum,
		SvItem,
		GridItem,
		TxtDoing,
		BtnReceive,
		RedDot,
		PnlDone
	}

	private Action? ReceiveClickCallback;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private bool IsTaken;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickReceive));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsTaken
		};
	}

	public void SetReceiveClickCallback(Action callback)
	{
		ReceiveClickCallback = callback;
	}

	private void OnClickReceive()
	{
		ReceiveClickCallback?.Invoke();
	}

	public override void Refresh(DangoBrawlTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		Nullable rewardConfigById = DangoBrawlConfig.Instance.GetRewardConfigById(data.ConfigId);
		if (!rewardConfigById.HasValue)
		{
			return;
		}
		EActivityTaskState status = data.Status;
		bool uIActive = status == EActivityTaskState.Active;
		bool flag = status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive2 = status == EActivityTaskState.FinishedAndUnclaimed;
		IsTaken = flag;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		DangoBrawlReward value = rewardConfigById.Value;
		instance.SetLocalTextNew(text, value.Title);
		GetText(1).SetText($"{data.Current}/{data.Target}", true);
		RewardConfig instance2 = RewardConfig.Instance;
		value = rewardConfigById.Value;
		List<TItem> dropPackagePreviewItemList = instance2.GetDropPackagePreviewItemList(value.DropId);
		RewardScroll?.RefreshByData(dropPackagePreviewItemList);
		RewardScroll?.LateScrollToLeft(0);
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive2);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(uIActive2);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}
}
