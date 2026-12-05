using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkWorldRunTaskItem : GridProxyAbstract<DreamLinkRunTaskData>
{
	private class EComponents
	{
		public const int JumpBtn = 0;

		public const int GetBtn = 1;

		public const int PanelDone = 2;

		public const int TxtName = 3;

		public const int PanelLock = 4;

		public const int TxtLock = 5;

		public const int RewardScroll = 6;

		public const int TxtGoing = 7;

		public const int PanelTime = 8;

		public const int TxtTime = 9;

		public const int RedDot = 10;
	}

	protected DreamLinkRunTaskData? Data;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private ButtonItem? JumpButton;

	private bool NeedTick;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), InitGridItem);
		GetItem(2).SetUIActive(false);
		JumpButton = new ButtonItem(GetItem(0));
		JumpButton.SetFunction(OnClickJump);
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	public override void Refresh(DreamLinkRunTaskData data, bool isSelected, int gridIndex)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TitleTextId);
		RewardScrollView.RefreshByData(data.GetRewardData());
		bool flag = data.Status == EDreamLinkRunTaskState.Lock;
		bool flag2 = data.Status == EDreamLinkRunTaskState.Active;
		bool flag3 = data.Status == EDreamLinkRunTaskState.FinishedAndClaimed;
		bool flag4 = data.Status == EDreamLinkRunTaskState.FinishedAndUnclaimed;
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			GetText(5).SetText(data.GetLockTxt(), true);
		}
		GetItem(8).SetUIActive(flag3 | flag4);
		if (flag3 | flag4)
		{
			GetText(9).SetText(TimeUtil.Instance.GetTimeString(Math.Max(data.PlayTime, 0)), true);
		}
		if (flag2)
		{
			JumpButton.SetLocalTextNew("WorldRun_Button_State1");
		}
		else if (flag3)
		{
			JumpButton.SetLocalTextNew("WorldRun_Button_State2");
		}
		NeedTick = data.IsTimeLock();
		JumpButton.SetActive(flag2 | flag3);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(flag4);
		RefreshRedDot();
	}

	public void RefreshLockText()
	{
		if (Data != null && Data.Status == EDreamLinkRunTaskState.Lock && NeedTick)
		{
			GetText(5).SetText(Data.GetLockTxt(), true);
		}
	}

	private void RefreshRedDot()
	{
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		bool flag = Data.Status == EDreamLinkRunTaskState.Active;
		bool runRedDotState = currentActivityData.GetRunRedDotState(Data.Id);
		if (flag)
		{
			JumpButton.SetRedDotVisible(runRedDotState);
		}
	}

	private void OnClickJump(int _)
	{
		DreamLinkController.Instance.GetCurrentActivityData()?.SaveFirstCheckRedDotState(1, Data.Id);
		RefreshRedDot();
		Data.JumpDelegate();
	}

	private void OnClickGetButton()
	{
		Data.ReceiveDelegate();
	}
}
