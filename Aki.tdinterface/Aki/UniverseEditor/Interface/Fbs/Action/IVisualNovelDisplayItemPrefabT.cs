namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelDisplayItemPrefabT
{
	public EVisualNovelDisplayItemType Type { get; set; }

	public int PrefabId { get; set; }

	public IVisualNovelDisplayItemPrefabT()
	{
		Type = EVisualNovelDisplayItemType.Image;
		PrefabId = 0;
	}
}
