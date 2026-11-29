using Aki.Config;
using CSharpScript.Game.Module.Map;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTeleportStatus : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("TeleportId");
		string limitParams2 = inConditionInfo.GetLimitParams("State");
		if (limitParams == null)
		{
			return false;
		}
		if (((limitParams2 != null) ? int.Parse(limitParams2) : 0) == 1)
		{
			return MapModel.Instance.CheckTeleportUnlocked(int.Parse(limitParams));
		}
		return !MapModel.Instance.CheckTeleportUnlocked(int.Parse(limitParams));
	}
}
