using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnGuideTriggerEvent : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (eventArgs.Length == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Name");
		if ((string)ListExtensions.GetValueOrDefault<object>((IReadOnlyList<object>)eventArgs, 0, (object)null) == limitParams)
		{
			return true;
		}
		return false;
	}
}
