using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleConditionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int TxtTips = 1;

		public const int ConditionLayout = 2;

		public const int ConditionItem = 3;
	}

	private List<IMotorLevelConditionData> ConditionDataList = new List<IMotorLevelConditionData>();

	private LoopScrollView<MotorcycleConditionItem, IMotorLevelConditionData>? ConditionLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ConditionDataList = (OpenParam as List<IMotorLevelConditionData>) ?? new List<IMotorLevelConditionData>();
		CreateConditionLayout();
	}

	protected override void OnBeforeShow()
	{
		ConditionLayout.RefreshByData(ConditionDataList);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "MotorBike_ExpGuide");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MotorBike_ExpGuide_Title");
	}

	protected void CreateConditionLayout()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
		UUIItem item = GetItem(3);
		AActor owner = ((UActorComponent)item).GetOwner();
		ConditionLayout = new LoopScrollView<MotorcycleConditionItem, IMotorLevelConditionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateConditionItem);
	}

	private MotorcycleConditionItem CreateConditionItem()
	{
		return new MotorcycleConditionItem();
	}
}
