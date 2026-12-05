using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckUIOpen : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("UIName");
		if (limitParams == null)
		{
			return false;
		}
		return UiManager.Instance.IsViewOpen((EUiViewName)limitParams);
	}
}
