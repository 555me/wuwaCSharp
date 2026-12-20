using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;

public class PayShopDefine : IStaticVariableResetter
{
	public enum EPayShopUpdateType
	{
		None,
		Daily,
		Weekly,
		Monthly,
		Forever
	}

	public enum EPayShopItemType
	{
		Normal,
		Direct
	}

	public enum EPayShopCantBuyReason
	{
		None,
		NotInSellTime,
		Other
	}

	public enum EPayShopTabType
	{
		None = -1,
		Default = 0,
		Recommend = 1,
		GiftBag = 3,
		ExchangeEntry = 4,
		SkinShop = 6,
		Recharge = 100,
		Roguelike = 201,
		ActivityShop = 5,
		MoonChasing = 205,
		FishingShopOne = 208,
		FishingLimitTimeReward = 209,
		FishingShopTwo = 210,
		FishingShopThree = 211,
		FishingShopFour = 212,
		BabelTowerShop = 213,
		CumulativeShop = 215,
		InfrFireShop = 219,
		FurnitureShop = 220,
		CumulativeShop3Dot3 = 221,
		SheriffShop = 225,
		NewPlayerShop = 7
	}

	public enum EShopTabViewType
	{
		Recommend = 1,
		GiftBag = 3,
		ExchangeEntry = 4,
		Recharge = 5,
		ActivityShop = 6,
		Roguelike = 7,
		MoonChasing = 8,
		SkinShop = 9,
		NewPlayerShop = 10
	}

	public enum ERecommendTabType
	{
		MonthCard = 2,
		RoleSkinRecommendView,
		WeekCard,
		MotorSkin,
		MechaSkin
	}

	public enum ESkinTabType
	{
		RoleSkinTabView = 1,
		FlySkinTabView,
		MotorSkinTabView,
		RoleOrnamentTabView,
		MechaSkinTabView
	}

	public enum EPayShopTagType
	{
		Preferential = 1,
		WellWorth,
		Recommend,
		Free,
		Regress,
		Carnival,
		RechargeDouble,
		RechargeGiven,
		SoldOut,
		Lock,
		Discount,
		TotalTopUp
	}

	public enum EGiftPackCheckGoodsMethod
	{
		Default,
		NormalGift
	}

	public const int DISCOUNT_PERCENT = 100;

	public const int MS_PER_SECOND = 1000;

	public const int MONTH_CARD_SHOP_ID = 42;

	public const int BATTLE_PASS_PRIMARY_ID = 43;

	public const int BATTLE_PASS_HIGH_ID = 44;

	public const int BATTLE_PASS_PRIMARY_TO_HIGH_ID = 45;

	public const int MONTH_CARD_CONFIG_ID = 1;

	public const int MONTH_CARD_HELP_ID = 9;

	public const int LORD_GYM_TAB_INDEX = 2;

	public const int NEW_LORD_GYM_TAB_INDEX = 3;

	public const int NEW_LORD_GYM_FIRST_TAB_INDEX = 2;

	public const int LORD_GYM_THIRD_TAB_INDEX = 4;

	public const int LORD_GYM_THIRD5_TAB_INDEX = 5;

	public const int LORD_GYM_CURRENCY_ID = 34;

	public const int LORD_GYM_FIRST_CURRENCY_ID = 11;

	public const int LORD_GYM_THIRD_CURRENCY_ID = 63;

	public const int LORD_GYM_THIRD5_CURRENCY_ID = 82;

	public const int CARNIVAL_TABID = 5;

	public const int LEVELUP_BACKPACK_TABID = 2;

	public const int GOLD_QUALITY = 5;

	public static readonly IReadOnlySet<InventoryDefine.EItemDataType> PayShopNeedCheckBtnItemTypeSet;

	public static readonly IReadOnlySet<EPayShopTabType> PayShopNeedOrnamentRoleIconShopSet;

	public static readonly IReadOnlyDictionary<EPayShopUpdateType, string> payShopUpdateTypeTextId;

	public static readonly IReadOnlySet<EPayShopTabType> PayShopCumulativeTabTypeSet;

	public static readonly IReadOnlySet<EPayShopTabType> payGiftRoutedShopSet;

	public static readonly IReadOnlyList<EShopTabViewType> payShopViewTabType;

	public static readonly IReadOnlyList<EShopTabViewType> iosLimitModePayShopViewType;

	private static IReadOnlyDictionary<ERecommendTabType, EUiTabViewName>? _recommendTabView;

	private static IReadOnlyDictionary<ESkinTabType, EUiTabViewName>? _skinTabView;

	private static IReadOnlyList<EPayShopTagType>? _payShopTagSortList;

	public static readonly IReadOnlyDictionary<EPayShopTagType, string> payShopTagTypeToResourceId;

	private static IReadOnlyDictionary<EPayShopTagType, Func<PayShopExtraTagItem>>? _payShopTagTypeToExtraConstructor;

	private static IReadOnlyList<int>? _giftBagShopSpecialTabList;

	public const int NEW_PLAYER_SHOP_WEEK_CARD_TAB_ID = 1;

	public static IReadOnlyDictionary<ERecommendTabType, EUiTabViewName> RecommendTabView => _recommendTabView;

