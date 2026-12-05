using Aki.Config;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPureModeWhenBattleViewActive : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		bool num = BattleUiModel.Instance.PureModeData?.IsOpen ?? false;
		bool flag = UiManager.Instance.IsViewShow(EUiViewName.BattleView);
		return num & flag;
	}
}
