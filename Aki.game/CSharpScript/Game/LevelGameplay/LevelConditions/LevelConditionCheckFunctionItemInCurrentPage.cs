using Aki.Config;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFunctionItemInCurrentPage : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("FunctionId"), out var result) || result <= 0)
		{
			return false;
		}
		if (!(UiManager.Instance.GetViewByName(EUiViewName.FunctionView) is FunctionView { IsShowOrShowing: not false } functionView) || !functionView.IsUiActiveInHierarchy())
		{
			return false;
		}
		return functionView.IsFunctionItemInCurrentPage(result);
	}
}
