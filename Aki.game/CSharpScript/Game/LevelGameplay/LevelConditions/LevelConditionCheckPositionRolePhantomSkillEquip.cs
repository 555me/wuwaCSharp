using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPositionRolePhantomSkillEquip : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = int.Parse(inConditionInfo.GetLimitParams("Pos"));
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		SceneTeamItem sceneTeamItem = ((num > 0 && num <= teamNormalRoleItems.Count) ? teamNormalRoleItems[num - 1] : null);
		if (sceneTeamItem == null || !sceneTeamItem.IsMyRole())
		{
			return false;
		}
		return PhantomBattleController.Instance.GetEquipByIndex(sceneTeamItem.GetConfigId, num - 1) != 0;
	}
}
