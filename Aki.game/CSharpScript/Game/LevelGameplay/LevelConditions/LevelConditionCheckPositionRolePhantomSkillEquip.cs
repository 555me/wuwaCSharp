using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPositionRolePhantomSkillEquip : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = int.Parse(inConditionInfo.GetLimitParams("Pos"));
		SceneTeamItem sceneTeamItem = SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true)[num - 1];
		if (sceneTeamItem == null || !sceneTeamItem.IsMyRole())
		{
			return false;
		}
		return PhantomBattleController.Instance.GetEquipByIndex(sceneTeamItem.GetConfigId, num - 1) != 0;
	}
}
