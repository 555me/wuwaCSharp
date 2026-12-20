using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionTeamCouldEquipPhantom : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (PhantomBattleModel.Instance.GetUnEquipVisionArray().Length == 0)
		{
			return false;
		}
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		for (int i = 0; i < teamNormalRoleItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamNormalRoleItems[i];
			PhantomRoleEquipmentData battleDataById = PhantomBattleModel.Instance.GetBattleDataById(sceneTeamItem.GetConfigId);
			if (battleDataById != null && battleDataById.CheckHasEmpty())
			{
				return true;
			}
		}
		return false;
	}
}
