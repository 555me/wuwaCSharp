using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.SolarSchool;

namespace CSharpScript.Game.Module.ActivityCommonRootView;

public static class CommonChildViewRegistry
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<ECommonChildViewName, (Func<CommonChildViewBase>, string)> ChildViewCreateInfo = new Dictionary<ECommonChildViewName, (Func<CommonChildViewBase>, string)>
	{
		{
			ECommonChildViewName.SolarSchoolMain,
			(() => new SolarSchoolMainPanel(), "UiItem_SolarSchoolMain")
		},
		{
			ECommonChildViewName.SolarSchoolLocation,
			(() => new SolarSchoolLocationPanel(), "UiItem_SolarSchoolMainB")
		},
		{
			ECommonChildViewName.SolarSchoolVisualNovel,
			(() => new SolarSchoolVisualNovelView(), "UiItem_SolarSchoolDialogueSpine")
		},
		{
			ECommonChildViewName.SolarSchoolMap,
			(() => new SolarSchoolMapPanel(), "UiItem_SolarSchoolMapMain")
		},
		{
			ECommonChildViewName.SolarSchoolBehaviorExecute,
			(() => new SolarSchoolBehaviorExecutePanel(), "UiItem_SolarSchoolBehavior")
		},
		{
			ECommonChildViewName.SolarSchoolQuest,
			(() => new SolarSchoolQuestView(), "UiItem_SolarSchoolMission")
		}
	};

	public static (Func<CommonChildViewBase>, string)? TryGetCreateInfo(ECommonChildViewName viewName)
	{
		if (ChildViewCreateInfo.TryGetValue(viewName, out (Func<CommonChildViewBase>, string) value))
		{
			return value;
		}
		return null;
	}
}
