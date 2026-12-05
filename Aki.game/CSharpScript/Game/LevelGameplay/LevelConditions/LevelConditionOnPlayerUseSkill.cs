using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnPlayerUseSkill : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		long.TryParse(inConditionInfo.GetLimitParams("SkillId"), out var result);
		long? num = ((eventArgs[1] != null) ? new long?(Convert.ToInt64(eventArgs[1])) : ((long?)null));
		return result == num;
	}
}
