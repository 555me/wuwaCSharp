namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelTransitionConfigBaseT
{
	public EVisualNovelTransitionType Type { get; set; }

	public IVisualNovelTransitionConfigBaseT()
	{
		Type = EVisualNovelTransitionType.Location;
	}
}
