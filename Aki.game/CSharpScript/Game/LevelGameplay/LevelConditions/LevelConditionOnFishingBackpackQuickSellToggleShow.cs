using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnFishingBackpackQuickSellToggleShow : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length != 1 || !(eventArgs[0] is bool))
		{
			return false;
		}
		return (bool)eventArgs[0];
	}
}
