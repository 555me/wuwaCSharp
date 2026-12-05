using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDis : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Distance");
		string limitParams2 = inConditionInfo.GetLimitParams("CheckWay");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		float distanceTo = ((AActor)Global.BaseCharacter).GetDistanceTo(inTrigger);
		return limitParams2 switch
		{
			"1" => float.Parse(limitParams) >= distanceTo, 
			"2" => float.Parse(limitParams) <= distanceTo, 
			"3" => float.Parse(limitParams) != distanceTo, 
			_ => false, 
		};
	}
}
