using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu;

public static class MenuDefine
{
	[StaticVariableRuleIgnore]
	public static readonly HashSet<EFunction> cloudGameImageShowSettingsSet = new HashSet<EFunction>
	{
		EFunction.MOTIONBLUR,
		EFunction.EnemyHitDisplayMode,
		EFunction.ShowDamage,
		EFunction.DynamicBones,
		EFunction.FlowAdaptation,
		EFunction.TeammateFx,
		EFunction.SkinDamageMode,
		EFunction.BasicGraphicSetting,
		EFunction.AutoExposure,
		EFunction.ImageDisplayMode,
		EFunction.Filter,
		EFunction.EyeProtection
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EFunction> noticeConfigSet = new HashSet<EFunction>
	{
		EFunction.IMAGEQUALITY,
		EFunction.MOBILERESOLUTION,
		EFunction.RESOLUTION,
		EFunction.HIGHESTFPS,
		EFunction.SHADOWQUALITY,
		EFunction.NIAGARAQUALITY,
		EFunction.IMAGEDETAIL,
		EFunction.SCENEAO,
		EFunction.ANTIALISING,
		EFunction.VOLUMEFOG,
		EFunction.VOLUMELIGHT,
		EFunction.MOTIONBLUR,
		EFunction.FSR,
		EFunction.HarmonySuperResolution,
		EFunction.METALFX,
		EFunction.BLOOM,
		EFunction.NPCDENSITY,
		EFunction.VegetationDensity,
		EFunction.NVIDIADLSS,
		EFunction.NVIDIADLSSQUALITY,
		EFunction.XESS2,
		EFunction.XESS2_QUALITY,
		EFunction.FSR3,
		EFunction.FSR3_QUALITY,
		EFunction.RayTracing,
		EFunction.RayTracedReflection,
		EFunction.RayTracedGI,
		EFunction.RayTracedShadow,
		EFunction.LOADINGRANGESCALELEVEL,
		EFunction.AnisoLevel
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EFunction> makeImageQualityCustomSet = new HashSet<EFunction>
	{
		EFunction.HIGHESTFPS,
		EFunction.SHADOWQUALITY,
		EFunction.NIAGARAQUALITY,
		EFunction.IMAGEDETAIL,
		EFunction.ANTIALISING,
		EFunction.SCENEAO,
		EFunction.VOLUMEFOG,
		EFunction.VOLUMELIGHT,
		EFunction.MOTIONBLUR,
		EFunction.PCVSYNC,
		EFunction.MOBILERESOLUTION,
		EFunction.NPCDENSITY,
		EFunction.VegetationDensity,
		EFunction.BLOOM,
		EFunction.FSR,
		EFunction.NVIDIADLSS,
		EFunction.NVIDIADLSSQUALITY,
		EFunction.XESS2,
		EFunction.XESS2_QUALITY,
		EFunction.FSR3,
		EFunction.FSR3_QUALITY,
		EFunction.PSSR,
		EFunction.LOADINGRANGESCALELEVEL
	};

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EFunction> mobileQualityUnRelativeSet = new HashSet<EFunction>
	{
		EFunction.FSR,
		EFunction.NVIDIADLSS,
		EFunction.NVIDIADLSSQUALITY,
		EFunction.XESS2,
		EFunction.XESS2_QUALITY,
		EFunction.FSR3,
		EFunction.FSR3_QUALITY
	};

	[StaticVariableRuleIgnore]
	public static readonly EFilterSettingValueIndex[] filterSettingParams = new EFilterSettingValueIndex[13]
	{
		EFilterSettingValueIndex.Horizontal,
		EFilterSettingValueIndex.Vertical,
		EFilterSettingValueIndex.Intensity,
		EFilterSettingValueIndex.SharpenIntensity,
		EFilterSettingValueIndex.Brightness,
		EFilterSettingValueIndex.Contrast,
		EFilterSettingValueIndex.ColorTemperature,
		EFilterSettingValueIndex.Saturation,
		EFilterSettingValueIndex.Bloom,
		EFilterSettingValueIndex.Gamma,
		EFilterSettingValueIndex.ShadowIntensity,
		EFilterSettingValueIndex.NoiseIntensity,
		EFilterSettingValueIndex.Halation
	};

	public const int DEFAULT_FILTER_SETTING_INTENSITY_VALUE = 1;

	public const double DEFAULT_FILTER_SETTING_VALUE = 0.5;

	public const int DEFAULT_FILTER_SENIOR_SETTING_VALUE = 0;

	public const string SEETING_LOAD_FLUID = "Text_SettingLoadFluid_text";

	public const string SEETING_LOAD_LAGGY = "Text_SettingLoadLaggy_text";

	public const string SEETING_LOAD_OVER = "Text_SettingLoadOver_text";

	public const string SEETING_LOAD_FLUID_COLOR = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarGreen.SP_BarGreen";

	public const string SEETING_LOAD_LAGGY_COLOR = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarOrange.SP_BarOrange";

	public const string SEETING_LOAD_OVER_COLOR = "/Game/Aki/UI/UIResources/UiSet/Atlas/SP_BarRed.SP_BarRed";

	[StaticVariableRuleIgnore]
	public static readonly int[] qualityLevelScores = new int[5] { 120, 135, 143, 150, 160 };

	[StaticVariableRuleIgnore]
	public static readonly int[] pcQualityLevelScores = new int[6] { 0, 25, 50, 70, 85, 100 };

	[StaticVariableRuleIgnore]
	public static readonly float[] pcQualityLevelWeights = new float[6] { 1.35f, 1.15f, 1f, 0.8f, 0.65f, 0.45f };

	[StaticVariableRuleIgnore]
	public static readonly float[] mobileResolutionScores = new float[4] { 0.49f, 0.64f, 0.7225f, 1f };

	[StaticVariableRuleIgnore]
	public static readonly int[] shadowQualityScores = new int[4] { 0, 6, 10, 12 };

	[StaticVariableRuleIgnore]
	public static readonly int[] niagaraQualityScores = new int[3] { 0, 4, 6 };

	[StaticVariableRuleIgnore]
	public static readonly int[] imageDetailScores = new int[4] { 0, 6, 12, 20 };

	[StaticVariableRuleIgnore]
	public static readonly int[] sceneAoScores = new int[4] { 0, 6, 8, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] antiAliasingScores = new int[2] { 0, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] volumeFogScores = new int[4] { 0, 3, 6, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] volumeLightScores = new int[2] { 0, 2 };

	[StaticVariableRuleIgnore]
	public static readonly int[] motionBlurScores = new int[2] { 0, 6 };

	[StaticVariableRuleIgnore]
	public static readonly int[] amdFsrScores = new int[2] { 0, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] harmonySuperResolutionScores = new int[2] { 0, 5 };

	[StaticVariableRuleIgnore]
	public static readonly int[] metalFxScores = new int[2] { 0, 3 };

	[StaticVariableRuleIgnore]
	public static readonly int[] bloomScores = new int[2] { 0, 3 };

	[StaticVariableRuleIgnore]
	public static readonly int[] npcDensityScores = new int[3] { 0, 3, 6 };

	[StaticVariableRuleIgnore]
	public static readonly int[] vegetationDensityScores = new int[4] { 0, 3, 6, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] superResolutionScores = new int[8] { -70, -55, -45, -35, -10, -7, -3, 0 };

	[StaticVariableRuleIgnore]
	public static readonly int[] nvidiaSuperResolutionScores = new int[7] { -70, -62, -57, -46, -27, 28, 0 };

	[StaticVariableRuleIgnore]
	public static readonly int[] rayTracingGIScores = new int[4] { 0, 8, 15, 15 };

	[StaticVariableRuleIgnore]
	public static readonly int[] rayTracingReflectionScores = new int[4] { 0, 7, 15, 25 };

	[StaticVariableRuleIgnore]
	public static readonly int[] rayTracedShadowScores = new int[4] { 0, 5, 5, 10 };

	[StaticVariableRuleIgnore]
	public static readonly int[] pcLoadingRangeScores = new int[3] { 0, 40, 80 };

	[StaticVariableRuleIgnore]
	public static readonly int[] mobileLoadingRangeScores = new int[3] { 0, 80, 160 };

	[StaticVariableRuleIgnore]
	public static readonly int[] anisotropyScores = new int[5] { 0, 1, 2, 4, 8 };

	public const string STOP_GUIDE_TAG = "MenuView";

	public const string CUSTOM_TEXT_ID = "MenuConfig_5_OptionsName_4";

	public const string TARGET_HIT_ITEM_FOR_FILTER = "TexFilter";

	public const string TARGET_HIT_ITEM_FOR_LEFT_ARROW = "TexArrowL";

	public const string TARGET_HIT_ITEM_FOR_RIGHT_ARROW = "TexArrowR";

	public const int FILTER_SETTING_HELP_ID = 323;

	public const string FILTER_SETTING_TITLE_TEXT_ID = "PrefabTextItem_3846974633_Text";

	public const int EYE_PROTECT_SETTING_HELP_ID = 390;

	public const string FILTER_SETTING_TITLE_ICON_RESOURCE_ID = "TexFilterIcon";

	public const string FILTER_SETTING_COORDINATE_TEXT_ID = "PrefabTextItem_2070808429_Text";

	public const int FILTER_SETTING_FILTER_TEXTURE_COUNT = 5;

	public const int FILTER_SETTING_DEFAULT_FILTER_ID = 1;

	public const string MENU_DETAIL_SPRITE_TEXT = "SP_BtnMenuDetailText";

	public const string MENU_DETAIL_SPRITE_LOCK = "SP_BtnMenuDetailLock";

	public const string MENU_DETAIL_SPRITE_POP = "SP_BtnMenuDetailPop";

	public const string DETAIL_SPRITE_VISIBLE_COLOR_SRGB = "FFF7B6FF";
}
