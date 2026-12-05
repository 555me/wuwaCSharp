using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfluenceLevelAction : SolarSchoolActionBase
{
	private ESolarSchoolInfluence Influence;

	private int Level;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		Influence = (ESolarSchoolInfluence)ActivityActionBase.GetParamInt(parameters, "InfluenceId");
		Level = ActivityActionBase.GetParamInt(parameters, "Level");
	}

	protected override void OnStart()
	{
		if (!SolarSchoolGamePlayModel.Instance.PlayerData.SetInfluenceLevel(Influence, Level))
		{
			MarkFailed();
		}
		else
		{
			MarkDone();
		}
	}
}
