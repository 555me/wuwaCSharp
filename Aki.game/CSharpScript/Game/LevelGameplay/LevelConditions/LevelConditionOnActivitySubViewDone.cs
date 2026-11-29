using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnActivitySubViewDone : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("ActivityId");
		if (limitParams == null)
		{
			return false;
		}
		return int.Parse(limitParams) == (int)eventArgs[0];
	}
}
