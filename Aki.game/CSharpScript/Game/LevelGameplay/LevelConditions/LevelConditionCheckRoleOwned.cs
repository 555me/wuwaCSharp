using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRoleOwned : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Owned");
		if (limitParams == null)
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("RoleId");
		if (limitParams2 == null)
		{
			return false;
		}
		int roleId = int.Parse(limitParams2);
		bool flag = int.Parse(limitParams) == 1;
		return RoleModel.Instance.IsRoleOwned(roleId) == flag;
	}
}
