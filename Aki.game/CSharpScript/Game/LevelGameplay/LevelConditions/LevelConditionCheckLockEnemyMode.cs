using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckLockEnemyMode : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		string limitParams = inConditionInfo.GetLimitParams("ModeIndex");
		if (limitParams == null)
		{
			return false;
		}
		int num = int.Parse(limitParams);
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.KeyboardLockEnemyMode);
		int? currentValue2 = GameSettingsManager.Instance.GetCurrentValue(EFunction.GamepadLockEnemyMode);
		EInputControllerMainType inputControllerMainType = Info.Instance.InputControllerMainType;
		return (int)inputControllerMainType switch
		{
			1 => num == currentValue, 
			2 => num == currentValue2, 
			3 => num == 0, 
			_ => false, 
		};
	}
}
