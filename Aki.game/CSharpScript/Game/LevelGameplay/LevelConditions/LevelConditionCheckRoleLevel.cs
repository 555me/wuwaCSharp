using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRoleLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Level");
		if (limitParams == null)
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("RoleId");
		if (limitParams2 == null)
		{
			return false;
		}
		int id = int.Parse(limitParams2);
		RoleLevelData roleLevelData = RoleModel.Instance.GetRoleDataById(id)?.GetLevelData();
		if (roleLevelData == null)
		{
			return false;
		}
		string limitParams3 = inConditionInfo.GetLimitParams("Op");
		return CheckCompareValue(limitParams3, roleLevelData.GetLevel(), int.Parse(limitParams));
	}
}
