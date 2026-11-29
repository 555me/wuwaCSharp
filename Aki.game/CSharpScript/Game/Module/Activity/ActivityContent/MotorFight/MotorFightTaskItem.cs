using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightTaskItem : GridProxyAbstract<MotorFightTaskData>
{
	private class EComponents
	{
		public const int TextName = 0;

		public const int TextProgress = 1;

		public const int ScrollReward = 2;

		public const int ItemReward = 3;

		public const int BtnReward = 4;

		public const int SpriteFinish = 5;

		public const int TextDoing = 6;

		public const int ItemRedDot = 7;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	public Action? OnRewardBtnClick;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, OnRewardBtnClick);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreateRewardItem);
	}

	public override void Refresh(MotorFightTaskData data, bool isSelected, int gridIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		RewardScroll.RefreshByData(data.RewardList, () =>
		{
			RewardScroll.ScrollToLeft(0);
		});
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(data.IsUnclaimed);
		}
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(data.IsUnclaimed);
		((UUIItem)GetSprite(5)).SetUIActive(data.IsFinished);
		((UUIItem)GetText(6)).SetUIActive(data.IsDoing);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TaskName);
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.Target != 0);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{data.Current}/{data.Target}", true);
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}
}
