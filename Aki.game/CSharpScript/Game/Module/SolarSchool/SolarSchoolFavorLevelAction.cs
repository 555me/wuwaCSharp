using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFavorLevelAction : SolarSchoolActionBase
{
	private int RoleId;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		RoleId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolRoleId", RoleId);
	}

	protected override void OnStart()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		instance.UnlockRole(RoleId);
		instance.TryLevelUpFavor(RoleId);
		MarkDone();
	}
}
