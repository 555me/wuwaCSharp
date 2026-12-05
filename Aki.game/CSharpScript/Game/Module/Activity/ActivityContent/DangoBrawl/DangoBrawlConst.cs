using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlConst
{
	public const int DefaultGridWeight = 6;

	public const int DefaultGridHeight = 8;

	public const int GridSize = 136;

	public const int BenchRotateRowThreshold = 3;

	public const int UnvalidId = -1;

	public const int ReflectLogConfigId = -1001;

	public const int LifestealLogConfigId = -1002;

	[StaticVariableRuleIgnore]
	public static readonly int[] DangoBrawlRotateAngle = new int[4] { 0, -90, -180, -270 };

	public const float ShopTalkBubbleDurationMs = 5000f;

	public const float TipsHoverHideDelayMs = 50f;

	public const float HpAddTipsValTweenDuring = 0.35f;

	public const float CoinTweenDuring = 0.3f;

	public const float SellFlyDurationDrag = 0.5f;

	public const float SellFlyDurationButton = 1.3f;

	public const float ShopStateGiveCoinDuration = 1.3f;

	public const float CombineSubFlyDuration = 0.5f;

	public const float EventChooseFlyDuration = 0.5f;

	public const float ShopRefreshCd = 0.5f;

	public const float FxScalePerCell = 0.5f;

	public const float CombineGuideLineMinLength = 60f;

	public const float CombineGuideLineMaxLength = 136f;

	public const int ArchiveHelpId = 678;

	public const int GeneralHelpId = 652;

	public const int HandBookHelpId = 682;

	public const int DangoBrawlRoundMaxTime = 60;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<float> DangoBrawlPlayRateList = new float[3] { 1f, 1.5f, 2f };

	public const string BuffDetailFloorColor = "AAFF93";

	public const string DeBuffDetailFloorColor = "FF8888";

	public const string BuffDetailFloorOutlineColor = "1F313B";

	public const string DeBuffDetailFloorOutlineColor = "391A1A";

	public const float StepTime = 2f;

	public const int MinEventCount = 1;
}
