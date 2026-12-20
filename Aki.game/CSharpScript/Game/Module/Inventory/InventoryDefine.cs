using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using FilterDefine;

namespace CSharpScript.Game.Module.Inventory;

public class InventoryDefine
{
	public enum EItemMainTypeId
	{
		Virtual,
		Common,
		Weapon,
		Phantom,
		Collection,
		Material,
		Mission,
		Special,
		Card,
		DangoPluginItem,
		PinballWeapon
	}

	public enum EItemType
	{
		Virtual = 0,
		Common = 1,
		Weapon = 2,
		WeaponMaterial = 4,
		Task = 7,
		Phantom = 9,
		Gift = 11,
		SpecialItem = 13,
		Card = 14,
		RogueCurrency = 15,
		WeaponSkin = 18,
		RoleSkin = 19,
		RecallActivityScore = 20,
		PlayerHead = 21,
		PlayerTitle = 22,
		FlySkin = 24,
		HonamiStoryItem = 28,
		HonamiStoryWeapon = 29,
		MotorSticker = 30,
		MotorDecoration = 31,
		MotorFrame = 32,
		MotorSkin = 33,
		Ornament = 35,
		PinballWeapon = 36,
		PinballRole = 37,
		DangoBrawlRole = 43,
		CookMenu = 60000,
		CookFood = 60001,
		ForgingFormula = 60002,
		ComposeFormula = 60003,
		Phonograph = 60004,
		ShipTowerBuff = 60005,
		AbyssItem = 60006,
		BirthdayItem = 60007,
		PayShopCoupon = 60008,
		PhantomArenaCard = 60009,
		PhantomArenaBadge = 60010,
		CalabashSkin = 60015,
		InfrastructureItem = 60016,
		PhoneChatDialog = 60017,
		PhoneChatBackGround = 60018,
		Furniture = 60019,
		PhoneChatTheme = 60020,
		PhoneChatCharm = 60021,
		MechaModel = 60022,
		MechaPart = 60023,
		MechaDyeColor = 60024,
		MechaChroma = 60025,
		DiceGameDice = 60026,
		DiceGameBadge = 60027,
		DiceGameCoreBadge = 60028
	}

	public enum EItemInfoDisplayType
	{
		StackCount,
		Level
	}

	public enum EItemDataFunctionType
	{
		Lock,
		Deprecate
	}

	public enum EItemDataType
	{
		CommonItem,
		RoleItem,
		WeaponItem,
		PhantomItem,
		PhantomCustomize,
		VirtualItem,
		CardItem,
		PreviewItem,
		RogueCurrency,
		RogueResCurrency,
		WeaponSkinItem,
		RoleSkinItem,
		PlayerHeadItem,
		DangoAbyssItem,
		FlySkinItem,
		PhantomArenaCard,
		PhantomArenaBadge,
		HonamiStoryItem,
		CalabashSkinItem,
		HonamiStoryWeapon,
		InfrastructureItem,
		MotorStickerItem,
		PhoneChatDialog,
		PhoneChatBackGround,
		PhoneChatTheme,
		PhoneChatCharm,
		FurnitureItem,
		MotorFrameItem,
		MotorDecorationItem,
		MotorSkinItem,
		OrnamentItem,
		PinballRoleItem,
		PinballWeaponItem,
		RoverRogueCurrency,
		DangoBrawlRoleItem,
		MechaModelItem,
		MechaPartItem,
		MechaDyeColorItem,
		MechaChromaItem,
		DiceGameDiceItem,
		DiceGameBadgeItem,
		DiceGameCoreBadgeItem
	}

	public interface IItemViewDataInfo
	{
		int ConfigId { get; set; }

		int Count { get; set; }

		int StackId { get; set; }

		int QualityId { get; set; }

		bool IsLock { get; set; }

		bool IsDeprecate { get; set; }

		bool IsNewItem { get; set; }

		EItemDataType ItemDataType { get; set; }

		ItemDataBase ItemDataBase { get; set; }

		bool HasRedDot { get; set; }

		ItemViewDefine.EItemOperationMode ItemOperationMode { get; set; }

