namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleHighlightExploreUiT
{
	public EHighlightExploreSkillIconType Type { get; set; }

	public EHighlightType HighlightType { get; set; }

	public byte NullMask { get; set; }

	public IToggleHighlightExploreUiT()
	{
		Type = EHighlightExploreSkillIconType.Show;
		HighlightType = EHighlightType.CommonWhite;
		NullMask = 0;
	}
}
