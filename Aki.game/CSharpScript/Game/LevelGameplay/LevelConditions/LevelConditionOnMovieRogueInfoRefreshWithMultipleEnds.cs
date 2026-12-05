using System;
using Aki.Config;
using CSharpScript.Game.Module.PermanentRogue;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnMovieRogueInfoRefreshWithMultipleEnds : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int instId = Convert.ToInt32(eventArgs[0]);
		return ActivityPermanentRogueModel.Instance.GetInstDungeonEndingTotalCount(instId) > 1;
	}
}