		bool IsSelectOn { get; set; }

		int SelectOnNum { get; set; }
	}

	public class ItemViewDataInfo(int configId, int count, int stackId, int qualityId, bool isLock, bool isDeprecate, bool isNewItem, EItemDataType itemDataType, ItemDataBase itemDataBase, bool hasRedDot, ItemViewDefine.EItemOperationMode itemOperationMode, bool isSelectOn, int selectOnNum) : IItemViewDataInfo
	{
		public int ConfigId { get; set; } = configId;

		public int Count { get; set; } = count;

		public int StackId { get; set; } = stackId;

		public int QualityId { get; set; } = qualityId;

		public bool IsLock { get; set; } = isLock;

		public bool IsDeprecate { get; set; } = isDeprecate;

		public bool IsNewItem { get; set; } = isNewItem;

		public EItemDataType ItemDataType { get; set; } = itemDataType;

		public ItemDataBase ItemDataBase { get; set; } = itemDataBase;

		public bool HasRedDot { get; set; } = hasRedDot;

		public ItemViewDefine.EItemOperationMode ItemOperationMode { get; set; } = itemOperationMode;

		public bool IsSelectOn { get; set; } = isSelectOn;

		public int SelectOnNum { get; set; } = selectOnNum;
	}

	public interface IPublicItemConfig
	{
		int TypeDescription { get; set; }

		int AttributesDescription { get; set; }

		int BgDescription { get; set; }

		string Icon { get; set; }

		int QualityId { get; set; }

		int MaxCapcity { get; set; }

		int[] ItemAccess { get; set; }

		string Mesh { get; set; }
	}

	public interface IGetItemData
	{
		int ItemId { get; set; }

		int IncId { get; set; }
	}

	public class GetItemData(int itemId, int incId) : IGetItemData
	{
		public int ItemId { get; set; } = itemId;

		public int IncId { get; set; } = incId;
	}

	public enum EUseType
	{
		OpenGiftPack = 2,
		AddTeamExpAuto = 3,
		OpenGiftPackAuto = 4,
		AddRoleAuto = 5,
		CostItem = 6,
		AddVisionSkillAuto = 8,
		AddEnergy = 9,
		AddPropRewardAuto = 10,
		AddRoleFavorAuto = 11,
		ForInfoDisplay = 12
	}

	public enum EShowType
	{
		Exp = 1,
		NormalCoin = 2,
		SeniorCoin = 3,
		SuperCoin = 4,
		Power = 5,
		CultivateMaterial = 6,
		RoleBreachMaterial = 7,
		SkillUpgradeMaterial = 8,
		Material = 9,
		Consumable = 10,
		RoleExpMaterial = 11,
		WeaponExpMaterial = 12,
		WeaponBreachMaterial = 13,
		ResonanceAmplificationMaterial = 14,
		ExchangeCoin = 15,
		PropBag = 16,
		TuningProve = 17,
		TuningExchangeCoin = 18,
		MonthlyTicket = 19,
		Supply = 20,
		TaskItem = 21,
		PhantomExpMaterial = 22,
		CookFinishedProduct = 23,
		CookMenu = 24,
		MachiningProduct = 25,
		CookMaterial = 26,
		Favorability = 27,
		PowerPrestige = 28,
		Fragment = 29,
		RoleCallback = 30,
		CookSell = 31,
		ChangeStar = 32,
		LevelItem = 33,
		ForgingMenu = 34,
		ComposeMenu = 35,
		ComposeProduct = 36,
		ComposeStructure = 37,
		ComposeStructureProduct = 38,
		RandomPhantomItem = 41,
		Modifier = 54,
		ModifierSub = 58,
		ResonantSelectItem = 62
	}

	public enum ERedDotDisableRule
	{
		None,
		AfterSelect,
		AfterUse,
		ServerFirstSelect
	}

	public enum EQuality
	{
		White = 1,
		Green,
		Blue,
		Purple,
		Orange
	}

	public enum EItemDataFunctionValue
	{
		Default,
		Lock,
		Deprecate
	}

