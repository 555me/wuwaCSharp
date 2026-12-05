using System;
using System.Collections.Generic;

public class GameSettingsDeviceRenderDefine : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListPc;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListIos;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListAndroid;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListAndroidForRedMagicLow;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListAndroidForRedMagicHigh;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListAndroidForRedMagic;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListOpenHarmony;

	[StaticVariableRuleIgnore]
	public static int[]? FrameRateListXSX;

	public const string PERFORMENCELIMIT_SEQ_TAIL = "_Seq";

	private static Dictionary<string, IPerformanceLimitConfig>? performanceLimitConfigs;

	public const int HD_SCREEN_WIDTH = 2000;

	public const int HD_SCREEN_HEIGHT = 1100;

	[StaticVariableRuleIgnore]
	public static int[]? MaxRoleShadowNumWithGameGraphQualityPc;

	[StaticVariableRuleIgnore]
	public static int[]? MaxRoleShadowNumWithGameGraphQualityMobile;

	[StaticVariableRuleIgnore]
	public static int[]? MaxRoleShadowDistanceWithGameGraphQualityPc;

	[StaticVariableRuleIgnore]
	public static int[]? MaxRoleShadowDistanceWithGameGraphQualityMobile;

	[StaticVariableRuleIgnore]
	public static int[]? MaxDecalShadowDistanceWithGameGraphQualityPc;

	[StaticVariableRuleIgnore]
	public static int[]? MaxDecalShadowDistanceWithGameGraphQualityMobile;

	[StaticVariableRuleIgnore]
	public static int[]? MainPlayerRealShadow;

	public const int WHOLE_SHADOW_CACHE_DELAY_TIME = 1000;

	public static Dictionary<string, IPerformanceLimitConfig> PerformanceLimitConfigs => performanceLimitConfigs;

	static GameSettingsDeviceRenderDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FrameRateListPc = new int[4] { 30, 45, 60, 120 };
		FrameRateListIos = new int[3] { 30, 60, 120 };
		FrameRateListAndroid = new int[4] { 24, 30, 45, 60 };
		FrameRateListAndroidForRedMagicLow = new int[3] { 30, 60, 90 };
		FrameRateListAndroidForRedMagicHigh = new int[3] { 30, 60, 120 };
		FrameRateListAndroidForRedMagic = FrameRateListAndroidForRedMagicHigh;
		FrameRateListOpenHarmony = new int[4] { 24, 30, 45, 60 };
		FrameRateListXSX = new int[1] { 60 };
		MaxRoleShadowNumWithGameGraphQualityPc = new int[6] { 0, 0, 10, 15, 15, 15 };
		MaxRoleShadowNumWithGameGraphQualityMobile = new int[6] { 0, 0, 3, 6, 6, 6 };
		MaxRoleShadowDistanceWithGameGraphQualityPc = new int[6] { 0, 0, 2500, 5000, 5000, 5000 };
		MaxRoleShadowDistanceWithGameGraphQualityMobile = new int[6] { 0, 0, 1500, 3000, 3000, 3000 };
		MaxDecalShadowDistanceWithGameGraphQualityPc = new int[6] { 2000, 2000, 4000, 6000, 6000, 6000 };
		MaxDecalShadowDistanceWithGameGraphQualityMobile = new int[6] { 1500, 1500, 2500, 3500, 3500, 3500 };
		MainPlayerRealShadow = new int[6] { 0, 1, 1, 1, 1, 1 };
		performanceLimitConfigs = new Dictionary<string, IPerformanceLimitConfig>
		{
			["RoleRootView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["RoleLevelUpView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["HandBookEntranceView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["AchievementMainView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["CommonActivityView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["VideoView"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["GachaScanView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["DrawMainView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["GachaResultView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["WorldMapView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["CalabashRootView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["BattlePassMainView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = false
			},
			["GachaMainView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["PayShopRootView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["AdventureGuideView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["TutorialView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["QuestView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["FriendView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["TimeOfDaySecondView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["EditFormationView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["InventoryView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["MailBoxView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["MenuView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["FunctionView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["DreamLinkMainView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["FishingQteView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["ShipTowerView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["MapRogueMainView_Seq"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			},
			["FunctionView_Special"] = new PerformanceLimitConfig
			{
				FrameLimit = false,
				CacheWorldFrame = true
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		FrameRateListPc = null;
		FrameRateListIos = null;
		FrameRateListAndroid = null;
		FrameRateListAndroidForRedMagicLow = null;
		FrameRateListAndroidForRedMagicHigh = null;
		FrameRateListAndroidForRedMagic = null;
		FrameRateListOpenHarmony = null;
		FrameRateListXSX = null;
		MaxRoleShadowNumWithGameGraphQualityPc = null;
		MaxRoleShadowNumWithGameGraphQualityMobile = null;
		MaxRoleShadowDistanceWithGameGraphQualityPc = null;
		MaxRoleShadowDistanceWithGameGraphQualityMobile = null;
		MaxDecalShadowDistanceWithGameGraphQualityPc = null;
		MaxDecalShadowDistanceWithGameGraphQualityMobile = null;
		MainPlayerRealShadow = null;
		performanceLimitConfigs = null;
	}
}
