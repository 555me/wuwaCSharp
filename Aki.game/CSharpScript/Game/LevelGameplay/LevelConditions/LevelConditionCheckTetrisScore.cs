using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTetrisScore : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("Score"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)96, "LevelConditionCheckTetrisLevelId配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) is TetrisPlayView tetrisPlayView)
		{
			return tetrisPlayView.GetTetrisPlayController().GetCurrentScore() >= result;
		}
		return false;
	}
}
