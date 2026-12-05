using Aki.Config;
using CSharpScript.Game.Module.Kurotato;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckKurotatoLevelFinished : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("LevelId");
		if (limitParams == null)
		{
			return false;
		}
		return (KurotatoActivityController.Instance?.GetActivityData())?.IsLevelFinished(int.Parse(limitParams)) ?? false;
	}
}
