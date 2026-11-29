namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowHighlightExploreSkillIconT
{
	public EHighlightExploreSkillIconType Type { get; set; }

	public EHighlightType HighlightType { get; set; }

	public int SkillType { get; set; }

	public float Duration { get; set; }

	public bool IsSwitchBack { get; set; }

	public byte NullMask { get; set; }

	public IShowHighlightExploreSkillIconT()
	{
		Type = EHighlightExploreSkillIconType.Show;
		HighlightType = EHighlightType.CommonWhite;
		SkillType = 0;
		Duration = 0f;
		IsSwitchBack = false;
		NullMask = 0;
	}
}
