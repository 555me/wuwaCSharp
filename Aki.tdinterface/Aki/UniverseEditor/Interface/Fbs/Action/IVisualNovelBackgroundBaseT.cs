namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelBackgroundBaseT
{
	public EVisualNovelBackgroundType Type { get; set; }

	public IVisualNovelBackgroundBaseT()
	{
		Type = EVisualNovelBackgroundType.Load;
	}
}
