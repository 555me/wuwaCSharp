using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnChangeBossRushBuff : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("Tab");
		if (limitParams == null)
		{
			return false;
		}
		return (EUiTabViewName)eventArgs[0] == (EUiTabViewName)limitParams;
	}
}
