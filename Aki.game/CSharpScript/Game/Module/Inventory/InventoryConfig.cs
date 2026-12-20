using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkipInterface;
using Google.FlatBuffers;

namespace CSharpScript.Game.Module.Inventory;

[Config(0)]
public class InventoryConfig : ConfigBase
{
	private IReadOnlyList<int>? ErrorPhantomSpecialIdList;

	private readonly Dictionary<int, ItemInfo> CommonItemConfigMap = new Dictionary<int, ItemInfo>();

	private readonly Dictionary<int, WeaponConf> WeaponItemConfigMap = new Dictionary<int, WeaponConf>();

	private readonly Dictionary<int, PhantomItem> PhantomItemConfigMap = new Dictionary<int, PhantomItem>();

	private readonly Stat StatGetItemConfigData = Stat.Create("GetItemConfigData", "", "");

	private readonly Lru<int, ItemConfig> Lru;

	private const int ITEM_LRU_SIZE = 256;

	private static InventoryConfig? _Instance;

	public static InventoryConfig Instance => _Instance;

	public InventoryConfig()
	{
		Lru = new Lru<int, ItemConfig>(256, (Func<int, ItemConfig>)GetItemConfigDataRef, (Action<ItemConfig>)null);
	}

	public IReadOnlyList<ItemMainType>? GetAllMainTypeConfig()
	{
		return ConfigItemMainTypeAll.GetConfigList(true);
	}

	public Nullable GetItemMainTypeConfig(int itemTypeId)
	{
		return ConfigItemMainTypeById.GetConfig(itemTypeId, true);
	}

	public int? GetItemMainTypeFilterSortUseWayId(int itemTypeId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemMainTypeConfig = GetItemMainTypeConfig(itemTypeId);
		if (!itemMainTypeConfig.HasValue)
		{
			return null;
		}
		ItemMainType value = itemMainTypeConfig.Value;
		return value.UseWayId;
	}

	public Nullable GetAccessPathConfig(int accessPathId)
	{
		return SkipInterfaceConfig.Instance.GetAccessPathConfig(accessPathId);
	}

	public Nullable GetItemQualityConfig(int qualityId)
	{
		return ConfigQualityInfoById.GetConfig(qualityId, true);
	}

	public ItemConfig? GetItemConfigData(int configId)
	{
		ItemConfig itemConfig = Lru.Get(configId);
		if (itemConfig != null)
		{
			Lru.Put(itemConfig);
			return itemConfig;
		}
		itemConfig = Lru.Create(configId);
		if (itemConfig == null)
		{
			return null;
		}
		Lru.Put(itemConfig);
		return itemConfig;
	}

