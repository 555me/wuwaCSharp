using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFishingEntrustState : LevelConditionBase
{
	private const int NONE_OR_FINISHED = -1;

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("EntrustId");
		string limitParams2 = inConditionInfo.GetLimitParams("EntrustState");
		if (!int.TryParse(limitParams, out var result) || !int.TryParse(limitParams2, out var result2))
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)75, "CheckFishingEntrustState条件参数错误, 无法解析为数值", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!FishingQuestModel.Instance.CurrentEntrusts.TryGetValue(result, out var value))
		{
			return result2 == -1;
		}
		return value == (EFishingEntrustState)result2;
	}
}
