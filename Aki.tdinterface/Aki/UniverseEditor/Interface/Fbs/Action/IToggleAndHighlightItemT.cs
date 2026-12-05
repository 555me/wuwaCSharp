namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleAndHighlightItemT
{
	public EHighlightExploreSkillIconType Type { get; set; }

	public EHighlightType HighlightType { get; set; }

	public int ItemId { get; set; }

	public int SkillType { get; set; }

	public bool IsShowTips { get; set; }

	public bool IsSwitchBack { get; set; }

	public byte NullMask { get; set; }

	public IToggleAndHighlightItemT()
	{
		Type = EHighlightExploreSkillIconType.Show;
		HighlightType = EHighlightType.CommonWhite;
		ItemId = 0;
		SkillType = 0;
		IsShowTips = false;
		IsSwitchBack = false;
		NullMask = 0;
	}
}
