using Aki.Config;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckOnSelectSettingMainType : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("MainType");
		if (limitParams == null)
		{
			return false;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MenuView))
		{
			return false;
		}
		MenuView menuView = UiManager.Instance.GetViewByName(EUiViewName.MenuView) as MenuView;
		return int.Parse(limitParams) == menuView.MenuViewDataExternal.MenuViewDataCurMainType;
	}
}
