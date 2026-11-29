using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckIsShowProgressBarInMapExploreDetailView : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MapExploreDetailView);
		if (viewByName == null)
		{
			return false;
		}
		return (viewByName as MapExploreDetailView).IsShowProgressBar == true;
	}
}
