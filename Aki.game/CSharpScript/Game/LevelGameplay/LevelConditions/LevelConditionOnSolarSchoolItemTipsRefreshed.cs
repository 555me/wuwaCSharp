using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSolarSchoolItemTipsRefreshed : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length != 0)
		{
			return (int)eventArgs[0] == int.Parse(inConditionInfo.GetLimitParams("ItemId"));
		}
		return false;
	}
}