	public string? GetItemConfigValueByParam(int configId, string? param, string tag)
	{
		ItemConfig itemConfigDataRef = GetItemConfigDataRef(configId);
		if (itemConfigDataRef == null || param == null)
		{
			return null;
		}
		switch (param)
		{
		case "Icon":
			return itemConfigDataRef.Icon;
		case "IconMiddle":
			return itemConfigDataRef.IconMiddle;
		case "IconSmall":
			return itemConfigDataRef.IconSmall;
		case "IconBig":
			return itemConfigDataRef.IconBig;
		default:
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)tag)));
			return null;
		}
	}

	private ItemConfig? GetItemConfigDataRef(int configId)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		IFlatbufferObject val = null;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = GetItemDataTypeByConfigId(configId);
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.WeaponItem:
			val = (IFlatbufferObject)(object)GetWeaponItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.PhantomItem:
			val = (IFlatbufferObject)(object)GetPhantomItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.PhantomCustomize:
		{
			Nullable phantomCustomizeItemConfig = GetPhantomCustomizeItemConfig(configId);
			if (phantomCustomizeItemConfig.HasValue)
			{
				PhantomCustomizeItem value = phantomCustomizeItemConfig.Value;
				if (value.SkinItemId > 0)
				{
					value = phantomCustomizeItemConfig.Value;
					val = (IFlatbufferObject)(object)GetPhantomItemConfig(value.SkinItemId);
				}
				else
				{
					value = phantomCustomizeItemConfig.Value;
					val = (IFlatbufferObject)(object)GetPhantomItemConfig(value.PhantomId);
				}
			}
			break;
		}
		case InventoryDefine.EItemDataType.CommonItem:
			val = (IFlatbufferObject)(object)GetItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.VirtualItem:
			val = (IFlatbufferObject)(object)GetItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.RoleItem:
			val = (IFlatbufferObject)(object)RoleConfig.Instance.GetRoleConfig(configId);
			break;
		case InventoryDefine.EItemDataType.CardItem:
			val = (IFlatbufferObject)(object)ConfigBackgroundCardById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PreviewItem:
			val = (IFlatbufferObject)(object)GetPreviewItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.RogueCurrency:
			val = (IFlatbufferObject)(object)ConfigRogueCurrencyById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.RogueResCurrency:
			val = (IFlatbufferObject)(object)ConfigRogueResCurrencyById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.WeaponSkinItem:
			val = (IFlatbufferObject)(object)ConfigWeaponSkinById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.RoleSkinItem:
			val = (IFlatbufferObject)(object)ConfigRoleSkinById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.FlySkinItem:
			val = (IFlatbufferObject)(object)ConfigFlySkinConfigById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PlayerHeadItem:
			val = (IFlatbufferObject)(object)ConfigPlayerHeadReById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.DangoAbyssItem:
			val = (IFlatbufferObject)(object)ConfigAbyssItemById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhantomArenaCard:
			val = (IFlatbufferObject)(object)ConfigPhantomBattleCardById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhantomArenaBadge:
			val = (IFlatbufferObject)(object)ConfigPhantomBattleBadgeById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.HonamiStoryItem:
			val = (IFlatbufferObject)(object)ConfigHonamiStoryItemById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.HonamiStoryWeapon:
			val = (IFlatbufferObject)(object)ConfigHonamiStoryWeaponById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.CalabashSkinItem:
			val = (IFlatbufferObject)(object)ConfigCalabashSkinById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.InfrastructureItem:
			val = (IFlatbufferObject)(object)GetItemConfig(configId);
			break;
		case InventoryDefine.EItemDataType.MotorFrameItem:
			val = (IFlatbufferObject)(object)ConfigMotorFrameById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MotorStickerItem:
			val = (IFlatbufferObject)(object)ConfigMotorStickerById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MotorDecorationItem:
			val = (IFlatbufferObject)(object)ConfigMotorDecorationsById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MotorSkinItem:
			val = (IFlatbufferObject)(object)ConfigMotorSkinById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.FurnitureItem:
			val = (IFlatbufferObject)(object)ConfigFurnitureById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.OrnamentItem:
			val = (IFlatbufferObject)(object)ConfigOrnamentById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhoneChatDialog:
			val = (IFlatbufferObject)(object)ConfigChatDialogById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhoneChatBackGround:
			val = (IFlatbufferObject)(object)ConfigChatBgById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhoneChatTheme:
			val = (IFlatbufferObject)(object)ConfigChatThemeById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PhoneChatCharm:
			val = (IFlatbufferObject)(object)ConfigChatCharmById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PinballRoleItem:
			val = (IFlatbufferObject)(object)ConfigPinballRoleConfigById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.PinballWeaponItem:
			val = (IFlatbufferObject)(object)ConfigPinballWeaponConfigById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.RoverRogueCurrency:
			val = (IFlatbufferObject)(object)RoverlikeConfig.Instance.GetCurrencyConfig(configId);
			break;
		case InventoryDefine.EItemDataType.DangoBrawlRoleItem:
			val = (IFlatbufferObject)(object)ConfigDangoBrawlRoleById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MechaModelItem:
			val = (IFlatbufferObject)(object)ConfigMechaModelById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MechaPartItem:
			val = (IFlatbufferObject)(object)ConfigMechaPartById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MechaDyeColorItem:
			val = (IFlatbufferObject)(object)ConfigMechaDyeColorById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.MechaChromaItem:
			val = (IFlatbufferObject)(object)ConfigMechaChromaById.GetConfig(configId, true);
			break;
		case InventoryDefine.EItemDataType.DiceGameDiceItem:
			val = (IFlatbufferObject)(object)DiceGameConfig.Instance.GetDice(configId);
			break;
		case InventoryDefine.EItemDataType.DiceGameBadgeItem:
			val = (IFlatbufferObject)(object)DiceGameConfig.Instance.GetBadge(configId);
			break;
		case InventoryDefine.EItemDataType.DiceGameCoreBadgeItem:
			val = (IFlatbufferObject)(object)DiceGameConfig.Instance.GetCoreBadge(configId);
			break;
		}
		if (val == null)
		{
			return null;
		}
		ItemConfig itemConfig = new ItemConfig();
		itemConfig.Refresh(val, itemDataTypeByConfigId, configId);
		return itemConfig;
	}

	public InventoryDefine.EItemDataType GetItemDataTypeByConfigId(int? configId)
	{
		if (!configId.HasValue)
		{
			return InventoryDefine.EItemDataType.CommonItem;
		}
		if (ErrorPhantomSpecialIdList == null)
		{
			ErrorPhantomSpecialIdList = GetErrorPhantomSpecialIdList();
		}
		bool flag = false;
		if (ErrorPhantomSpecialIdList != null)
		{
			for (int i = 0; i < ErrorPhantomSpecialIdList.Count; i++)
			{
				if (ErrorPhantomSpecialIdList[i] == configId.Value)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return InventoryDefine.EItemDataType.PhantomCustomize;
		}
		if (configId >= InventoryDefine.weaponIdRange[0] && configId <= InventoryDefine.weaponIdRange[1])
		{
			return InventoryDefine.EItemDataType.WeaponItem;
		}
		if (configId >= InventoryDefine.phantomIdRange[0] && configId <= InventoryDefine.phantomIdRange[1])
		{
			return InventoryDefine.EItemDataType.PhantomItem;
		}
		if (configId >= InventoryDefine.phantomSpecificIdRange[0] && configId <= InventoryDefine.phantomSpecificIdRange[1])
		{
			return InventoryDefine.EItemDataType.PhantomCustomize;
		}
		if (configId >= InventoryDefine.roleIdRange[0] && configId <= InventoryDefine.roleIdRange[1])
		{
			return InventoryDefine.EItemDataType.RoleItem;
		}
		if (configId >= InventoryDefine.virtualIdRange[0] && configId <= InventoryDefine.virtualIdRange[1])
		{
			return InventoryDefine.EItemDataType.VirtualItem;
		}
		if (configId >= InventoryDefine.cardIdRange[0] && configId <= InventoryDefine.cardIdRange[1])
		{
			return InventoryDefine.EItemDataType.CardItem;
		}
		if (configId >= InventoryDefine.previewItemIdRange[0] && configId <= InventoryDefine.previewItemIdRange[1])
		{
			return InventoryDefine.EItemDataType.PreviewItem;
		}
		if (configId >= InventoryDefine.rogueCurrencyIdRange[0] && configId <= InventoryDefine.rogueCurrencyIdRange[1])
		{
			return InventoryDefine.EItemDataType.RogueCurrency;
		}
		if (configId >= InventoryDefine.rogueResCurrencyIdRange[0] && configId <= InventoryDefine.rogueResCurrencyIdRange[1])
		{
			return InventoryDefine.EItemDataType.RogueResCurrency;
		}
		if (configId >= InventoryDefine.roverRogueCurrencyIdRange[0] && configId <= InventoryDefine.roverRogueCurrencyIdRange[1])
		{
			return InventoryDefine.EItemDataType.RoverRogueCurrency;
		}
		if (configId >= InventoryDefine.dangoBrawlRoleIdRange[0] && configId <= InventoryDefine.dangoBrawlRoleIdRange[1])
		{
			return InventoryDefine.EItemDataType.DangoBrawlRoleItem;
		}
		if (configId >= InventoryDefine.weaponSkinIdRange[0] && configId < InventoryDefine.weaponSkinIdRange[1])
		{
			return InventoryDefine.EItemDataType.WeaponSkinItem;
		}
		if (configId >= InventoryDefine.roleSkinIdRange[0] && configId < InventoryDefine.roleSkinIdRange[1])
		{
			return InventoryDefine.EItemDataType.RoleSkinItem;
		}
		if (configId >= InventoryDefine.playerHeadRange[0] && configId < InventoryDefine.playerHeadRange[1])
		{
			return InventoryDefine.EItemDataType.PlayerHeadItem;
		}
		if (configId >= InventoryDefine.DangoAbyssItemRange[0] && configId < InventoryDefine.DangoAbyssItemRange[1])
		{
			return InventoryDefine.EItemDataType.DangoAbyssItem;
		}
		if (configId >= InventoryDefine.flySkinIdRange[0] && configId < InventoryDefine.flySkinIdRange[1])
		{
			return InventoryDefine.EItemDataType.FlySkinItem;
		}
		if (configId >= InventoryDefine.PhantomArenaCardItemRange[0] && configId < InventoryDefine.PhantomArenaCardItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhantomArenaCard;
		}
		if (configId >= InventoryDefine.PhantomArenaBadgeItemRange[0] && configId < InventoryDefine.PhantomArenaBadgeItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhantomArenaBadge;
		}
		if (configId >= InventoryDefine.HonamiStoryItemRange[0] && configId <= InventoryDefine.HonamiStoryItemRange[1])
		{
			return InventoryDefine.EItemDataType.HonamiStoryItem;
		}
		if (configId >= InventoryDefine.HonamiStoryWeaponRange[0] && configId <= InventoryDefine.HonamiStoryWeaponRange[1])
		{
			return InventoryDefine.EItemDataType.HonamiStoryWeapon;
		}
		if (configId >= InventoryDefine.calabashSkinIdRange[0] && configId < InventoryDefine.calabashSkinIdRange[1])
		{
			return InventoryDefine.EItemDataType.CalabashSkinItem;
		}
		if (configId >= InventoryDefine.InfrastructureItemRange[0] && configId < InventoryDefine.InfrastructureItemRange[1])
		{
			return InventoryDefine.EItemDataType.InfrastructureItem;
		}
		if (configId >= InventoryDefine.MotorFrameItemRange[0] && configId < InventoryDefine.MotorFrameItemRange[1])
		{
			return InventoryDefine.EItemDataType.MotorFrameItem;
		}
		if (configId >= InventoryDefine.MotorStickerItemRange[0] && configId < InventoryDefine.MotorStickerItemRange[1])
		{
			return InventoryDefine.EItemDataType.MotorStickerItem;
		}
		if (configId >= InventoryDefine.MotorDecorationItemRange[0] && configId < InventoryDefine.MotorDecorationItemRange[1])
		{
			return InventoryDefine.EItemDataType.MotorDecorationItem;
		}
		if (configId >= InventoryDefine.MotorSkinItemRange[0] && configId < InventoryDefine.MotorSkinItemRange[1])
		{
			return InventoryDefine.EItemDataType.MotorSkinItem;
		}
		if (configId >= InventoryDefine.PhoneChatDialogItemRange[0] && configId < InventoryDefine.PhoneChatDialogItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhoneChatDialog;
		}
		if (configId >= InventoryDefine.PhoneChatBackGroundItemRange[0] && configId < InventoryDefine.PhoneChatBackGroundItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhoneChatBackGround;
		}
		if (configId >= InventoryDefine.PhoneChatThemeItemRange[0] && configId <= InventoryDefine.PhoneChatThemeItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhoneChatTheme;
		}
		if (configId >= InventoryDefine.PhoneChatCharmItemRange[0] && configId <= InventoryDefine.PhoneChatCharmItemRange[1])
		{
			return InventoryDefine.EItemDataType.PhoneChatCharm;
		}
		if (configId >= InventoryDefine.FurnitureItemRange[0] && configId < InventoryDefine.FurnitureItemRange[1])
		{
			return InventoryDefine.EItemDataType.FurnitureItem;
		}
		if (configId >= InventoryDefine.OrnamentItemRange[0] && configId < InventoryDefine.OrnamentItemRange[1])
		{
			return InventoryDefine.EItemDataType.OrnamentItem;
		}
		if (configId >= InventoryDefine.PinballRoleItemRange[0] && configId < InventoryDefine.PinballRoleItemRange[1])
		{
			return InventoryDefine.EItemDataType.PinballRoleItem;
		}
		if (configId >= InventoryDefine.PinballWeaponItemRange[0] && configId < InventoryDefine.PinballWeaponItemRange[1])
		{
			return InventoryDefine.EItemDataType.PinballWeaponItem;
		}
		if (configId >= InventoryDefine.MechaModelItemRange[0] && configId <= InventoryDefine.MechaModelItemRange[1])
		{
			return InventoryDefine.EItemDataType.MechaModelItem;
		}
		if (configId >= InventoryDefine.MechaPartItemRange[0] && configId <= InventoryDefine.MechaPartItemRange[1])
		{
			return InventoryDefine.EItemDataType.MechaPartItem;
		}
		if (configId >= InventoryDefine.MechaDyeColorItemRange[0] && configId <= InventoryDefine.MechaDyeColorItemRange[1])
		{
			return InventoryDefine.EItemDataType.MechaDyeColorItem;
		}
		if (configId >= InventoryDefine.MechaChromaItemRange[0] && configId <= InventoryDefine.MechaChromaItemRange[1])
		{
			return InventoryDefine.EItemDataType.MechaChromaItem;
		}
		if (configId >= InventoryDefine.DiceGameDiceItemRange[0] && configId <= InventoryDefine.DiceGameDiceItemRange[1])
		{
			return InventoryDefine.EItemDataType.DiceGameDiceItem;
		}
		if (configId >= InventoryDefine.DiceGameCoreBadgeItemRange[0] && configId <= InventoryDefine.DiceGameCoreBadgeItemRange[1])
		{
			return InventoryDefine.EItemDataType.DiceGameCoreBadgeItem;
		}
		if (configId >= InventoryDefine.DiceGameBadgeItemRange[0] && configId <= InventoryDefine.DiceGameBadgeItemRange[1])
		{
			return InventoryDefine.EItemDataType.DiceGameBadgeItem;
		}
		return InventoryDefine.EItemDataType.CommonItem;
	}

	public Nullable GetItemConfig(int itemConfigId)
	{
		return ConfigItemInfoById.GetConfig(itemConfigId, true);
	}

	public Nullable GetPreviewItemConfig(int itemConfigId)
	{
		return ConfigPreviewItemById.GetConfig(itemConfigId, true);
	}

	public Nullable GetWeaponItemConfig(int configId)
	{
		return ConfigWeaponConfByItemId.GetConfig(configId, true);
	}

	public Nullable GetPhantomItemConfig(int configId)
	{
		return ConfigPhantomItemByItemId.GetConfig(configId, true);
	}

	public Nullable GetPhantomCustomizeItemConfig(int configId)
	{
		return ConfigPhantomCustomizeItemByItemId.GetConfig(configId, true);
	}

	public IReadOnlyList<PhantomItem>? GetPhantomItemConfigListByMonsterId(int monsterId)
	{
		IReadOnlyList<PhantomItem> configList = ConfigPhantomItemByMonsterId.GetConfigList(monsterId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)8, "表格查询不到配置ID", new ReadOnlySpan<(string, object)>(("MonsterId", (object)monsterId)));
		}
		return configList;
	}

	public Nullable GetCardItemConfig(int configId)
	{
		return ConfigBackgroundCardById.GetConfig(configId, true);
	}

	public IReadOnlyList<int>? GetErrorPhantomSpecialIdList()
	{
		return ConfigCommonParamById.GetIntArrayConfig("SpecialPhantomCustomizeItem");
	}

	public IReadOnlyList<PackageCapacity>? GetAllPackageConfig()
	{
		return ConfigPackageCapacityAll.GetConfigList(true);
	}

	public Nullable GetPackageConfig(int packageConfigId)
	{
		return ConfigPackageCapacityByPackageId.GetConfig(packageConfigId, true);
	}

	public Nullable GetItemTypeConfig(int itemType)
	{
		return ConfigTypeInfoById.GetConfig(itemType, true);
	}

	public Nullable GetItemShowTypeConfig(int showItemType)
	{
		return ConfigItemShowTypeById.GetConfig(showItemType, true);
	}

	public Nullable GetPlayerTitleItemConfig(int configId)
	{
		return ConfigPlayerTitleById.GetConfig(configId, true);
	}

	public TItemQualityConfig? GetItemQualityByItemIdAndQuality(int? configId, int qualityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!configId.HasValue)
		{
			Nullable itemQualityConfig = Instance.GetItemQualityConfig(qualityId);
			if (!itemQualityConfig.HasValue)
			{
				return null;
			}
			return itemQualityConfig.GetValueOrDefault();
		}
		switch (GetItemDataTypeByConfigId(configId.Value))
		{
		case InventoryDefine.EItemDataType.HonamiStoryItem:
		{
			Nullable honamiStoryQuality = HonamiStoryConfig.Instance.GetHonamiStoryQuality(qualityId);
			if (!honamiStoryQuality.HasValue)
			{
				return null;
			}
			return honamiStoryQuality.GetValueOrDefault();
		}
		case InventoryDefine.EItemDataType.DangoAbyssItem:
		{
			Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(qualityId);
			if (!abyssQualityById.HasValue)
			{
				return null;
			}
			return abyssQualityById.GetValueOrDefault();
		}
		default:
		{
			Nullable itemQualityConfig = Instance.GetItemQualityConfig(qualityId);
			if (!itemQualityConfig.HasValue)
			{
				return null;
			}
			return itemQualityConfig.GetValueOrDefault();
		}
		}
	}

	public TItemQualityConfig? GetItemQualityByConfig(ItemConfig config)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int qualityId = config.QualityId;
		InventoryDefine.EItemType? itemType = config.ItemType;
		if (itemType == InventoryDefine.EItemType.HonamiStoryItem)
		{
			Nullable honamiStoryQuality = HonamiStoryConfig.Instance.GetHonamiStoryQuality(qualityId);
			if (!honamiStoryQuality.HasValue)
			{
				return null;
			}
			return honamiStoryQuality.GetValueOrDefault();
		}
		if (itemType == InventoryDefine.EItemType.AbyssItem)
		{
			Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(qualityId);
			if (!abyssQualityById.HasValue)
			{
				return null;
			}
			return abyssQualityById.GetValueOrDefault();
		}
		Nullable itemQualityConfig = Instance.GetItemQualityConfig(qualityId);
		if (!itemQualityConfig.HasValue)
		{
			return null;
		}
		return itemQualityConfig.GetValueOrDefault();
	}

	public int GetPhantomFusionThreshold()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomFusionThreshold") ?? 1000;
	}

	public int GetPhantomDiscardThreshold()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomDiscardThreshold") ?? 2500;
	}

	protected override bool OnClear()
	{
		CommonItemConfigMap.Clear();
		WeaponItemConfigMap.Clear();
		PhantomItemConfigMap.Clear();
		Lru.Clear();
		return true;
	}

	public static InventoryConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InventoryConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InventoryConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
