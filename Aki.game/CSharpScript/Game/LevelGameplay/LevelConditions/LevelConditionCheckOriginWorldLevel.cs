using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckOriginWorldLevel : LevelConditionBase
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
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		if (originWorldLevel == 0)
		{
			return false;
		}
		return originWorldLevel >= int.Parse(limitParams);
	}
}
