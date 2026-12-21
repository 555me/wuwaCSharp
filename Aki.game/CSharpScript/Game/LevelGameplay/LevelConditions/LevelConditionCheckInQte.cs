using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInQte : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		PanelQteModel instance = PanelQteModel.Instance;
		if (instance == null || instance.IsInQte != true)
		{
			return CommonQteController.Instance?.IsInQte() ?? false;
		}
		return true;
	}
}
