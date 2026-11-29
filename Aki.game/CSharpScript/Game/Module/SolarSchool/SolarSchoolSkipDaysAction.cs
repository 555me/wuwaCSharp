using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSkipDaysAction : SolarSchoolActionBase
{
	public const string ParamKeyTargetDayIndex = "TargetDayIndex";

	private int TargetDayIndex;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		TargetDayIndex = ActivityActionBase.GetParamInt(parameters, "TargetDayIndex");
	}

	protected override void OnStart()
	{
		if (!SolarSchoolGamePlayModel.Instance.TrySetPendingTargetDay(TargetDayIndex))
		{
			MarkFailed();
		}
		else
		{
			MarkDone();
		}
	}
}