	public interface IManageConfigTypeItemData
	{
		PhantomSettingType Type { get; set; }

		string Name { get; set; }
	}

	public class ManageConfigTypeItemData : IManageConfigTypeItemData
	{
		public PhantomSettingType Type
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public string Name { get; set; }

		public ManageConfigTypeItemData()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			Type = (PhantomSettingType)1;
			Name = "";
			base._002Ector();
		}
	}

	public enum ESettingGridType
	{
		Small = 1,
		Big
	}

	public interface IManageConfigTitleItemData
	{
		int FilterId { get; set; }

		int FilterRuleId { get; set; }
	}

	public class ManageConfigTitleItemData : IManageConfigTitleItemData
	{
		public int FilterId { get; set; }

		public int FilterRuleId { get; set; }
	}

	public interface IManageConfigSettingGridData
	{
		bool IsFirst { get; set; }

		bool IsEmpty { get; set; }

		bool IsAdd { get; set; }

		bool IsSelect { get; set; }

		bool IsEditing { get; set; }

		int RuleId { get; set; }

		int Value { get; set; }
	}

	public class ManageConfigSettingGridData : IManageConfigSettingGridData
	{
		public bool IsFirst { get; set; }

		public bool IsEmpty { get; set; }

		public bool IsAdd { get; set; }

		public bool IsSelect { get; set; }

		public bool IsEditing { get; set; }

		public int RuleId { get; set; }

		public int Value { get; set; }
	}

	public interface ISelectViewData
	{
		string GridType { get; set; }

		int FilterId { get; set; }

		int[] RuleIdList { get; set; }

		Dictionary<int, int[]> ValueMap { get; set; }

		Action<Dictionary<int, int[]>> CallbackConfirm { get; set; }
	}

	public class SelectViewData : ISelectViewData
	{
		public string GridType { get; set; } = "";

		public int FilterId { get; set; }

		public int[] RuleIdList { get; set; } = Array.Empty<int>();

		public Dictionary<int, int[]> ValueMap { get; set; } = new Dictionary<int, int[]>();

		public Action<Dictionary<int, int[]>> CallbackConfirm { get; set; }
	}

	public interface ISelectGroupData
	{
		int FilterId { get; set; }

		int FilterRuleId { get; set; }

		bool HasSelectAll { get; set; }

		bool NeedChangeColor { get; set; }

		int[] ValueList { get; set; }
	}

	public class SelectGroupData : ISelectGroupData
	{
		public int FilterId { get; set; }

		public int FilterRuleId { get; set; }

		public bool HasSelectAll { get; set; }

		public bool NeedChangeColor { get; set; }

		public int[] ValueList { get; set; } = Array.Empty<int>();
	}

	public interface ISelectItemData
	{
		bool IsShowIcon { get; set; }

		bool NeedChangeColor { get; set; }

		int FilterId { get; set; }

		int FilterRuleId { get; set; }

		int Value { get; set; }

		string? IconPath { get; set; }

		string? Name { get; set; }
	}

	public class SelectItemData : ISelectItemData
	{
		public bool IsShowIcon { get; set; }

		public bool NeedChangeColor { get; set; }

		public int FilterId { get; set; }

		public int FilterRuleId { get; set; }

		public int Value { get; set; }

		public string? IconPath { get; set; }

		public string? Name { get; set; }
	}

	public const int CONFIG_ID = 1;

	public const int LEVEL = 2;

	public const int QUALITY_ID = 3;

	public const int COUNT = 4;

	public const int SORT_INDEX = 5;

	public const int UNIQUE_ID = 6;

	public const int COMMON_COIN = 2;

	public const int ADVANCED_COIN = 3;

	public const int WAVEPLATE_COIN = 5;

	public const int WAVEPLATE_CRYSTAL_COIN = 6;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<FilterDefine.EFilterType, ESettingGridType> recFilterRuleToGirdType = new Dictionary<FilterDefine.EFilterType, ESettingGridType>
	{
		{
			FilterDefine.EFilterType.VisionDestroyQuality,
			ESettingGridType.Small
		},
		{
			FilterDefine.EFilterType.PhantomManageCost,
			ESettingGridType.Small
		},
		{
			FilterDefine.EFilterType.VisionDestroyFetterGroup,
			ESettingGridType.Big
		},
		{
			FilterDefine.EFilterType.PhantomManageFirstMainProp,
			ESettingGridType.Big
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly int[] weaponIdRange = new int[2] { 20000000, 29999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] phantomIdRange = new int[2] { 60000000, 60999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] phantomSpecificIdRange = new int[2] { 69000000, 69999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] roleIdRange = new int[2] { 1000, 2999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] virtualIdRange = new int[2] { 1, 999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] cardIdRange = new int[2] { 80060000, 80069999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] previewItemIdRange = new int[2] { 30000, 39999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] rogueCurrencyIdRange = new int[2] { 80100000, 80100099 };

	[StaticVariableRuleIgnore]
	public static readonly int[] rogueResCurrencyIdRange = new int[2] { 80100100, 80109999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] weaponSkinIdRange = new int[2] { 80080000, 80089999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhoneChatDialogItemRange = new int[2] { 80810000, 80819999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhoneChatBackGroundItemRange = new int[2] { 80820000, 80829999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhoneChatThemeItemRange = new int[2] { 80891001, 80891999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhoneChatCharmItemRange = new int[2] { 80892001, 80892999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] roleSkinIdRange = new int[2] { 81000000, 81999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] playerHeadRange = new int[2] { 82000000, 82999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] playerTitleRange = new int[2] { 82000000, 82999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] DangoAbyssItemRange = new int[2] { 83000000, 83999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] flySkinIdRange = new int[2] { 84000000, 84999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] calabashSkinIdRange = new int[2] { 86000000, 86099999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] InfrastructureItemRange = new int[2] { 86100000, 86199999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhantomArenaCardItemRange = new int[2] { 700000, 750000 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PhantomArenaBadgeItemRange = new int[2] { 75001, 80000 };

	[StaticVariableRuleIgnore]
	public static readonly int[] HonamiStoryItemRange = new int[2] { 87000000, 87999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] HonamiStoryWeaponRange = new int[2] { 88000000, 88999999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MotorFrameItemRange = new int[2] { 89400000, 89499999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MotorStickerItemRange = new int[2] { 89100000, 89199999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MotorDecorationItemRange = new int[2] { 89300000, 89399999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MotorSkinItemRange = new int[2] { 89200000, 89299999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] FurnitureItemRange = new int[2] { 80830001, 80839999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] OrnamentItemRange = new int[2] { 80870001, 80879999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PinballRoleItemRange = new int[2] { 80850001, 80859999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] PinballWeaponItemRange = new int[2] { 80860001, 80869999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] roverRogueCurrencyIdRange = new int[2] { 89000000, 89000099 };

	[StaticVariableRuleIgnore]
	public static readonly int[] dangoBrawlRoleIdRange = new int[2] { 80700016, 80700040 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MechaModelItemRange = new int[2] { 90700000, 90709999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MechaPartItemRange = new int[2] { 90710000, 90719999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MechaDyeColorItemRange = new int[2] { 90720000, 90729999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] MechaChromaItemRange = new int[2] { 90730000, 90739999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] DiceGameDiceItemRange = new int[2] { 80893001, 80893999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] DiceGameCoreBadgeItemRange = new int[2] { 80894001, 80894999 };

	[StaticVariableRuleIgnore]
	public static readonly int[] DiceGameBadgeItemRange = new int[2] { 80895001, 80895999 };

	public const int MANAGE_CONFIG_FUNCTION_ID = 10096;

	public const int MANAGE_CONFIG_HELP_ID = 356;

	public const string EMPTY_CONFIG_TEXT_ID = "PhantomProject_EmptyProject";

	public const string EMPTY_RULE_TEXT_ID = "PhantomProject_EmptyChose";

	public const string EMPTY_CHECK_TEXT_ID = "PhantomProject_Tips02";

	public const int MANAGE_CONFIG_MAX_COUNT = 10;
}
