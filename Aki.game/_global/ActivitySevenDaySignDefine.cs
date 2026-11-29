using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public static class ActivitySevenDaySignDefine
{
	public static void OpenSignActivityRewardPreviewWhenLocked(int itemId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) == InventoryDefine.EItemDataType.MotorDecorationItem)
		{
			Nullable config = ConfigItemMotorPreviewByItemId.GetConfig(itemId, true);
			if (config.HasValue)
			{
				ItemMotorPreview value = config.Value;
				if (value.PreviewId > 0)
				{
					MotorcycleDiyController instance = MotorcycleDiyController.Instance;
					value = config.Value;
					instance.OpenMotorGeneralPreviewView(value.PreviewId);
					return;
				}
			}
		}
		ItemController.Instance.OpenItemTipsByItemId(itemId);
	}
}
