using Aki.Config;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTypeItemPickUp : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Type");
		if (limitParams == null)
		{
			return false;
		}
		int num = int.Parse(limitParams);
		ItemInfo value = ItemConfig.Instance.GetConfig((int)eventArgs[0]).Value;
		return value.MainTypeId == num;
	}
}
