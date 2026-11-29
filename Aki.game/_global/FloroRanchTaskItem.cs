using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchTaskItem : GridProxyAbstract<FloroRanchTaskData>
{
	private class EComponents
	{
		public const int TextName = 0;

		public const int TextProgress = 1;

		public const int ScrollReward = 2;

		public const int ItemReward = 3;

		public const int ButtonGet = 4;

		public const int TextDoing = 5;

		public const int SpriteFinish = 6;

		public const int ItemRedDot = 7;

		public const int ButtonJump = 8;
	}

	private FloroRanchTaskData? Data;

	public Action OnGetBtnClick = () =>
	{
	};

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, OnGetBtnClick);
		num++;
		span2[num] = (8, new Action(OnJumpBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(FloroRanchTaskData data, bool isSelected, int gridIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RewardScroll.RefreshByData(data.RewardList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		bool uIActive = data.Status == EActivityTaskState.FinishedAndClaimed;
		bool uIActive2 = data.Status == EActivityTaskState.FinishedAndUnclaimed;
		bool flag = data.Status == EActivityTaskState.Active;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive2);
		GetItem(7).SetUIActive(uIActive2);
		((UUIItem)GetSprite(6)).SetUIActive(uIActive);
		((UUIItem)GetText(5)).SetUIActive(flag && data.JumpId == 0);
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag && data.JumpId > 0);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TaskName);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BlackCoastTheme_TaskProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.Current, data.Target }));
	}

	private void OnJumpBtnClick()
	{
		SkipTaskManager.RunByConfigId(Data.JumpId);
	}
}
