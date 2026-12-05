using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnKingShipFirstAttrShow : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = (int)eventArgs[0];
		bool flag = (bool)eventArgs[1];
		return (num == 1) & flag;
	}
}
