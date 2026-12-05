using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityRegressRoleCultivateSubView : ActivityRegressTaskSubViewBase
{
	private class EActivityRegressRoleCultivateSubViewComponents
	{
		public const int TxtNum = 0;

		public const int SVLoop = 1;

		public const int MissionItem = 2;
	}

	private LoopScrollView<ActivityRegressCultivateTaskSubViewLoopItem, IActivityRegressRoleCultivateSubViewLoopData>? LoopScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LoopScrollView = new LoopScrollView<ActivityRegressCultivateTaskSubViewLoopItem, IActivityRegressRoleCultivateSubViewLoopData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnUpdate()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		List<IActivityRegressRoleCultivateSubViewLoopData> regressCultivateLoopSvDataList = ActivityRegressModel.Instance.GetRegressCultivateLoopSvDataList();
		LoopScrollView.RefreshByData(regressCultivateLoopSvDataList, keepContentPosition: false, null, playGridAnim: true);
		int value = ActivityRegressModel.Instance.CalculateRegressCultivateReachTaskCount(regressCultivateLoopSvDataList);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PrefabTextItem_4217661232_Text", new _003C_003Ez__ReadOnlySingleElementList<object>($"{value}/{regressCultivateLoopSvDataList.Count}"));
	}

	protected override void OnBeforeDestroy()
	{
		LoopScrollView?.ClearGridProxies();
	}

	private ActivityRegressCultivateTaskSubViewLoopItem CreateLoopItem()
	{
		return new ActivityRegressCultivateTaskSubViewLoopItem();
	}
}
