namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelBackgroundLoadT
{
	public EVisualNovelBackgroundType Type { get; set; }

	public int BackgroundId { get; set; }

	public IVisualNovelBackgroundLoadT()
	{
		Type = EVisualNovelBackgroundType.Load;
		BackgroundId = 0;
	}
}
