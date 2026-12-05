using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressQuestionnaireView : UiViewBase
{
	private class EComponents
	{
		public const int PnlHor1 = 0;

		public const int PnlItem1 = 1;

		public const int PnlBtn1 = 2;

		public const int PnlHor2 = 3;

		public const int PnlItem2 = 4;

		public const int PnlBtn2 = 5;

		public const int RootItem2 = 6;

		public const int RootItem1 = 7;
	}

	private GenericLayout<ActivityRegressQuestionnaireLayoutItem, ActivityRegressQuestionnaireItemData>? Layout1;

	private GenericLayout<ActivityRegressQuestionnaireLayoutItem, ActivityRegressQuestionnaireItemData>? Layout2;

	public ActivityRegressQuestionnaireView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnBtn1Click)),
			(5, new Action(OnBtn2Click))
		};
	}

	protected override void OnStart()
	{
		Layout1 = new GenericLayout<ActivityRegressQuestionnaireLayoutItem, ActivityRegressQuestionnaireItemData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateLayoutItem);
		Layout2 = new GenericLayout<ActivityRegressQuestionnaireLayoutItem, ActivityRegressQuestionnaireItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateLayoutItem);
	}

	protected override void OnBeforeShow()
	{
		ActivityRegressModel.Instance.ActivityData.SetQuestionnaireRedDotChecked();
		UpdateVisiuals();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)UpdateVisiuals);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)UpdateVisiuals);
	}

	protected override void OnBeforeDestroy()
	{
		Layout1.ClearChildren();
		Layout2.ClearChildren();
	}

	private ActivityRegressQuestionnaireLayoutItem CreateLayoutItem()
	{
		return new ActivityRegressQuestionnaireLayoutItem();
	}

	private void UpdateVisiuals()
	{
		List<ActivityRegressQuestionnaireItemData> regressQuestionnaireRewardDataList = ActivityRegressModel.Instance.GetRegressQuestionnaireRewardDataList(ERegressQuestionnaireType.Type1);
		Layout1.RefreshByData(regressQuestionnaireRewardDataList);
		List<ActivityRegressQuestionnaireItemData> regressQuestionnaireRewardDataList2 = ActivityRegressModel.Instance.GetRegressQuestionnaireRewardDataList(ERegressQuestionnaireType.Type2);
		Layout2.RefreshByData(regressQuestionnaireRewardDataList2);
		GetItem(6).SetUIActive(ActivityRegressModel.Instance.ActivityData.IsQuestionnaireUnlock(ERegressQuestionnaireType.Type2));
	}

	private void OnBtn1Click()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressController.Instance.OpenQuestionnaire(ERegressQuestionnaireType.Type1);
		Nullable regressQuestionnaireConfig = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(ERegressQuestionnaireType.Type1);
		if (regressQuestionnaireConfig.HasValue)
		{
			RegressInvestigation value = regressQuestionnaireConfig.Value;
			if (ActivityRegressModel.Instance.ActivityData.GetQuestionnaireRewardState(value.Id) == ERegressRewardState.UnReach)
			{
				ActivityRegressController.Instance.RequestQuestionOpen(ERegressQuestionnaireType.Type1);
				ActivityRegressHelper.ReportRegressLog1061(value.QuestionnaireId);
			}
		}
	}

	private void OnBtn2Click()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressController.Instance.OpenQuestionnaire(ERegressQuestionnaireType.Type2);
		Nullable regressQuestionnaireConfig = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(ERegressQuestionnaireType.Type2);
		if (regressQuestionnaireConfig.HasValue)
		{
			RegressInvestigation value = regressQuestionnaireConfig.Value;
			if (ActivityRegressModel.Instance.ActivityData.GetQuestionnaireRewardState(value.Id) == ERegressRewardState.UnReach)
			{
				ActivityRegressController.Instance.RequestQuestionOpen(ERegressQuestionnaireType.Type2);
				ActivityRegressHelper.ReportRegressLog1061(value.QuestionnaireId);
			}
		}
	}
}
