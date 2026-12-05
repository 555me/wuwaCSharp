using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFishingTechUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("FishingTechId"), out var result))
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)75, "CheckFishingTechUnlock条件参数错误, 无法解析为数值", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = (inConditionInfo.GetLimitParams("ReverseUnlockCheck") ?? "FALSE").ToUpper() == "TRUE";
		return FishingModel.Instance.GetFishingTechUnlock(result) != flag;
	}
}
