using System;
using System.Collections.Generic;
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

		public const int ChildConditionItem = 4;
	}

	private List<IMotorLevelConditionData> ConditionDataList = new List<IMotorLevelConditionData>();

	private MultiTemplateScrollView? ConditionLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIMultiTemplateScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ConditionDataList = (OpenParam as List<IMotorLevelConditionData>) ?? new List<IMotorLevelConditionData>();
		CreateConditionLayout();
	}

	protected override void OnBeforeShow()
	{
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (IMotorLevelConditionData conditionData in ConditionDataList)
		{
			list.Add(new MotorcycleConditionGridData(conditionData));
		}
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(list);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		ConditionLayout?.RefreshByData(multiTemplateScrollViewRefreshContext);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "MotorBike_ExpGuide");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MotorBike_ExpGuide_Title");
	}

	protected void CreateConditionLayout()
	{
		UUIMultiTemplateScrollViewComponent multiTemplateScrollViewComponent = GetMultiTemplateScrollViewComponent(2);
		ConditionLayout = new MultiTemplateScrollView(multiTemplateScrollViewComponent);
	}
}
