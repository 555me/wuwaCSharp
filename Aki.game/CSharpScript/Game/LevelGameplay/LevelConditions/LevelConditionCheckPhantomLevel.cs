using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPhantomLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ItemId");
		string limitParams2 = inConditionInfo.GetLimitParams("Level");
		int itemId = ((limitParams != null) ? int.Parse(limitParams) : 0);
		int level = ((limitParams2 != null) ? int.Parse(limitParams2) : 0);
		return PhantomBattleController.Instance.CheckPhantomLevelSatisfied(itemId, level);
	}
}
