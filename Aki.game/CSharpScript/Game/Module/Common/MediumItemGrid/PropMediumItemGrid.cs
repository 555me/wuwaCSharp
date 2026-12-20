namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class PropMediumItemGrid : MediumItemGridBase
{
	public bool? IsIconHide;

	public bool? IsRedDotVisible;

	public bool? IsNewVisible;

	public bool? IsNewOverRedDot;

	public EMediumItemGridBuffType? BuffIconType;

	public bool? IsLockVisible;

	public bool? IsDeprecate;

	public int? Level;

	public bool? IsLevelInfinite;

	public bool? IsLevelTextUseChangeColor;

	public int? StarLevel;

	public float? CoolDown;

	public float? TotalCoolDown;

	public bool? IsProhibit;

	public bool? IsProhibitB;

	public bool? IsBanVisible;

	public LongPressButton? ReduceButtonInfo;

	public bool? IsGreenSelected;

	public bool? IsWarning;

	public bool? IsCheckTick;

	public bool? IsTimeFlagVisible;

	public long EndTime;

	public bool? IsReceivedFlagVisible;

	public RoleHeadInfo? RoleHeadInfo;

	public int? SortIndex;

	public bool? IsDisable;

	public bool? IsMainVisionVisible;

	public int[]? VisionSlotStateList;

	public int? VisionFetterGroupId;

	public VisionRoleHeadInfo? VisionRoleHeadInfo;

	public MediumItemGridComposeTag? ComposeIconTag;

	public bool? ChangeAble;

	public DangoRoleHeadInfo? DangoRoleHeadInfo;

	public bool? IsRogueFinish;

	public IMediumItemPrice? ItemPrice;

	public bool? IsUpGrade;

	public string[]? TagPathList;

	public string? RightTopValue;

	public bool? IsBranchUpgrade;

	public string? SubIconPath;

	public bool? IsRecommendVisible;

	public int? RoundCount;

	public MediumWarningPanelInfo? WarningPanelInfo;

	public PhantomStackDisplay? StackDisplayInfo;

	public override EMediumItemGridType Type => EMediumItemGridType.Prop;
}
