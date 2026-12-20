using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChroniclePopupRewardItem : UiPanelBase
{
	private enum EItemComponents
	{
		TxtReward,
		ScrollReward,
		Content,
		ItemBase
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private Func<TItem, bool>? ShowReceived;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = InitRewardItem;
		UUIItem? item = GetItem(3);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
	}

	public void Refresh(ChroniclePopupRewardItemData data)
	{
		ShowReceived = data.ShowReceived;
		bool flag = data.RewardList.Count > 0;
		SetUiActive(flag);
		if (flag)
		{
			if (!string.IsNullOrEmpty(data.TitleKey))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleKey);
			}
			RewardScroll?.RefreshByData(data.RewardList);
		}
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnShowRewardReceived
		};
	}

	private bool OnShowRewardReceived(TItem tItem)
	{
		return ShowReceived?.Invoke(tItem) ?? false;
	}
}
