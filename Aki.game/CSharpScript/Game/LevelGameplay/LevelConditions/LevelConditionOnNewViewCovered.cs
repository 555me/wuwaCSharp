using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnNewViewCovered : LevelConditionBase
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<EUiViewName> WhiteList = new HashSet<EUiViewName>
	{
		EUiViewName.GuideFocusView,
		EUiViewName.GuideTipsView,
		EUiViewName.GuideTutorialView,
		EUiViewName.GuideTutorialPopView,
		EUiViewName.GuideTutorialTipsView,
		EUiViewName.NetWorkMaskView
	};

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("FocusView");
		EUiViewName eUiViewName = (EUiViewName)eventArgs[0];
		if (limitParams != eUiViewName)
		{
			return !WhiteList.Contains(eUiViewName);
		}
		return false;
	}
}
