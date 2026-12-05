using System;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEncircleCurrentChallengeId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)96, "LevelConditionCheckEncircleCurrentChallengeId配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ChallengeId");
		if (limitParams == null)
		{
			return false;
		}
		int.TryParse(limitParams, out var result);
		return EncirclePlayLevelController.Instance.GetCurrentChallengeId() == result;
	}
}
