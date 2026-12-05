using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public static class TotalTopUpDefine
{
	[StaticVariableRuleIgnore]
	public static readonly List<(Func<int, ItemConfig, bool>, Action<int, ItemConfig>)> itemTipsFunctionList = new List<(Func<int, ItemConfig, bool>, Action<int, ItemConfig>)> { (CheckIsOrnament, ShowOrnamentPreview) };

	private static bool CheckIsOrnament(int id, ItemConfig itemConfig)
	{
		if (itemConfig == null)
		{
			return false;
		}
		return itemConfig.ItemType == InventoryDefine.EItemType.Ornament;
	}

	private static void ShowOrnamentPreview(int id, ItemConfig itemConfig)
	{
		RoleController.Instance.OpenOrnamentPreviewView(id, null);
	}
}
