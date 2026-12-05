using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPinballWeaponCount : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Count");
		if (string.IsNullOrEmpty(limitParams) || !int.TryParse(limitParams, out var result) || result < 0)
		{
			return false;
		}
		return PinballModel.Instance.GetAllWeaponDataList().Count >= result;
	}
}
