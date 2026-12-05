using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionDistanceLess : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("StartTarget");
		string limitParams2 = inConditionInfo.GetLimitParams("EndTargetTag");
		string limitParams3 = inConditionInfo.GetLimitParams("Distance");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		AActor val = inTrigger;
		if (limitParams != "Trigger")
		{
			val = LevelGeneralCommons.FindTargetWithTag(limitParams);
		}
		if (val == null)
		{
			return false;
		}
		AActor val2 = LevelGeneralCommons.FindTargetWithTag(limitParams2);
		if (val2 == null)
		{
			return false;
		}
		return val.GetDistanceTo(val2) < float.Parse(limitParams3);
	}
}
