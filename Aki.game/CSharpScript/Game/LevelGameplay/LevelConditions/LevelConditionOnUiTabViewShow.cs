using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnUiTabViewShow : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		EUiTabViewName? eUiTabViewName = eventArgs[0] as EUiTabViewName?;
		string limitParams = inConditionInfo.GetLimitParams("TabViewName");
		return eUiTabViewName?.ToString() == limitParams;
	}
}
