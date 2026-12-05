using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGolemHackingId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!(UiManager.Instance.GetViewByName(EUiViewName.GolemHackingGameView) is GolemHackingGameView golemHackingGameView))
		{
			return false;
		}
		return int.Parse(inConditionInfo.GetLimitParams("ID")) == golemHackingGameView.GetConfigId();
	}
}
