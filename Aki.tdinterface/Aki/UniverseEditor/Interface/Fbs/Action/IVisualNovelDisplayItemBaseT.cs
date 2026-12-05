namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelDisplayItemBaseT
{
	public EVisualNovelDisplayItemType Type { get; set; }

	public IVisualNovelDisplayItemBaseT()
	{
		Type = EVisualNovelDisplayItemType.Image;
	}
}
