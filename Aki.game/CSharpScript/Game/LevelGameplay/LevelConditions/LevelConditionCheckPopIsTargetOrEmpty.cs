using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPopIsTargetOrEmpty : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("UIName");
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Pop);
		EUiViewName? eUiViewName = topView?.ViewInfo?.Name;
		if (string.IsNullOrEmpty(limitParams))
		{
			return topView == null;
		}
		if (eUiViewName.HasValue)
		{
			return eUiViewName == (EUiViewName)limitParams;
		}
		return false;
	}
}
