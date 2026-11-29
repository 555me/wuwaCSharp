using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionRoleBreach : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Breach");
		if (limitParams == null)
		{
			return false;
		}
		int id = 0;
		string limitParams2 = inConditionInfo.GetLimitParams("RoleId");
		if (limitParams2 != null)
		{
			id = int.Parse(limitParams2);
		}
		if (eventArgs.Length != 0)
		{
			id = (int)eventArgs[0];
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
		if (roleDataById == null)
		{
			return false;
		}
		if (roleDataById is RoleInstance)
		{
			RoleLevelData levelData = roleDataById.GetLevelData();
			if (levelData.GetBreachLevel() == 0)
			{
				return false;
			}
			return levelData.GetBreachLevel() >= int.Parse(limitParams);
		}
		return false;
	}
}
