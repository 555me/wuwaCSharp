using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnDangoAbyssPluginRoleSelect : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = (int)eventArgs[0];
		string limitParams = inConditionInfo.GetLimitParams("Index");
		if (limitParams == null || !int.TryParse(limitParams, out var result) || num == 0)
		{
			return false;
		}
		return !DangoAbyssModel.Instance.GetSlotLockState(num, result);
	}
}
