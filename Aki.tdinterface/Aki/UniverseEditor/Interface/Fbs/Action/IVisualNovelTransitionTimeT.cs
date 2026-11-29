namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionTimeT
{
	public EVisualNovelTransitionType Type { get; set; }

	public IVisualNovelDateT EndDate { get; set; }

	public int EndPeriodId { get; set; }

	public bool IsFullScreen { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelTransitionTimeT()
	{
		Type = EVisualNovelTransitionType.Location;
		EndDate = null;
		EndPeriodId = 0;
		IsFullScreen = false;
		NullMask = 0;
	}
}
