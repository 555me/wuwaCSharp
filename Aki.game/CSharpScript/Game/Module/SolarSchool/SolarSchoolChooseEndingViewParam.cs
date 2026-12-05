using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolChooseEndingViewParam
{
	public int ActivityId { get; }

	public ESolarSchoolEndingType EndingType { get; }

	public IReadOnlyCollection<int>? CandidateIds { get; }

	public Action<int>? OnConfirm { get; }

	public Action? OnCancel { get; }

	public SolarSchoolChooseEndingViewParam(int activityId, ESolarSchoolEndingType endingType, IReadOnlyCollection<int>? candidateIds, Action<int>? onConfirm, Action? onCancel = null)
	{
		ActivityId = activityId;
		EndingType = endingType;
		CandidateIds = candidateIds;
		OnConfirm = onConfirm;
		OnCancel = onCancel;
	}
}
