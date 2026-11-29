using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpRolePackageData
{
	public int GiftBagItemId;

	public List<int> RoleList = new List<int>();

	public List<int> RoleTrialIdList = new List<int>();

	public int ItemId;

	public int ItemCount;

	public static TotalTopUpRolePackageData? TryParsePackageData(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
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
		if (giftPackageConfig.HasValue)
		{
			GiftPackage value3 = giftPackageConfig.Value;
			if ((int)value3.Type == 5)
			{
				TotalTopUpRolePackageData totalTopUpRolePackageData = new TotalTopUpRolePackageData();
				value3 = giftPackageConfig.Value;
				foreach (DicIntInt item in value3.ContentIter())
				{
					DicIntInt current = item;
					int key = current.Key;
					int value4 = current.Value;
					CSharpScript.Game.Module.Inventory.ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(key);
					if (itemConfigData != null && itemConfigData.ItemDataType == InventoryDefine.EItemDataType.RoleItem)
					{
						Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(key);
						totalTopUpRolePackageData.RoleList.Add(roleConfig.HasValue ? key : 0);
					}
					else if (totalTopUpRolePackageData.ItemId > 0)
					{
						TotalTopUpUtil.Error("TotalTopUpRolePackageData解析错误，包含多个非角色道具", ("GiftBagId", (object)value2));
					}
					else
					{
						totalTopUpRolePackageData.ItemId = key;
						totalTopUpRolePackageData.ItemCount = value4;
					}
				}
				totalTopUpRolePackageData.GiftBagItemId = itemId;
				totalTopUpRolePackageData.RoleTrialIdList = new List<int>();
				foreach (int role in totalTopUpRolePackageData.RoleList)
				{
					totalTopUpRolePackageData.RoleTrialIdList.Add(RoleIdToTrialId(role));
				}
				TotalTopUpUtil.Debug("TotalTopUpRolePackageData解析成功", default(ReadOnlySpan<(string, object)>));
				return totalTopUpRolePackageData;
			}
		}
		return null;
	}

	private static int RoleIdToTrialId(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(roleId);
		if (!gachaTextureInfo.HasValue)
		{
			return 0;
		}
		GachaTextureInfo valueOrDefault = gachaTextureInfo.GetValueOrDefault();
		return valueOrDefault.TrialId;
	}
}
