namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideHighlightExploreSkillIconTargetConfigT
{
	public int SkillType { get; set; }

	public int ItemId { get; set; }

	public byte NullMask { get; set; }

	public IHideHighlightExploreSkillIconTargetConfigT()
	{
		SkillType = 0;
		ItemId = 0;
		NullMask = 0;
	}
}
