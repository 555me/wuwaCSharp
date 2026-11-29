using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTrapDefenseTalentUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("TalentId"), out var result) || result == 0)
		{
			return false;
		}
		if (TrapDefenseModel.Instance.TalentTreeData.NodeIdMap.TryGetValue(result, out TrapDefenseTalentTreeNodeData value))
		{
			return value.IsUnlock;
		}
		return false;
	}
}
