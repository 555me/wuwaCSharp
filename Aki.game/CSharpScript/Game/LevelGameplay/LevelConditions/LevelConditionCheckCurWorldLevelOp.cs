using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCurWorldLevelOp : LevelConditionBase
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
		int num = int.Parse(limitParams);
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		if (curWorldLevel == 0)
		{
			return false;
		}
		return inConditionInfo.GetLimitParams("Op") switch
		{
			"Eq" => curWorldLevel == num, 
			"Ne" => curWorldLevel != num, 
			"Ge" => curWorldLevel >= num, 
			"Gt" => curWorldLevel > num, 
			"Le" => curWorldLevel <= num, 
			"Lt" => curWorldLevel < num, 
			_ => curWorldLevel >= num, 
		};
	}
}
