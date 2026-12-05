using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionRoleLevel : LevelConditionBase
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
		int? num = ((limitParams2 != null) ? new int?(int.Parse(limitParams2)) : RoleModel.Instance.GetBattleTeamFirstRoleId());
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num.Value);
		if (roleDataById == null)
		{
			return false;
		}
		RoleLevelData levelData = roleDataById.GetLevelData();
		if (levelData.GetLevel() == 0)
		{
			return false;
		}
		return levelData.GetLevel() >= int.Parse(limitParams);
	}
}
