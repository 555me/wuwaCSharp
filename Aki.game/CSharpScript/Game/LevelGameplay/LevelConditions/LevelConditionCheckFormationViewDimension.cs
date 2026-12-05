using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFormationViewDimension : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Dimension");
		if (limitParams == null)
		{
			return false;
		}
		return int.Parse(limitParams) switch
		{
			2 => UiManager.Instance.IsViewOpen(EUiViewName.Formation2DView), 
			3 => UiManager.Instance.IsViewOpen(EUiViewName.Formation3DView), 
			_ => false, 
		};
	}
}
