using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTrialRole : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!RoleController.Instance.IsInRoleTrial())
		{
			return false;
		}
		foreach (int roleTrialId in RoleModel.Instance.RoleTrialIdList)
		{
			if (RoleUtils.GetTrialRoleType(roleTrialId) == ETrialRoleType.NormalTrial)
			{
				return true;
			}
		}
		return false;
	}
}
