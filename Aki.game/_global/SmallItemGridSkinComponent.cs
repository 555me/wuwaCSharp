using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class SmallItemGridSkinComponent : SmallItemGridComponent
{
	private enum EComponent
	{
		QualitySprite,
		Texture,
		WeaponItem,
		WeaponTexture,
		NumItem,
		NumText
	}

	protected override string? GetResourceId()
	{
		return "UiItem_ItemBSkin";
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? tempData)
	{
		ISmallItemGridSkinComponentParams param = (ISmallItemGridSkinComponentParams)tempData;
		SetActive(visibility: true);
		RefreshTexture(param);
		RefreshQualitySprite(param);
		RefreshWeaponIcon(param);
		RefreshNum(param);
	}

	private void RefreshTexture(ISmallItemGridSkinComponentParams param)
	{
		string texturePath = GetTexturePath(param);
		if (StringUtils.IsEmpty(texturePath))
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(1)).SetUIActive(true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(texturePath);
		SetTextureByPath(resourcePath, GetTexture(1));
	}

	private void RefreshQualitySprite(ISmallItemGridSkinComponentParams param)
	{
		string qualitySpritePath = GetQualitySpritePath(param);
		SetSpriteByPath(qualitySpritePath, GetSprite(0), setSize: false);
	}

	private string GetQualitySpritePath(ISmallItemGridSkinComponentParams param)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int? num = param.QualityId;
		if (!num.HasValue)
		{
			int? skinId = param.SkinId;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(skinId.Value);
			if (itemConfigData == null)
			{
				return "";
			}
			num = itemConfigData.QualityId;
		}
		QualityInfo value = CommonConfig.Instance.GetItemQualityById(num.Value).Value;
		return value.SkinItemBg;
	}

	private string GetTexturePath(ISmallItemGridSkinComponentParams param)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int? skinId = param.SkinId;
		if (!skinId.HasValue)
		{
			return "";
		}
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(skinId.Value))
		{
		case InventoryDefine.EItemDataType.WeaponSkinItem:
			return "T_IconFilterSkin3";
		case InventoryDefine.EItemDataType.RoleSkinItem:
			if (RoleSkinModel.Instance.GetRoleSkinData(skinId.Value).GetSuitWeaponSkinId() > 0)
			{
				return "T_IconFilterSkin1";
			}
			return "T_IconFilterSkin2";
		case InventoryDefine.EItemDataType.FlySkinItem:
		{
			Nullable flySkinConfig = SkinConfig.Instance.GetFlySkinConfig(skinId.Value);
			SkinConfig instance = SkinConfig.Instance;
			FlySkinConfig value = flySkinConfig.Value;
			return instance.GetFlySkinBottomIconResourceId((EFlySkinType)value.SkinType);
		}
		case InventoryDefine.EItemDataType.CalabashSkinItem:
			return "T_IconFilterSkin6";
		case InventoryDefine.EItemDataType.OrnamentItem:
			return "T_IconFilterSkin7";
		default:
			return "";
		}
	}

	private void RefreshWeaponIcon(ISmallItemGridSkinComponentParams param)
	{
		int? skinId = param.SkinId;
		if (!skinId.HasValue)
		{
			GetItem(2).SetUIActive(false);
			return;
		}
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(skinId.Value);
		bool flag = false;
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleSkinItem && RoleSkinModel.Instance.GetRoleSkinData(skinId.Value).GetSuitWeaponSkinId() > 0)
		{
			flag = true;
		}
		GetItem(2).SetUIActive(flag);
		if (flag)
		{
			string payShopPreviewBuyRoleSuitWeaponTexturePath = RoleSkinModel.Instance.GetRoleSkinData(skinId.Value).GetPayShopPreviewBuyRoleSuitWeaponTexturePath();
			SetTextureByPath(payShopPreviewBuyRoleSuitWeaponTexturePath, GetTexture(3));
		}
	}

	private void RefreshNum(ISmallItemGridSkinComponentParams param)
	{
		string bottomText = param.BottomText;
		bool flag = !StringUtils.IsEmpty(bottomText);
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			GetText(5).SetText(bottomText, true);
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
