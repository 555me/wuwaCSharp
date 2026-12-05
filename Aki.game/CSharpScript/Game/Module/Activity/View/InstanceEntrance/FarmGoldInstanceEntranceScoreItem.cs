using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class FarmGoldInstanceEntranceScoreItem : UiPanelBase
{
	private enum EComponent
	{
		BtnScoreReward,
		TxtScore,
		ScoreRedDot
	}

	private FarmGoldData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnScoreReward));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.FarmGoldReward, GetItem(2), null, ActivityData.Id);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.FarmGoldReward, GetItem(2));
	}

	public void SetActivityData(FarmGoldData data)
	{
		ActivityData = data;
	}

	public void RefreshView()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IActivityRewardViewData rewardViewData = ActivityData.GetRewardViewData();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(rewardViewData != null);
		}
		RefreshScore();
	}

	private void RefreshScore()
	{
		string scoreDesc = ActivityData.GetScoreDesc();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(scoreDesc, true);
		}
	}

	private void OnClickBtnScoreReward()
	{
		if (ActivityData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, ActivityData.GetRewardPopUpViewData(), (bool success, int viewId) =>
			{
				UiManager.Instance.GetViewByName(EUiViewName.FarmGoldInstanceEntranceView)?.AddChildViewById(viewId);
			});
		}
	}
}
