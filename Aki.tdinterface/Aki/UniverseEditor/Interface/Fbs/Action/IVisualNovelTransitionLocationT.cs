namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionLocationT
{
	public EVisualNovelTransitionType Type { get; set; }

	public int LocationId { get; set; }

	public int TransitionBackgroundId { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelTransitionLocationT()
	{
		Type = EVisualNovelTransitionType.Location;
		LocationId = 0;
		TransitionBackgroundId = 0;
		NullMask = 0;
	}
}
