namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class PhantomMediumItemGrid : MediumItemGridBase
{
	public bool? IsRedDotVisible;

	public string? QualityIconResourceId;

	public int? Level;

	public bool? IsLevelTextUseChangeColor;

	public int? MonsterId;

	public int? StarLevel;

	public bool? IsMainVisionVisible;

	public RoleHeadInfo? RoleHeadInfo;

	public int[]? VisionSlotStateList;

	public bool? IsNewVisible;

	public bool? IsLockVisible;

	public bool? IsDeprecate;

	public bool? IsPhantomLock;

	public DevelopRewardInfo? DevelopRewardInfo;

	public int? FetterGroupId;

	public VisionRoleHeadInfo? VisionRoleHeadInfo;

	public EMediumItemGridPhantomSpecialSkill? SpecialSkill;

	public int? SortNum;

	public bool? IsDisable;

	public MediumWarningPanelInfo? WarningPanelInfo;

	public PhantomStackDisplay? StackDisplayInfo;

	public int? RoleTowerEnemyLevel;

	public int? RoleTowerElementId;

	public override EMediumItemGridType Type => EMediumItemGridType.Phantom;
}
