using CSharpScript.Game.Module.RoleUi.RoleDevelop;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class CharacterMediumItemGrid : MediumItemGridBase
{
	public required int SkinId;

	public int? ElementId;

	public bool? IsTrialRoleVisible;

	public int? Level;

	public bool? IsLevelTextUseChangeColor;

	public int? Index;

	public bool? IsInTeam;

	public bool? HighlightIndex;

	public bool? IsRecommendVisible;

	public bool? IsDisable;

	public bool? IsNewVisible;

	public MediumItemGridCostComponentData? ShowCostData;

	public bool? IsShowLock;

	public bool? IsShowWeeklyRogueTag;

	public HaveAreaInfo? HalfAreaInfo;

	public bool? IsUnRecommendVisible;

	public bool? FrameEffect;

	public IMediumLevelAndStar? LvAndStar;

	public ERoleDevelopHotRoleTag? RoleDevTag;

	public bool? IsRecommendBottomVisible;

	public bool? IsTrialBottomVisible;

	public bool? IsRoleDevelopTagMark;

	public int? AddLevel;

	public int? SkillBranchIndex;

	public bool? IsShowArchive;

	public bool UseRoleItemAddtion;

	public override EMediumItemGridType Type => EMediumItemGridType.Character;
}
