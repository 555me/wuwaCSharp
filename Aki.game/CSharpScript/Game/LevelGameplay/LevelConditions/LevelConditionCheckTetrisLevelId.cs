using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTetrisLevelId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("Id"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, "LevelConditionCheckTetrisLevelId配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) is TetrisPlayView tetrisPlayView)
		{
			Nullable currentConfig = tetrisPlayView.GetTetrisPlayController().GetCurrentConfig();
			int? num;
			if (!currentConfig.HasValue)
			{
				num = null;
			}
			else
			{
				Tetris valueOrDefault = currentConfig.GetValueOrDefault();
				num = valueOrDefault.Id;
			}
			return num == result;
		}
		return false;
	}
}
