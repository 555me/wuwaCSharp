using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckUIState : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("UIName");
		string limitParams2 = inConditionInfo.GetLimitParams("UIState");
		if (limitParams == null || limitParams2 == null || !int.TryParse(limitParams2, out var result))
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的参数不符合条件类型{ELevelGeneralCondition.CheckUIState}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (result != 0)
		{
			return UiManager.Instance.IsViewShow((EUiViewName)limitParams);
		}
		return !UiManager.Instance.IsViewShow((EUiViewName)limitParams);
	}
}
