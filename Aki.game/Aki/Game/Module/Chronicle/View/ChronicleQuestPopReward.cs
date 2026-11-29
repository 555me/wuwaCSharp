using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestPopReward : UiPanelBase
{
	private enum EChildType
	{
		Title,
		Scroll,
		Content,
		Item
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? Scroll;

	private List<TItem>? Rewards;

	private bool Finished;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "DropShowPlan_Quest__Title");
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = () => new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => Finished
		};
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		Scroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, (UUILayoutBase?)(object)GetHorizontalLayout(2));
	}

	public void Refresh(List<TItem> rewards, bool finished)
	{
		SetUiActive(rewards.Count > 0);
		if (Finished != finished || Rewards == null || !NoLinq.SequenceEqual<TItem>((IEnumerable<TItem>)Rewards, (IEnumerable<TItem>)rewards))
		{
			Finished = finished;
			Rewards = rewards;
			Scroll.RefreshByData(rewards);
		}
	}
}
