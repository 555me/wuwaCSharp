using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEntityConfigId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ConfigId");
		if (limitParams == null)
		{
			return false;
		}
		int num = int.Parse(limitParams);
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(inTrigger);
		if (entityByActor == null)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityByActor.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		return component.GetPbDataId() == num;
	}
}
