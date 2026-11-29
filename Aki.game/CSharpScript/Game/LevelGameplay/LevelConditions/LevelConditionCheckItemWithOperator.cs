using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckItemWithOperator : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ItemID");
		string limitParams2 = inConditionInfo.GetLimitParams("Count");
		string limitParams3 = inConditionInfo.GetLimitParams("Op");
		if (limitParams == null || limitParams2 == null || limitParams3 == null)
		{
			return false;
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(int.Parse(limitParams));
		int num = int.Parse(limitParams2);
		return CheckCompareValue(limitParams3, itemCountByConfigId, num);
	}
}
