using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRewardAction : SolarSchoolActionBase
{
	private int RewardId;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		RewardId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolRewardId", RewardId);
	}

	protected override void OnStart()
	{
		if (!SolarSchoolRewardCenter.Instance.TryGiveReward(RewardId))
		{
			MarkFailed();
		}
		else
		{
			MarkDone();
		}
	}
}
