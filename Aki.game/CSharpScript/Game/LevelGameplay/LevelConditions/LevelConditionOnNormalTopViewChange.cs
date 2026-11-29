using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnNormalTopViewChange : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length < 1)
		{
			return false;
		}
		EUiViewName eUiViewName = (EUiViewName)inConditionInfo.GetLimitParams("UIName");
		EUiViewName eUiViewName2 = (EUiViewName)eventArgs[0];
		return eUiViewName == eUiViewName2;
	}
}
