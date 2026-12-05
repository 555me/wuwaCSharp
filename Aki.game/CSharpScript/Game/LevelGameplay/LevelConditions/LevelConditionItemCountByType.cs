using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionItemCountByType : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ItemType");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("Value");
		string limitParams3 = inConditionInfo.GetLimitParams("Op");
		if (limitParams3 == null)
		{
			return false;
		}
		int num = ((limitParams2 != null) ? int.Parse(limitParams2) : 0);
		return CheckCompareValue(limitParams3, InventoryModel.Instance.GetItemDataBaseByItemType((InventoryDefine.EItemType)result).Count, num);
	}
}
