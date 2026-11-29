using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionGetNewItem : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("ItemId"), out var result) || result == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的ItemId参数不符合条件类型{ELevelGeneralCondition.GetNewItem}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		InventoryModel instance = InventoryModel.Instance;
		if (eventArgs != null && eventArgs.Length != 0)
		{
			AttributeItemData attributeItemData = instance.GetAttributeItemData((int)eventArgs[0]);
			if (attributeItemData == null)
			{
				return (int)eventArgs[0] == result;
			}
			return result == attributeItemData.GetConfigId();
		}
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryCommonItem, result))
		{
			return true;
		}
		HashSet<int>? newAttributeItemUniqueIdList = instance.GetNewAttributeItemUniqueIdList();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in newAttributeItemUniqueIdList)
		{
			AttributeItemData attributeItemData2 = instance.GetAttributeItemData(item);
			if (attributeItemData2 != null)
			{
				hashSet.Add(attributeItemData2.GetConfigId());
			}
		}
		return hashSet.Contains(result);
	}
}
