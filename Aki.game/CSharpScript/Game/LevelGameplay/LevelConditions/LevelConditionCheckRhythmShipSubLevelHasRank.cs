using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRhythmShipSubLevelHasRank : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("Id"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)96, "LevelConditionCheckRhythmShipSubLevelHasRank]配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		return RhythmShipModel.Instance.GetSubLevelHasRank(result);
	}
}
