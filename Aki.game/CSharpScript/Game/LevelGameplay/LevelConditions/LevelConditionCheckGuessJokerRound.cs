using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGuessJokerRound : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)96, "LevelConditionCheckExploreSkillFlag配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("Round"));
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		bool flag = int.Parse(inConditionInfo.GetLimitParams("Tutorial")) == 1;
		bool flag2 = GuessJokerGamePlayModel.Instance.IsInFirstTutorial();
		if (roundNumber == num)
		{
			return flag == flag2;
		}
		return false;
	}
}
