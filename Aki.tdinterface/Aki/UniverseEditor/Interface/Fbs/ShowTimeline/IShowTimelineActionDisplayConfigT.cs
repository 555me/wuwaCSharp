namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineActionDisplayConfigT
{
	public string ShortName { get; set; }

	public int IconSkillId { get; set; }

	public string Superscript { get; set; }

	public string DebugText { get; set; }

	public int SkillGroupId { get; set; }

	public IShowTimelineActionDisplayConfigT()
	{
		ShortName = null;
		IconSkillId = 0;
		Superscript = null;
		DebugText = null;
		SkillGroupId = 0;
	}
}
