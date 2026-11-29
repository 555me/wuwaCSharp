using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckUIOpenDone : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length < 1)
		{
			return false;
		}
		EUiViewName eUiViewName = (EUiViewName)eventArgs[0];
		string limitParams = inConditionInfo.GetLimitParams("UIName");
		if (limitParams == null)
		{
			return false;
		}
		if (eUiViewName != limitParams)
		{
			return false;
		}
		return UiManager.Instance.IsViewOpen((EUiViewName)limitParams);
	}
}
