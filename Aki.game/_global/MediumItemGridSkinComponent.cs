using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class MediumItemGridSkinComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int WeaponTexture = 0;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemASkin";
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		if (data is int itemConfigId)
		{
			SetActive(visibility: true);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(GetTexturePath(itemConfigId));
			SetTextureByPath(resourcePath, GetTexture(0));
		}
	}

	private string GetTexturePath(int itemConfigId)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemConfigId))
		{
		case InventoryDefine.EItemDataType.WeaponSkinItem:
			return "T_IconFilterSkin3";
		case InventoryDefine.EItemDataType.RoleSkinItem:
		{
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(itemConfigId);
			if (roleSkinData != null && roleSkinData.GetSuitWeaponSkinId() > 0)
			{
				return "T_IconFilterSkin1";
			}
			return "T_IconFilterSkin2";
		}
		case InventoryDefine.EItemDataType.FlySkinItem:
		{
			Nullable flySkinConfig = SkinConfig.Instance.GetFlySkinConfig(itemConfigId);
			if (flySkinConfig.HasValue)
			{
				SkinConfig instance = SkinConfig.Instance;
				FlySkinConfig value = flySkinConfig.Value;
				return instance.GetFlySkinBottomIconResourceId((EFlySkinType)value.SkinType);
			}
			break;
		}
		case InventoryDefine.EItemDataType.CalabashSkinItem:
			return "T_IconFilterSkin6";
		case InventoryDefine.EItemDataType.OrnamentItem:
			return "T_IconFilterSkin7";
		}
		return "";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
