using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleRewardView : UiPanelBase
{
	private enum EComponent
	{
		TextRewardGot,
		ScrollReward
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public void ShowRewardGot()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(false);
		}
	}

	public void ShowRewardList(List<TItem> items)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(true);
		}
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(1), CreateRewardItem);
		RewardScroll.RefreshByData(items);
	}
}
