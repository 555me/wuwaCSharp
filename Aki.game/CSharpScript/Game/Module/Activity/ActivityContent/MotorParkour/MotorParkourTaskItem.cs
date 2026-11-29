using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourTaskItem : GridProxyAbstract<MotorParkourTaskData>
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int ProgressText = 1;

		public const int RewardScroll = 2;

		public const int GetBtn = 3;

		public const int DoingText = 4;

		public const int PanelDone = 5;
	}

	private MotorParkourTaskData? Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreatePropItem);
	}

	public override void Refresh(MotorParkourTaskData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RewardScrollView.RefreshByData(data.RewardList);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc);
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsReceived);
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.IsFinished);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(data.IsRunning);
		}
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickGetButton()
	{
		MotorParkourController.Instance.RequestTaskReward(Data.LevelId);
	}
}
