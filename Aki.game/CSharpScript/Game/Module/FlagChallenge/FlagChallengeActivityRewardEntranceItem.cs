using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeActivityRewardEntranceItem : UiPanelBase
{
	private int ActivityId;

	public FlagChallengeActivityRewardEntranceItem(int activityId)
	{
		ActivityId = activityId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnRewardBtnClick)) };
	}

	protected override void OnStart()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(2), null, ActivityId);
		RefreshProgress();
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeTaskUpdate, OnTaskUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(2), ActivityId);
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnTaskUpdate));
	}

	private void RefreshProgress()
	{
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId);
		GetText(3).SetText(flagChallengeData.GetTaskProgressText(), true);
	}

	private void OnRewardBtnClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeTaskView(ActivityId);
	}

	private void OnTaskUpdate(int activityId)
	{
		if (activityId == ActivityId)
		{
			RefreshProgress();
		}
	}
}
