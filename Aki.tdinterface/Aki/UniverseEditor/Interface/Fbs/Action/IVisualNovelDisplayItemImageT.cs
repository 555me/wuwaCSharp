namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelDisplayItemImageT
{
	public EVisualNovelDisplayItemType Type { get; set; }

	public int DisplayImageId { get; set; }

	public IVisualNovelDisplayItemImageT()
	{
		Type = EVisualNovelDisplayItemType.Image;
		DisplayImageId = 0;
	}
}
