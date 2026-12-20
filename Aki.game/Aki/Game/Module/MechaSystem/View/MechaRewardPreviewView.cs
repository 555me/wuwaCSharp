using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaRewardPreviewView : UiViewBase
{
	private static class EComponents
	{
		public const int SvLoopDefault = 0;

		public const int UiItem_ItemBaseB = 1;
	}

	private IReadOnlyList<TItem> RewardDataList;

	private LoopScrollView<CommonItemSmallItemGrid, TItem> LoopScrollView;

	public MechaRewardPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardDataList = (OpenParam as IReadOnlyList<TItem>) ?? Array.Empty<TItem>();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		LoopScrollView = new LoopScrollView<CommonItemSmallItemGrid, TItem>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		LoopScrollView.RefreshByData(RewardDataList);
	}

	private static CommonItemSmallItemGrid OnGridProxyCreate()
	{
		return new CommonItemSmallItemGrid();
	}
}
