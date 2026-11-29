using System;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnFlagChallengeCalculatedLevelOver : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Level");
		if (limitParams == null || int.TryParse(limitParams, out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, "LevelConditionOnFlagChallengeCalculatedLevelOver配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		return FlagChallengeBattleModel.Instance.GetCalculatedLevel() >= result;
	}
}
