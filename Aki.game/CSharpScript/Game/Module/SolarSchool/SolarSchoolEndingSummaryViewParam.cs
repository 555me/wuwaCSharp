using System;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingSummaryViewParam
{
	public int ActivityId { get; }

	public Action? OnPresentFinished { get; }

	public SolarSchoolEndingSummaryViewParam(int activityId, Action? onPresentFinished)
	{
		ActivityId = activityId;
		OnPresentFinished = onPresentFinished;
	}
}
