using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnViewClose : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("UIName");
		string text = ((eventArgs.Length != 0) ? ((string)(EUiViewName)eventArgs[0]) : string.Empty);
		return limitParams == text;
	}
}
