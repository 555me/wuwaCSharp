using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class DirectTrainActivityData : ActivityBaseData
{
	public override bool RedPointShowState
	{
		get
		{
			if (!CheckIfInShowTime())
			{
				return false;
			}
			if (IsHiddenByConfig())
			{
				return false;
			}
			if (GetIfFirstOpen())
			{
				return true;
			}
			return GetExDataRedPointShowState();
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		ThroughTrainSummaryActivityData throughTrainSummaryActivityData = data.ThroughTrainSummaryActivityData;
		RepeatedField<int> val = ((throughTrainSummaryActivityData != null) ? throughTrainSummaryActivityData.ActivityIds : null);
		DirectTrainModel.Instance?.SetMainSubActivityIds((IReadOnlyList<int>?)val);
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainDataUpdate);
		if (IsAllSubActivityFinishedOrAbsent((IReadOnlyList<int>?)val))
		{
			ForceClose();
		}
	}

	private bool IsAllSubActivityFinishedOrAbsent(IReadOnlyList<int>? subActivityIds)
	{
		if (subActivityIds == null || subActivityIds.Count == 0)
		{
			return true;
		}
		foreach (int subActivityId in subActivityIds)
		{
			ActivityBaseData activityBaseData = ActivityModel.Instance?.GetActivityById(subActivityId);
			if (activityBaseData != null && !activityBaseData.FinishShowState)
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		return DirectTrainModel.Instance?.HasUnReadSubActivity() ?? false;
	}

	protected override bool GetExDataFinishShowState()
	{
		return false;
	}
}
