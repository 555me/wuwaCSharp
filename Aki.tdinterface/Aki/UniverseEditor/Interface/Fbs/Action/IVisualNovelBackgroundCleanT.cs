namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelBackgroundCleanT
{
	public EVisualNovelBackgroundType Type { get; set; }

	public IVisualNovelBackgroundCleanT()
	{
		Type = EVisualNovelBackgroundType.Load;
	}
}
