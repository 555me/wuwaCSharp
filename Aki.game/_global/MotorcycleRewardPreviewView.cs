using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleRewardPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorRewardPreviewComponent
	{
		public const int LoopScrollView = 0;

		public const int ScrollItem = 1;
	}

	private List<TItem> RewardDataList = new List<TItem>();

	private LoopScrollView<CommonItemSmallItemGrid, TItem>? LoopScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		List<TItem> list = OpenParam as List<TItem>;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		LoopScrollView = new LoopScrollView<CommonItemSmallItemGrid, TItem>(GetLoopScrollViewComponent(0), gridActor, OnGridProxyCreate);
		RewardDataList = list ?? new List<TItem>();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		LoopScrollView.RefreshByData(RewardDataList);
	}

	private CommonItemSmallItemGrid OnGridProxyCreate()
	{
		return new CommonItemSmallItemGrid();
	}
}
