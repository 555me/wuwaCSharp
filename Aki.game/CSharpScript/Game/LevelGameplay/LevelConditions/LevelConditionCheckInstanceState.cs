using Aki.Config;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInstanceState : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("InstanceId");
		if (limitParams == null)
		{
			return false;
		}
		int instanceId = int.Parse(limitParams);
		string limitParams2 = inConditionInfo.GetLimitParams("State");
		return ((limitParams2 != null) ? int.Parse(limitParams2) : 0) switch
		{
			1 => InstanceDungeonEntranceModel.Instance.CheckInstanceFinished(instanceId), 
			2 => !InstanceDungeonEntranceModel.Instance.CheckInstanceFinished(instanceId), 
			_ => false, 
		};
	}
}
