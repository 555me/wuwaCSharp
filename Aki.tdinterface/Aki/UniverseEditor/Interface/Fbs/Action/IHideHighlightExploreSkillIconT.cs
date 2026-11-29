namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideHighlightExploreSkillIconT
{
	public EHighlightExploreSkillIconType Type { get; set; }

	public EHighlightType HighlightType { get; set; }

	public IHideHighlightExploreSkillIconTargetConfigT TargetConfig { get; set; }

	public byte NullMask { get; set; }

	public IHideHighlightExploreSkillIconT()
	{
		Type = EHighlightExploreSkillIconType.Show;
		HighlightType = EHighlightType.CommonWhite;
		TargetConfig = null;
		NullMask = 0;
	}
}
