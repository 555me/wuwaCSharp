using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpWeaponPackageData
{
	public List<int> WeaponTrialIdList = new List<int>();

	public static TotalTopUpWeaponPackageData? TryParseWeaponPackageData(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(itemId);
		if (!config.HasValue)
		{
			return null;
		}
		ItemInfo value = config.Value;
		if (!value.Parameters().TryGetValue(2, out var value2))
		{
			return null;
		}
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(value2);
		if (!giftPackageConfig.HasValue)
		{
			return null;
		}
		TotalTopUpWeaponPackageData totalTopUpWeaponPackageData = new TotalTopUpWeaponPackageData();
		GiftPackage value3 = giftPackageConfig.Value;
		foreach (DicIntInt item in value3.ContentIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			CSharpScript.Game.Module.Inventory.ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(key);
			if (itemConfigData == null || itemConfigData.ItemDataType != InventoryDefine.EItemDataType.WeaponItem)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("GiftBagId", value2);
				buffer[1] = ("ItemId", key);
				TotalTopUpUtil.Error("TotalTopUpWeaponPackageData解析错误，包含非武器道具", buffer);
				return null;
			}
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(key);
			if (weaponConfigByItemId.HasValue)
			{
				List<int> weaponTrialIdList = totalTopUpWeaponPackageData.WeaponTrialIdList;
				WeaponConf value4 = weaponConfigByItemId.Value;
				weaponTrialIdList.Add(value4.HandBookTrialId);
			}
		}
		if (totalTopUpWeaponPackageData.WeaponTrialIdList.Count == 0)
		{
			return null;
		}
		TotalTopUpUtil.Debug("TotalTopUpWeaponPackageData解析成功", ("TrialIds", (object)string.Join(",", totalTopUpWeaponPackageData.WeaponTrialIdList)));
		return totalTopUpWeaponPackageData;
	}
}
