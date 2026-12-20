using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionTeamWeaponLevel : LevelConditionBase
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
		int num = int.Parse(inConditionInfo.GetLimitParams("Position"));
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		SceneTeamItem sceneTeamItem = ((num > 0 && num <= teamNormalRoleItems.Count) ? teamNormalRoleItems[num - 1] : null);
		if (sceneTeamItem == null || !sceneTeamItem.IsMyRole())
		{
			return false;
		}
		if (!(WeaponModel.Instance.GetWeaponDataByRoleDataId(sceneTeamItem.GetConfigId) is WeaponInstance weaponInstance))
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("Op");
		return CheckCompareValue(limitParams2, weaponInstance.GetLevel(), int.Parse(limitParams));
	}
}
