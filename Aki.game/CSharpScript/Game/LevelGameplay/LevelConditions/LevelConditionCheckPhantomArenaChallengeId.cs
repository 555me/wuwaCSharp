using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPhantomArenaChallengeId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int.TryParse(inConditionInfo.GetLimitParams("ChallengeId"), out var result);
		int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
		return result == challengeId;
	}
}
