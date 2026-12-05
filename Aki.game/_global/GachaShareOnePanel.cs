using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaShareOnePanel : UiPanelBase
{
	private enum EComponent
	{
		TextureBg,
		StarLayout,
		StarItem,
		TxtName,
		WeaponElementBg,
		TextureElement,
		TxtDesc,
		SpriteWeapon
	}

	private SimpleGenericLayout? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(1));
		Refresh(OpenParam as GachaResult);
	}

	public void Refresh(GachaResult gachaResult)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (gachaResult == null || gachaResult.Proto_GachaReward == null)
		{
			return;
		}
		int itemId = gachaResult.Proto_GachaReward.ItemId;
		Nullable config = ConfigGaChaShareById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			return;
		}
		GaChaShare value = config.Value;
		SetTextureByPath(value.SharePic, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		value = config.Value;
		instance.SetLocalTextNew(text, value.Desc);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return;
		}
		StarLayout.RebuildLayout(itemConfigData.QualityId);
		GetText(3).ShowTextNew(itemConfigData.Name);
		UUITexture texture = GetTexture(5);
		UUISprite sprite = GetSprite(7);
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId);
		GetItem(4).SetUIActive(itemIdType == InventoryDefine.EItemDataType.WeaponItem);
		((UUIItem)texture).SetUIActive(itemIdType == InventoryDefine.EItemDataType.RoleItem);
		((UUIItem)sprite).SetUIActive(itemIdType != InventoryDefine.EItemDataType.RoleItem);
		if (itemIdType == InventoryDefine.EItemDataType.RoleItem)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(itemId);
			if (roleConfig.HasValue)
			{
				RoleInfo value2 = roleConfig.Value;
				int elementId = value2.ElementId;
				Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
				if (elementConfig.HasValue)
				{
					ElementInfo value3 = elementConfig.Value;
					SetTextureByPath(value3.Icon, texture);
					value3 = elementConfig.Value;
					((UUIItem)texture).SetColor(FColor.FromHex(value3.ElementColor));
				}
			}
			return;
		}
		Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId);
		if (weaponConfigByItemId.HasValue)
		{
			WeaponConfig instance2 = WeaponConfig.Instance;
			WeaponConf value4 = weaponConfigByItemId.Value;
			string weaponIconPath = instance2.GetWeaponIconPath(value4.WeaponType);
			if (!string.IsNullOrEmpty(weaponIconPath))
			{
				SetSpriteByPath(weaponIconPath, sprite, setSize: false);
			}
		}
	}
}
