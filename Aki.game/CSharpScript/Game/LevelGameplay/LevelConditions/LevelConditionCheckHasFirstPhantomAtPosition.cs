using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckHasFirstPhantomAtPosition : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		if (int.Parse(inConditionInfo.GetLimitParams("IsFull")) == 1)
		{
			foreach (SceneTeamItem item in teamNormalRoleItems)
			{
				if (PhantomBattleController.Instance.GetEquipByIndex(item.GetConfigId, 0) == 0)
				{
					return false;
				}
			}
			return true;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("Position"));
		bool flag = int.Parse(inConditionInfo.GetLimitParams("Available")) == 1;
		if (num > teamNormalRoleItems.Count)
		{
			return false;
		}
		SceneTeamItem sceneTeamItem = teamNormalRoleItems[num - 1];
		return PhantomBattleController.Instance.GetEquipByIndex(sceneTeamItem.GetConfigId, 0) != 0 == flag;
	}
}
