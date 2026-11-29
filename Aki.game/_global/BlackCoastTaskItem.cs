using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BlackCoastTaskItem : GridProxyAbstract<BlackCoastTaskData>
{
	private class EComponents
	{
		public const int JumpBtn = 0;

		public const int GetBtn = 1;

		public const int DoingText = 2;

		public const int FinishItem = 3;

		public const int TxtName = 4;

		public const int ProgressText = 5;

		public const int RewardScroll = 6;
	}

	private BlackCoastTaskData Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickJump));
		num++;
		span2[num] = (1, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreatePropItem);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(BlackCoastTaskData data, bool isSelected, int gridIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RewardScrollView.RefreshByData(data.RewardList);
		bool uIActive = data.Status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive2 = data.Status == EActivityTaskState.FinishedAndUnclaimed;
		bool flag = data.Status == EActivityTaskState.Active;
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(uIActive2);
		GetItem(3).SetUIActive(uIActive);
		GetItem(2).SetUIActive(flag && data.JumpId == 0);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag && data.JumpId > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TitleTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "BlackCoastTheme_TaskProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
	}

	private void OnClickJump()
	{
		SkipTaskManager.RunByConfigId(Data.JumpId);
	}

	private void OnClickGetButton()
	{
		Data.ReceiveDelegate?.Invoke(Data.TaskId);
	}
}