	public static IReadOnlyDictionary<ESkinTabType, EUiTabViewName> SkinTabView => _skinTabView;

	public static IReadOnlyList<EPayShopTagType> payShopTagSortList => _payShopTagSortList;

	public static IReadOnlyDictionary<EPayShopTagType, Func<PayShopExtraTagItem>> payShopTagTypeToExtraConstructor => _payShopTagTypeToExtraConstructor;

	public static IReadOnlyList<int> GiftBagShopSpecialTabList => _giftBagShopSpecialTabList;

	static PayShopDefine()
	{
		PayShopNeedCheckBtnItemTypeSet = new HashSet<InventoryDefine.EItemDataType>
		{
			InventoryDefine.EItemDataType.OrnamentItem,
			InventoryDefine.EItemDataType.MotorDecorationItem
		};
		PayShopNeedOrnamentRoleIconShopSet = new HashSet<EPayShopTabType> { EPayShopTabType.SkinShop };
		payShopUpdateTypeTextId = new Dictionary<EPayShopUpdateType, string>
		{
			[EPayShopUpdateType.None] = "RemainNo",
			[EPayShopUpdateType.Daily] = "RemainNoInDay",
			[EPayShopUpdateType.Weekly] = "RemainNoInWeek",
			[EPayShopUpdateType.Monthly] = "RemainNoInMonth",
			[EPayShopUpdateType.Forever] = "RemainNo"
		};
		PayShopCumulativeTabTypeSet = new HashSet<EPayShopTabType>
		{
			EPayShopTabType.CumulativeShop,
			EPayShopTabType.CumulativeShop3Dot3
		};
		payGiftRoutedShopSet = new HashSet<EPayShopTabType>
		{
			EPayShopTabType.GiftBag,
			EPayShopTabType.NewPlayerShop
		};
		payShopViewTabType = new List<EShopTabViewType>
		{
			EShopTabViewType.Recommend,
			EShopTabViewType.GiftBag,
			EShopTabViewType.ExchangeEntry,
			EShopTabViewType.Recharge,
			EShopTabViewType.SkinShop,
			EShopTabViewType.ActivityShop,
			EShopTabViewType.NewPlayerShop
		};
		iosLimitModePayShopViewType = new List<EShopTabViewType> { EShopTabViewType.Recharge };
		payShopTagTypeToResourceId = new Dictionary<EPayShopTagType, string>
		{
			[EPayShopTagType.Preferential] = "ShopLabelRes_1",
			[EPayShopTagType.WellWorth] = "ShopLabelRes_1",
			[EPayShopTagType.Recommend] = "ShopLabelRes_1",
			[EPayShopTagType.Free] = "ShopLabelRes_1",
			[EPayShopTagType.Regress] = "ShopLabelRes_5",
			[EPayShopTagType.Carnival] = "ShopLabelRes_6",
			[EPayShopTagType.RechargeDouble] = "RechargeItemDefaultTag",
			[EPayShopTagType.RechargeGiven] = "RechargeItemSpecialTag",
			[EPayShopTagType.SoldOut] = "ShopItemSoldOutPanel",
			[EPayShopTagType.Lock] = "ShopItemLockPanel",
			[EPayShopTagType.Discount] = "ShopItemDiscountLabel",
			[EPayShopTagType.TotalTopUp] = "UiItem_CumulativeRechargeScoreTag"
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_payShopTagSortList = new List<EPayShopTagType> { EPayShopTagType.TotalTopUp };
		_giftBagShopSpecialTabList = new List<int> { 5, 2 };
		_skinTabView = new Dictionary<ESkinTabType, EUiTabViewName>
		{
			[ESkinTabType.RoleSkinTabView] = EUiTabViewName.RoleShopSkinTabView,
			[ESkinTabType.FlySkinTabView] = EUiTabViewName.ShopFlySkinTabView,
			[ESkinTabType.MotorSkinTabView] = EUiTabViewName.MotorSkinTabView,
			[ESkinTabType.RoleOrnamentTabView] = EUiTabViewName.RoleShopOrnamentTabView,
			[ESkinTabType.MechaSkinTabView] = EUiTabViewName.MechaSkinTabView
		};
		_recommendTabView = new Dictionary<ERecommendTabType, EUiTabViewName>
		{
			[ERecommendTabType.MonthCard] = EUiTabViewName.MonthCardView,
			[ERecommendTabType.RoleSkinRecommendView] = EUiTabViewName.RoleSkinRecommendView,
			[ERecommendTabType.WeekCard] = EUiTabViewName.WeekCardView,
			[ERecommendTabType.MotorSkin] = EUiTabViewName.MotorSkinRecommendView,
			[ERecommendTabType.MechaSkin] = EUiTabViewName.MechaSkinRecommendView
		};
		_payShopTagTypeToExtraConstructor = new Dictionary<EPayShopTagType, Func<PayShopExtraTagItem>> { [EPayShopTagType.TotalTopUp] = () => new TotalTopUpPayShopTagItem() };
	}

	public static void ResetStaticDefaultValue()
	{
		_payShopTagSortList = null;
		_giftBagShopSpecialTabList = null;
		_skinTabView = null;
		_recommendTabView = null;
		_payShopTagTypeToExtraConstructor = null;
	}
}
