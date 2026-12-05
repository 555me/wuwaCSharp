using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.PayShop;

public static class PayShopUtil
{
	public static void OpenItemPreview(InventoryDefine.EItemDataType itemType, int itemId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		switch (itemType)
		{
		case InventoryDefine.EItemDataType.OrnamentItem:
			RoleController.Instance.OpenOrnamentPreviewView(itemId, null);
			break;
		case InventoryDefine.EItemDataType.MotorDecorationItem:
		{
			Nullable config = ConfigItemMotorPreviewByItemId.GetConfig(itemId, true);
			if (config.HasValue)
			{
				MotorcycleDiyController instance = MotorcycleDiyController.Instance;
				ItemMotorPreview value = config.Value;
				instance.OpenMotorGeneralPreviewView(value.PreviewId);
			}
			break;
		}
		}
	}
}
