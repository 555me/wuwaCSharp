using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionMotorMovieModeStateChange : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("State");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, "条件：检查摩托车状态 需要配置状态作为参数", new ReadOnlySpan<(string, object)>(("condition id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(limitParams);
		return (((bool)eventArgs[0]) ? 1 : 0) == num;
	}
}
