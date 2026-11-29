using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInteractiveItemsFunctionEnable : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("CheckValue");
		if (string.IsNullOrEmpty(limitParams))
		{
			return false;
		}
		return limitParams == "TRUE" == InventoryModel.Instance.GetInteractiveItemsFunctionEnable();
	}
}
