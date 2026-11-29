using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class ItemTipsComponentUtilTool : IStaticVariableResetter
{
	private static Dictionary<EItemTipsType, Type>? TypeDataRelationMap;

	private static Dictionary<EItemTipsType, ETipsUiType>? TypeUiTypeRelationMap;

	private static Dictionary<InventoryDefine.EItemDataType, EItemTipsType>? TypeItemDataRelationMap;

	private static Dictionary<int, EItemTipsType>? ItemIdRelationMap;

	static ItemTipsComponentUtilTool()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TypeDataRelationMap = new Dictionary<EItemTipsType, Type>
		{
			{
				EItemTipsType.Normal,
				typeof(TipsMaterialData)
			},
			{
				EItemTipsType.Weapon,
				typeof(TipsWeaponData)
			},
			{
				EItemTipsType.Vision,
				typeof(TipsVisionData)
			},
			{
				EItemTipsType.Character,
				typeof(TipsCharacterData)
			},
			{
				EItemTipsType.OverPower,
				typeof(TipsOverPowerData)
			},
			{
				EItemTipsType.Card,
				typeof(TipsCardData)
			},
			{
				EItemTipsType.Head,
				typeof(TipsHeadData)
			},
			{
				EItemTipsType.AbyssDango,
				typeof(TipsAbyssDangoData)
			},
			{
				EItemTipsType.HonamiStory,
				typeof(TipsHonamiStoryData)
			},
			{
				EItemTipsType.Furniture,
				typeof(TipsFurnitureData)
			},
			{
				EItemTipsType.RoleSkin,
				typeof(TipsRoleSkinData)
			},
			{
				EItemTipsType.PinballItem,
				typeof(TipsPinballItemData)
			},
			{
				EItemTipsType.DiceGameItem,
				typeof(TipsDiceGameItemData)
			}
		};
		TypeUiTypeRelationMap = new Dictionary<EItemTipsType, ETipsUiType>
		{
			{
				EItemTipsType.Normal,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.Weapon,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.Vision,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.Character,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.OverPower,
				ETipsUiType.PowerTipsItem
			},
			{
				EItemTipsType.Card,
				ETipsUiType.PersonalCardPreviewComponent
			},
			{
				EItemTipsType.Head,
				ETipsUiType.PersonalHeadPreviewComponent
			},
			{
				EItemTipsType.AbyssDango,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.HonamiStory,
				ETipsUiType.HonamiStoryTipsItem
			},
			{
				EItemTipsType.Furniture,
				ETipsUiType.FurnitureTipsItem
			},
			{
				EItemTipsType.RoleSkin,
				ETipsUiType.ItemTipsComponent
			},
			{
				EItemTipsType.PinballItem,
				ETipsUiType.PinballTipsItem
			},
			{
				EItemTipsType.DiceGameItem,
				ETipsUiType.DiceGameTipsItem
			}
		};
		TypeItemDataRelationMap = new Dictionary<InventoryDefine.EItemDataType, EItemTipsType>
		{
			{
				InventoryDefine.EItemDataType.PhantomItem,
				EItemTipsType.Vision
			},
			{
				InventoryDefine.EItemDataType.WeaponItem,
				EItemTipsType.Weapon
			},
			{
				InventoryDefine.EItemDataType.RoleItem,
				EItemTipsType.Character
			},
			{
				InventoryDefine.EItemDataType.CardItem,
				EItemTipsType.Card
			},
			{
				InventoryDefine.EItemDataType.DangoAbyssItem,
				EItemTipsType.AbyssDango
			},
			{
				InventoryDefine.EItemDataType.HonamiStoryItem,
				EItemTipsType.HonamiStory
			},
			{
				InventoryDefine.EItemDataType.FurnitureItem,
				EItemTipsType.Furniture
			},
			{
				InventoryDefine.EItemDataType.RoleSkinItem,
				EItemTipsType.RoleSkin
			},
			{
				InventoryDefine.EItemDataType.PinballWeaponItem,
				EItemTipsType.PinballItem
			},
			{
				InventoryDefine.EItemDataType.PinballRoleItem,
				EItemTipsType.PinballItem
			},
			{
				InventoryDefine.EItemDataType.DiceGameDiceItem,
				EItemTipsType.DiceGameItem
			},
			{
				InventoryDefine.EItemDataType.DiceGameBadgeItem,
				EItemTipsType.DiceGameItem
			},
			{
				InventoryDefine.EItemDataType.DiceGameCoreBadgeItem,
				EItemTipsType.DiceGameItem
			}
		};
		ItemIdRelationMap = new Dictionary<int, EItemTipsType> { 
		{
			6,
			EItemTipsType.OverPower
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		TypeDataRelationMap = null;
		TypeUiTypeRelationMap = null;
		TypeItemDataRelationMap = null;
		ItemIdRelationMap = null;
	}

	public static EItemTipsType? GetItemItemType(int configId)
	{
		if (ItemIdRelationMap.TryGetValue(configId, out var value))
		{
			return value;
		}
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(configId);
		if (!TypeItemDataRelationMap.TryGetValue(itemDataTypeByConfigId, out var value2))
		{
			value2 = EItemTipsType.Normal;
		}
		return value2;
	}

	public static ItemTipsData? GetTipsDataById(int configId, int? incId = null, object? extraParam = null)
	{
		EItemTipsType? itemItemType = GetItemItemType(configId);
		if (!itemItemType.HasValue)
		{
			return null;
		}
		if (!TypeDataRelationMap.TryGetValue(itemItemType.Value, out Type value))
		{
			return null;
		}
		ItemTipsParam itemTipsParam = new ItemTipsParam();
		itemTipsParam.ItemId = configId;
		itemTipsParam.ItemUid = (incId.HasValue ? incId.Value : 0);
		itemTipsParam.ExtraParam = extraParam;
		return (ItemTipsData)Activator.CreateInstance(value, itemTipsParam);
	}

	public static ItemTipsData? GetTipsDataByPram(ItemTipsParam data)
	{
		EItemTipsType? itemItemType = GetItemItemType(data.ItemId);
		if (!itemItemType.HasValue)
		{
			return null;
		}
		if (!TypeDataRelationMap.TryGetValue(itemItemType.Value, out Type value))
		{
			return null;
		}
		return (ItemTipsData)Activator.CreateInstance(value, data);
	}

	public static ETipsUiType GetTipsUiType(EItemTipsType tipsType)
	{
		if (TypeUiTypeRelationMap.TryGetValue(tipsType, out var value))
		{
			return value;
		}
		return ETipsUiType.ItemTipsComponent;
	}
}
