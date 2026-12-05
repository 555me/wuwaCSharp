using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCurFishingEntrustAvailablePeriod : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		string limitParams = inConditionInfo.GetLimitParams("ExceptedPeriod");
		if (limitParams == null)
		{
			return false;
		}
		int currentTraceEntrust = FishingQuestModel.Instance.CurrentTraceEntrust;
		if (currentTraceEntrust == 0)
		{
			return false;
		}
		Nullable fishingEntrust = FishingConfig.Instance.GetFishingEntrust(currentTraceEntrust);
		string text = limitParams.ToUpper();
		FishingEntrust value = fishingEntrust.Value;
		return text == (value.IsNight ? "NIGHT" : "DAY");
	}
}
