using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCurWorldLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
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
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		if (curWorldLevel == 0)
		{
			return false;
		}
		return curWorldLevel >= int.Parse(limitParams);
	}
}
